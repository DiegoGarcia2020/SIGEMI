package ec.edu.uteq.sigemi.repositorio;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertFalse;
import static org.junit.jupiter.api.Assertions.assertTrue;

import ec.edu.uteq.sigemi.modelo.Categoria;
import ec.edu.uteq.sigemi.modelo.DetalleIngreso;
import ec.edu.uteq.sigemi.modelo.Ingreso;
import ec.edu.uteq.sigemi.modelo.NombreRol;
import ec.edu.uteq.sigemi.modelo.Producto;
import ec.edu.uteq.sigemi.modelo.Proveedor;
import ec.edu.uteq.sigemi.modelo.Usuario;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;
import java.util.Optional;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.data.jpa.test.autoconfigure.DataJpaTest;
import org.springframework.boot.jdbc.test.autoconfigure.AutoConfigureTestDatabase;
import org.springframework.boot.jpa.test.autoconfigure.TestEntityManager;

/** Usa la base de desarrollo; cada prueba deshace sus cambios al terminar. */
@DataJpaTest
@AutoConfigureTestDatabase(replace = AutoConfigureTestDatabase.Replace.NONE)
class IngresoRepositoryTest {

    /** Fecha lejana, para no mezclarse con los ingresos que ya tenga la base. */
    private static final LocalDateTime INICIO = LocalDateTime.of(2001, 1, 1, 8, 0);

    @Autowired
    private IngresoRepository ingresoRepository;

    @Autowired
    private RolRepository rolRepository;

    @Autowired
    private TestEntityManager entityManager;

    private Proveedor proveedor;
    private Usuario usuario;
    private Producto producto;

    @BeforeEach
    void preparar() {
        proveedor = new Proveedor();
        proveedor.setNombreProveedor("Proveedor de prueba");
        entityManager.persist(proveedor);

        usuario = new Usuario();
        usuario.setRol(rolRepository.findByNombreRol(NombreRol.ADMINISTRADOR).orElseThrow());
        usuario.setNombreUsuario("ingreso.repo.test");
        usuario.setNombreCompleto("Usuario de prueba");
        usuario.setContrasenaHash("sin-clave");
        entityManager.persist(usuario);

        Categoria categoria = new Categoria();
        categoria.setNombreCategoria("Categoría de IngresoRepositoryTest");
        entityManager.persist(categoria);

        producto = new Producto();
        producto.setCategoria(categoria);
        producto.setCodigoBarras("IRT-1");
        producto.setNombreProducto("Aceite de prueba");
        producto.setCosto(new BigDecimal("1.00"));
        producto.setPrecioVenta(new BigDecimal("1.80"));
        entityManager.persist(producto);
    }

    @Test
    void costoARestaurar_hayUnIngresoPosterior_noCambiaElCosto() {
        Ingreso primero = registrar("F-1", INICIO, "1.10", "1.00");
        registrar("F-2", INICIO.plusHours(1), "1.20", "1.10");

        primero.anular("Factura duplicada");

        assertTrue(costoARestaurar(primero).isEmpty());
    }

    @Test
    void costoARestaurar_esElUltimoIngreso_devuelveElCostoAnterior() {
        registrar("F-1", INICIO, "1.10", "1.00");
        Ingreso ultimo = registrar("F-2", INICIO.plusHours(1), "1.20", "1.10");

        ultimo.anular("Factura duplicada");

        assertEquals(Optional.of(new BigDecimal("1.10")), costoARestaurar(ultimo));
    }

    @Test
    void costoARestaurar_elAnteriorTambienEstaAnulado_vuelveAlCostoInicial() {
        Ingreso primero = registrar("F-1", INICIO, "1.10", "1.00");
        Ingreso ultimo = registrar("F-2", INICIO.plusHours(1), "1.20", "1.10");

        primero.anular("Factura duplicada");
        ultimo.anular("Mercadería devuelta");

        assertEquals(Optional.of(new BigDecimal("1.00")), costoARestaurar(ultimo));
    }

    @Test
    void listarPorPeriodo_limiteSuperior_esExclusivoYElMasRecienteVaPrimero() {
        Ingreso primero = registrar("F-1", INICIO, "1.10", "1.00");
        Ingreso segundo = registrar("F-2", INICIO.plusHours(1), "1.20", "1.10");
        registrar("F-3", INICIO.plusDays(1), "1.30", "1.20");

        assertEquals(List.of(segundo, primero), ingresoRepository.listarPorPeriodo(INICIO, INICIO.plusDays(1)));
    }

    @Test
    void existsByFactura_mismoProveedor_detectaLaRepetida() {
        registrar("F-1", INICIO, "1.10", "1.00");
        Integer idProveedor = proveedor.getIdProveedor();

        assertTrue(ingresoRepository.existsByProveedorIdProveedorAndNumeroFactura(idProveedor, "F-1"));
        assertFalse(ingresoRepository.existsByProveedorIdProveedorAndNumeroFactura(idProveedor, "F-2"));
    }

    private Optional<BigDecimal> costoARestaurar(Ingreso ingreso) {
        return ingresoRepository.costoARestaurar(producto.getIdProducto(), ingreso.getIdIngreso());
    }

    private Ingreso registrar(String factura, LocalDateTime fecha, String costo, String costoAnterior) {
        DetalleIngreso detalle = new DetalleIngreso();
        detalle.setProducto(producto);
        detalle.setCantidad(10);
        detalle.setCostoUnitario(new BigDecimal(costo));
        detalle.setCostoAnterior(new BigDecimal(costoAnterior));

        Ingreso ingreso = new Ingreso();
        ingreso.setProveedor(proveedor);
        ingreso.setUsuarioRegistro(usuario);
        ingreso.setNumeroFactura(factura);
        ingreso.setFechaFactura(fecha.toLocalDate());
        ingreso.setFechaRegistro(fecha);
        ingreso.setTotalIngreso(new BigDecimal(costo).multiply(BigDecimal.TEN));
        ingreso.agregarDetalle(detalle);
        return ingresoRepository.save(ingreso);
    }
}
