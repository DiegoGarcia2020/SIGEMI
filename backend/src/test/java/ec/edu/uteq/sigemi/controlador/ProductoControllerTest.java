package ec.edu.uteq.sigemi.controlador;

import static org.springframework.security.test.web.servlet.request.SecurityMockMvcRequestPostProcessors.csrf;
import static org.springframework.security.test.web.servlet.request.SecurityMockMvcRequestPostProcessors.user;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.delete;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.get;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.post;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.put;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.jsonPath;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.status;

import com.jayway.jsonpath.JsonPath;
import ec.edu.uteq.sigemi.modelo.Categoria;
import ec.edu.uteq.sigemi.modelo.NombreRol;
import ec.edu.uteq.sigemi.repositorio.CategoriaRepository;
import ec.edu.uteq.sigemi.servicio.UsuarioAutenticado;
import jakarta.persistence.EntityManager;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.boot.webmvc.test.autoconfigure.AutoConfigureMockMvc;
import org.springframework.http.MediaType;
import org.springframework.test.web.servlet.MockMvc;
import org.springframework.test.web.servlet.ResultActions;
import org.springframework.transaction.annotation.Transactional;

/** Usa la base de desarrollo; cada prueba deshace sus cambios al terminar. */
@SpringBootTest
@AutoConfigureMockMvc
@Transactional
class ProductoControllerTest {

    private static final UsuarioAutenticado ADMINISTRADOR =
            new UsuarioAutenticado(0, "administrador", "Administrador", "", NombreRol.ADMINISTRADOR, true);
    private static final UsuarioAutenticado CAJERO =
            new UsuarioAutenticado(0, "cajero", "Cajero", "", NombreRol.CAJERO, true);

    @Autowired
    private MockMvc mockMvc;

    @Autowired
    private CategoriaRepository categoriaRepository;

    @Autowired
    private EntityManager entityManager;

    private Integer idCategoria;

    @BeforeEach
    void preparar() {
        Categoria categoria = new Categoria();
        categoria.setNombreCategoria("Categoría de ProductoControllerTest");
        idCategoria = categoriaRepository.save(categoria).getIdCategoria();
    }

    @Test
    void buscarProducto_conRolCajero_noMuestraElCosto() throws Exception {
        crear("PCT-1", "1.50").andExpect(status().isCreated()).andExpect(jsonPath("$.costo").value(1.0));

        mockMvc.perform(get("/api/productos/codigo/PCT-1").with(user(CAJERO)))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.precioVenta").value(1.5))
                .andExpect(jsonPath("$.costo").doesNotExist());
        mockMvc.perform(get("/api/productos").param("texto", "zzprueba").with(user(CAJERO)))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.length()").value(1))
                .andExpect(jsonPath("$[0].costo").doesNotExist());
    }

    @Test
    void administrarProductos_conRolCajero_responde403() throws Exception {
        mockMvc.perform(get("/api/productos").with(user(CAJERO))).andExpect(status().isForbidden());
        mockMvc.perform(get("/api/productos/1").with(user(CAJERO))).andExpect(status().isForbidden());
        mockMvc.perform(put("/api/productos/1/precio").with(user(CAJERO)).with(csrf())
                        .contentType(MediaType.APPLICATION_JSON).content("{\"precioVenta\": 0.01}"))
                .andExpect(status().isForbidden());
        mockMvc.perform(put("/api/productos/1/activacion").with(user(CAJERO)).with(csrf()))
                .andExpect(status().isForbidden());
        mockMvc.perform(get("/api/categorias").param("incluirDesactivadas", "true").with(user(CAJERO)))
                .andExpect(status().isForbidden());
    }

    @Test
    void reactivar_productoDesactivado_vuelveALaCaja() throws Exception {
        String creado = crear("PCT-1", "1.50").andReturn().getResponse().getContentAsString();
        Integer id = JsonPath.read(creado, "$.idProducto");

        mockMvc.perform(delete("/api/productos/" + id).with(user(ADMINISTRADOR)).with(csrf()))
                .andExpect(status().isNoContent());
        entityManager.flush();
        mockMvc.perform(get("/api/productos/codigo/PCT-1").with(user(CAJERO))).andExpect(status().isNotFound());

        mockMvc.perform(put("/api/productos/" + id + "/activacion").with(user(ADMINISTRADOR)).with(csrf()))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.activo").value(true));
        entityManager.flush();
        mockMvc.perform(get("/api/productos/codigo/PCT-1").with(user(CAJERO))).andExpect(status().isOk());
    }

    @Test
    void listarCategorias_soloIncluyeLasDesactivadasSiSePide() throws Exception {
        mockMvc.perform(delete("/api/categorias/" + idCategoria).with(user(ADMINISTRADOR)).with(csrf()))
                .andExpect(status().isNoContent());
        String filtro = "$[?(@.idCategoria == " + idCategoria + ")].activo";

        mockMvc.perform(get("/api/categorias").with(user(ADMINISTRADOR)))
                .andExpect(jsonPath(filtro).isEmpty());
        mockMvc.perform(get("/api/categorias").param("incluirDesactivadas", "true").with(user(ADMINISTRADOR)))
                .andExpect(jsonPath(filtro).value(false));
    }

    @Test
    void crear_codigoRepetido_responde409() throws Exception {
        crear("PCT-1", "1.50").andExpect(status().isCreated());

        crear("PCT-1", "1.50")
                .andExpect(status().isConflict())
                .andExpect(jsonPath("$.mensaje").value("Ya existe un producto con ese código"));
    }

    @Test
    void crear_precioNoValido_responde400() throws Exception {
        crear("PCT-1", "0").andExpect(status().isBadRequest())
                .andExpect(jsonPath("$.mensaje").value("El precio de venta debe ser mayor que cero"));
        crear("PCT-1", "1.555").andExpect(status().isBadRequest())
                .andExpect(jsonPath("$.mensaje").value("El precio de venta tiene hasta 2 decimales"));
    }

    private ResultActions crear(String codigo, String precio) throws Exception {
        String datos = """
                {"codigoBarras": "%s", "nombreProducto": "Zzprueba", "idCategoria": %d, "costo": 1.00, "precioVenta": %s}
                """.formatted(codigo, idCategoria, precio);
        return mockMvc.perform(post("/api/productos").with(user(ADMINISTRADOR)).with(csrf())
                .contentType(MediaType.APPLICATION_JSON).content(datos));
    }
}
