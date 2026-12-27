package ec.edu.uteq.sigemi.controlador;

import static org.springframework.security.test.web.servlet.request.SecurityMockMvcRequestPostProcessors.csrf;
import static org.springframework.security.test.web.servlet.request.SecurityMockMvcRequestPostProcessors.user;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.delete;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.get;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.post;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.jsonPath;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.status;

import ec.edu.uteq.sigemi.modelo.NombreRol;
import ec.edu.uteq.sigemi.servicio.UsuarioAutenticado;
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
class UsuarioControllerTest {

    private static final UsuarioAutenticado ADMINISTRADOR =
            new UsuarioAutenticado(0, "administrador", "Administrador", "", NombreRol.ADMINISTRADOR, true);
    private static final UsuarioAutenticado CAJERO =
            new UsuarioAutenticado(0, "cajero", "Cajero", "", NombreRol.CAJERO, true);

    @Autowired
    private MockMvc mockMvc;

    @Test
    void gestionarUsuarios_conRolCajero_responde403() throws Exception {
        mockMvc.perform(get("/api/usuarios").with(user(CAJERO))).andExpect(status().isForbidden());
        crear(CAJERO, "usuario.controller.test", "clave-de-prueba").andExpect(status().isForbidden());
        mockMvc.perform(delete("/api/usuarios/1").with(user(CAJERO)).with(csrf())).andExpect(status().isForbidden());
    }

    @Test
    void crear_datosValidos_responde201SinContrasena() throws Exception {
        crear(ADMINISTRADOR, "usuario.controller.test", "clave-de-prueba")
                .andExpect(status().isCreated())
                .andExpect(jsonPath("$.idUsuario").isNumber())
                .andExpect(jsonPath("$.activo").value(true))
                .andExpect(jsonPath("$.contrasena").doesNotExist())
                .andExpect(jsonPath("$.contrasenaHash").doesNotExist());
    }

    @Test
    void crear_nombreRepetido_responde409() throws Exception {
        crear(ADMINISTRADOR, "usuario.controller.test", "clave-de-prueba").andExpect(status().isCreated());

        crear(ADMINISTRADOR, "usuario.controller.test", "clave-de-prueba")
                .andExpect(status().isConflict())
                .andExpect(jsonPath("$.mensaje").value("Ya existe un usuario con ese nombre de usuario"));
    }

    @Test
    void crear_contrasenaDeSieteCaracteres_responde400() throws Exception {
        crear(ADMINISTRADOR, "usuario.controller.test", "1234567")
                .andExpect(status().isBadRequest())
                .andExpect(jsonPath("$.mensaje").value("La contraseña debe tener entre 8 y 72 caracteres"));
    }

    @Test
    void desactivar_usuarioInexistente_responde404() throws Exception {
        mockMvc.perform(delete("/api/usuarios/-1").with(user(ADMINISTRADOR)).with(csrf()))
                .andExpect(status().isNotFound());
    }

    private ResultActions crear(UsuarioAutenticado quien, String nombreUsuario, String contrasena) throws Exception {
        String datos = """
                {"nombreUsuario": "%s", "nombreCompleto": "Usuario de prueba", "rol": "CAJERO", "contrasena": "%s"}
                """.formatted(nombreUsuario, contrasena);
        return mockMvc.perform(post("/api/usuarios").with(user(quien)).with(csrf())
                .contentType(MediaType.APPLICATION_JSON).content(datos));
    }
}
