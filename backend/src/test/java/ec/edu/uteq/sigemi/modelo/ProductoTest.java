package ec.edu.uteq.sigemi.modelo;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertFalse;
import static org.junit.jupiter.api.Assertions.assertThrows;
import static org.junit.jupiter.api.Assertions.assertTrue;

import org.hibernate.annotations.DynamicUpdate;
import org.junit.jupiter.api.Test;

class ProductoTest {

    @Test
    void tieneStockBajo_stockIgualAlMinimo_devuelveVerdadero() {
        assertTrue(productoConStock(5).tieneStockBajo());
    }

    @Test
    void tieneStockBajo_stockSobreElMinimo_devuelveFalso() {
        assertFalse(productoConStock(6).tieneStockBajo());
    }

    @Test
    void descontarStock_todoElStock_quedaEnCero() {
        Producto producto = productoConStock(3);

        producto.descontarStock(3);

        assertEquals(0, producto.getStock());
    }

    @Test
    void descontarStock_masDeLoQueHay_lanzaErrorYNoCambia() {
        Producto producto = productoConStock(3);

        assertThrows(IllegalStateException.class, () -> producto.descontarStock(4));
        assertEquals(3, producto.getStock());
    }

    @Test
    void aumentarStock_cantidadPositiva_sumaUnidades() {
        Producto producto = productoConStock(3);

        producto.aumentarStock(10);

        assertEquals(13, producto.getStock());
    }

    @Test
    void cambiarStock_cantidadCeroONegativa_lanzaError() {
        Producto producto = productoConStock(3);

        assertThrows(IllegalArgumentException.class, () -> producto.aumentarStock(0));
        assertThrows(IllegalArgumentException.class, () -> producto.descontarStock(-1));
    }

    @Test
    void esSuelto_conPaquete_devuelveVerdadero() {
        Producto suelto = new Producto();
        assertFalse(suelto.esSuelto());

        suelto.setProductoPaquete(new Producto());

        assertTrue(suelto.esSuelto());
    }

    @Test
    void mapeo_cambioDeStock_actualizaSoloLasColumnasQueCambian() {
        // Sin @DynamicUpdate, vender un suelto mientras se abre su paquete causa interbloqueos (A9, F10).
        assertTrue(Producto.class.isAnnotationPresent(DynamicUpdate.class));
    }

    private static Producto productoConStock(int stock) {
        Producto producto = new Producto();
        producto.setStock(stock);
        return producto;
    }
}
