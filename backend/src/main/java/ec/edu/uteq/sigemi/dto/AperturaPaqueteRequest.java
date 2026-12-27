package ec.edu.uteq.sigemi.dto;

import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Positive;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Paquetes que se abren para vender sus unidades sueltas (RF-13). */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class AperturaPaqueteRequest {

    @NotNull(message = "Elija el producto suelto")
    private Integer idProductoSuelto;

    @NotNull(message = "Escriba cuántos paquetes abre")
    @Positive(message = "Abra al menos un paquete")
    private Integer paquetes;
}
