package ec.edu.uteq.sigemi.repositorio;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertFalse;
import static org.junit.jupiter.api.Assertions.assertTrue;

import ec.edu.uteq.sigemi.modelo.Categoria;
import ec.edu.uteq.sigemi.modelo.Producto;
import java.math.BigDecimal;
import java.util.List;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.data.jpa.test.autoconfigure.DataJpaTest;
import org.springframework.boot.jdbc.test.autoconfigure.AutoConfigureTestDatabase;

/** Usa la base de desarrollo; cada prueba deshace sus cambios al terminar. */
@DataJpaTest
@AutoConfigureTestDatabase(replace = AutoConfigureTestDatabase.Replace.NONE)
class ProductoRepositoryTest {

    @Autowired
    private ProductoRepository productoRepository;

    @Autowired
    private CategoriaRepository categoriaRepository;

    private Categoria categoria;

    @BeforeEach
    void preparar() {
        categoria = new Categoria();
        categoria.setNombreCategoria("Categoría de ProductoRepositoryTest");
        categoriaRepository.save(categoria);
    }

    @Test
    void buscar_parteDelNombre_noDistingueMayusculas() {
        Producto producto = guardar("PRT-1", "Galleta zzprueba suelta", 9);

        assertEquals(List.of(producto), productoRepository.buscar("ZZPRUEBA"));
    }

    @Test
    void buscar_codigoExacto_encuentraElProducto() {
        Producto producto = guardar("PRT-1", "Galleta zzprueba", 9);

        assertEquals(List.of(producto), productoRepository.buscar("PRT-1"));
        assertTrue(productoRepository.buscar("PRT-").isEmpty());
    }

    @Test
    void buscar_porcentajeEscapado_loTrataComoTexto() {
        Producto conPorcentaje = guardar("PRT-1", "Zzprueba 50% extra", 9);
        guardar("PRT-2", "Zzprueba 500 gramos", 9);

        assertEquals(List.of(conPorcentaje), productoRepository.buscar("zzprueba 50\\%"));
    }

    @Test
    void buscar_productoDesactivado_noAparece() {
        guardar("PRT-1", "Galleta zzprueba", 9).setActivo(false);

        assertTrue(productoRepository.buscar("zzprueba").isEmpty());
    }

    @Test
    void buscarStockBajo_segunElMinimo_soloTraeLosQueSeAcaban() {
        Producto bajo = guardar("PRT-1", "Zzprueba bajo", 5);
        Producto suficiente = guardar("PRT-2", "Zzprueba suficiente", 6);

        List<Producto> productos = productoRepository.buscarStockBajo();

        assertTrue(productos.contains(bajo));
        assertFalse(productos.contains(suficiente));
    }

    @Test
    void bloquearParaActualizar_idsDesordenados_losDevuelveEnOrden() {
        Producto primero = guardar("PRT-1", "Zzprueba uno", 9);
        Producto segundo = guardar("PRT-2", "Zzprueba dos", 9);

        List<Producto> bloqueados = productoRepository.bloquearParaActualizar(
                List.of(segundo.getIdProducto(), primero.getIdProducto()));

        assertEquals(List.of(primero, segundo), bloqueados);
    }

    private Producto guardar(String codigo, String nombre, int stock) {
        Producto producto = new Producto();
        producto.setCategoria(categoria);
        producto.setCodigoBarras(codigo);
        producto.setNombreProducto(nombre);
        producto.setCosto(new BigDecimal("1.00"));
        producto.setPrecioVenta(new BigDecimal("1.50"));
        producto.setStock(stock);
        return productoRepository.save(producto);
    }
}
