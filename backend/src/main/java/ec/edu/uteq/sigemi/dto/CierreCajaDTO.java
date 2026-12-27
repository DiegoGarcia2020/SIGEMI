package ec.edu.uteq.sigemi.dto;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Resultado del cierre. La diferencia es negativa si falta dinero (RF-23). */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class CierreCajaDTO {

    private Integer idCaja;
    private LocalDateTime fechaApertura;
    private LocalDateTime fechaCierre;
    private BigDecimal montoInicial;
    private BigDecimal ventasEfectivo;
    private BigDecimal ventasTransferencia;
    private BigDecimal efectivoEsperado;
    private BigDecimal efectivoContado;
    private BigDecimal diferencia;
}
