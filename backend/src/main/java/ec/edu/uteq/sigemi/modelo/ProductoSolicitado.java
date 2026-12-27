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
import java.time.LocalDateTime;
import lombok.AccessLevel;
import lombok.Getter;
import lombok.Setter;

/** Producto que piden los clientes y no hay (RF-15). */
@Entity
@Table(name = "producto_solicitado")
@Getter
@Setter
public class ProductoSolicitado {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "id_solicitud")
    @Setter(AccessLevel.NONE)
    private Integer idSolicitud;

    /** Es nulo si el producto pedido no está registrado. */
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "id_producto")
    private Producto producto;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "id_usuario", nullable = false)
    private Usuario usuario;

    @Column(name = "descripcion_producto", nullable = false, length = 100)
    private String descripcionProducto;

    @Column(name = "numero_solicitudes", nullable = false)
    private Integer numeroSolicitudes = 1;

    @Enumerated(EnumType.STRING)
    @Column(name = "estado_solicitud", nullable = false, length = 10)
    private EstadoSolicitud estadoSolicitud = EstadoSolicitud.PENDIENTE;

    @Column(name = "fecha_primera_solicitud", nullable = false)
    private LocalDateTime fechaPrimeraSolicitud = LocalDateTime.now();

    @Column(name = "fecha_ultima_solicitud", nullable = false)
    private LocalDateTime fechaUltimaSolicitud = fechaPrimeraSolicitud;

    /** Suma un pedido más del mismo producto. */
    public void registrarNuevaSolicitud() {
        numeroSolicitudes++;
        fechaUltimaSolicitud = LocalDateTime.now();
    }

    public void atender() {
        estadoSolicitud = EstadoSolicitud.ATENDIDA;
    }
}
