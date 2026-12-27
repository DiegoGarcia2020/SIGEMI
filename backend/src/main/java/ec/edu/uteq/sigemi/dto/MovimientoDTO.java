package ec.edu.uteq.sigemi.dto;

import ec.edu.uteq.sigemi.modelo.TipoMovimiento;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Movimiento de inventario registrado. La cantidad es negativa en las salidas. */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class MovimientoDTO {

    private Integer idMovimiento;
    private String producto;
    private TipoMovimiento tipoMovimiento;
    private Integer cantidad;
    private Integer stockResultante;
}
