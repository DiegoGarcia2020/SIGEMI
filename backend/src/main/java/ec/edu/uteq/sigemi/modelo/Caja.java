package ec.edu.uteq.sigemi.modelo;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.EnumType;
import jakarta.persistence.Enumerated;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import lombok.AccessLevel;
import lombok.Getter;
import lombok.Setter;
import org.hibernate.annotations.Generated;
import org.hibernate.generator.EventType;

/** Turno de caja, desde la apertura hasta el cierre (RN-08). */
@Entity
@Table(name = "caja")
@Getter
@Setter
public class Caja {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "id_caja")
    @Setter(AccessLevel.NONE)
    private Integer idCaja;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "id_usuario_apertura", nullable = false)
    private Usuario usuarioApertura;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "id_usuario_cierre")
    private Usuario usuarioCierre;

    @Column(name = "fecha_apertura", nullable = false)
    private LocalDateTime fechaApertura = LocalDateTime.now();

    @Column(name = "monto_inicial", nullable = false, precision = 10, scale = 2)
    private BigDecimal montoInicial;

    @Enumerated(EnumType.STRING)
    @Column(name = "estado_caja", nullable = false, length = 10)
    private EstadoCaja estadoCaja = EstadoCaja.ABIERTA;

    /** La escribe la base al cerrar (A9, F07). */
    @Generated(event = EventType.UPDATE)
    @Setter(AccessLevel.NONE)
    @Column(name = "fecha_cierre")
    private LocalDateTime fechaCierre;

    /** Lo calcula la base al cerrar (A9, F07). */
    @Generated(event = EventType.UPDATE)
    @Setter(AccessLevel.NONE)
    @Column(name = "efectivo_esperado", precision = 10, scale = 2)
    private BigDecimal efectivoEsperado;

    @Column(name = "efectivo_contado", precision = 10, scale = 2)
    private BigDecimal efectivoContado;

    public boolean estaAbierta() {
        return estadoCaja == EstadoCaja.ABIERTA;
    }

    /** Efectivo contado menos el esperado; es nulo mientras la caja no se haya cerrado (RF-23). */
    public BigDecimal getDiferencia() {
        if (efectivoContado == null || efectivoEsperado == null) {
            return null;
        }
        return efectivoContado.subtract(efectivoEsperado);
    }
}
