package ec.edu.uteq.sigemi.dto;

import java.math.BigDecimal;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Resumen de un día para el administrador (RF-24). Los productos vendidos se cuentan en unidades. */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class PanelDTO {

    private Integer numeroVentas;
    private BigDecimal totalVendido;
    private BigDecimal totalEfectivo;
    private BigDecimal totalTransferencia;
    private BigDecimal ganancia;
    private Integer productosVendidos;
    private Integer productosStockBajo;
    private Integer solicitudesPendientes;
}
