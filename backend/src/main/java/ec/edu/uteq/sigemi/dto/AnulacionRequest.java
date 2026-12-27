package ec.edu.uteq.sigemi.dto;

import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.Size;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Motivo para anular una venta o un ingreso (RF-11, RF-21). */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class AnulacionRequest {

    @NotBlank(message = "Escriba el motivo de la anulación")
    @Size(max = 200, message = "El motivo tiene hasta 200 caracteres")
    private String motivo;
}
