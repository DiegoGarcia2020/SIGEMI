package ec.edu.uteq.sigemi.dto;

import ec.edu.uteq.sigemi.modelo.EstadoCaja;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Caja abierta, con el efectivo que debería tener en este momento (RF-22). */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class CajaDTO {

    private Integer idCaja;
    private LocalDateTime fechaApertura;
    private BigDecimal montoInicial;
    private EstadoCaja estadoCaja;
    private BigDecimal efectivoAcumulado;
}
