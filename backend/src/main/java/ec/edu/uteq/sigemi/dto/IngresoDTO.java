package ec.edu.uteq.sigemi.dto;

import ec.edu.uteq.sigemi.modelo.EstadoIngreso;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Ingreso registrado, para la lista del administrador (RF-10, RF-11). */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class IngresoDTO {

    private Integer idIngreso;
    private String proveedor;
    private String numeroFactura;
    private LocalDateTime fechaRegistro;
    private BigDecimal totalIngreso;
    private EstadoIngreso estadoIngreso;
}
