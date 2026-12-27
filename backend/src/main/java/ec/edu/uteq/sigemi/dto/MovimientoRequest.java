package ec.edu.uteq.sigemi.dto;

import ec.edu.uteq.sigemi.modelo.TipoMovimiento;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Positive;
import jakarta.validation.constraints.Size;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Cambio de stock que registra el administrador (RF-12). La cantidad siempre se escribe en positivo. */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class MovimientoRequest {

    @NotNull(message = "Elija el producto")
    private Integer idProducto;

    @NotNull(message = "Elija el tipo de movimiento")
    private TipoMovimiento tipoMovimiento;

    @NotNull(message = "Escriba la cantidad")
    @Positive(message = "La cantidad debe ser mayor que cero")
    private Integer cantidad;

    @NotBlank(message = "Escriba el motivo")
    @Size(max = 200, message = "El motivo tiene hasta 200 caracteres")
    private String motivo;
}
