package ec.edu.uteq.sigemi.repositorio;

import ec.edu.uteq.sigemi.modelo.Caja;
import ec.edu.uteq.sigemi.modelo.EstadoCaja;
import jakarta.persistence.LockModeType;
import java.math.BigDecimal;
import java.util.Optional;
import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.data.jpa.repository.Lock;
import org.springframework.data.jpa.repository.Query;
import org.springframework.data.repository.query.Param;

/** Consultas de la caja (D7). */
public interface CajaRepository extends JpaRepository<Caja, Integer> {

    /** Lee la caja sin bloquearla. Se usa con ABIERTA: solo puede haber una (RN-08). */
    Optional<Caja> findByEstadoCaja(EstadoCaja estado);

    /**
     * Bloquea la caja abierta para vender o anular, siempre antes que los productos (A11, C8).
     *
     * <p>Exige una transacción abierta. El cierre no la usa: dos cierres a la vez se interbloquearían.
     */
    @Lock(LockModeType.PESSIMISTIC_READ)
    @Query("select c from Caja c where c.estadoCaja = ABIERTA")
    Optional<Caja> bloquearCajaAbierta();

    /** Monto inicial más las ventas en efectivo confirmadas (A9, F01). */
    @Query(nativeQuery = true, value = "SELECT fn_efectivo_esperado(:idCaja)")
    BigDecimal calcularEfectivoEsperado(@Param("idCaja") Integer idCaja);

    /** Suma de las ventas por transferencia confirmadas; es cero si no hay (A11, C4). */
    @Query(nativeQuery = true, value = """
            SELECT COALESCE(SUM(total_venta), 0)
              FROM venta
             WHERE id_caja = :idCaja
               AND forma_pago = 'TRANSFERENCIA'
               AND estado_venta = 'CONFIRMADA'
            """)
    BigDecimal calcularVentasTransferencia(@Param("idCaja") Integer idCaja);
}
