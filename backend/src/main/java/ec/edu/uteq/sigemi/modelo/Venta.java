package ec.edu.uteq.sigemi.modelo;

import jakarta.persistence.CascadeType;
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
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import lombok.AccessLevel;
import lombok.Getter;
import lombok.Setter;

/** Venta confirmada. No se modifica: solo se anula (RN-10). */
@Entity
@Table(name = "venta")
@Getter
@Setter
public class Venta {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "id_venta")
    @Setter(AccessLevel.NONE)
    private Integer idVenta;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "id_caja", nullable = false)
    private Caja caja;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "id_usuario_venta", nullable = false)
    private Usuario usuarioVenta;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "id_usuario_anulacion")
    private Usuario usuarioAnulacion;

    @Column(name = "fecha_venta", nullable = false)
    private LocalDateTime fechaVenta = LocalDateTime.now();

    @Column(name = "total_venta", nullable = false, precision = 10, scale = 2)
    private BigDecimal totalVenta;

    @Enumerated(EnumType.STRING)
    @Column(name = "forma_pago", nullable = false, length = 15)
    private FormaPago formaPago;

    /** Solo en efectivo; en una transferencia es nulo. */
    @Column(name = "monto_recibido", precision = 10, scale = 2)
    private BigDecimal montoRecibido;

    @Column(name = "referencia_transferencia", length = 30)
    private String referenciaTransferencia;

    @Column(name = "transferencia_confirmada", nullable = false)
    private Boolean transferenciaConfirmada = false;

    @Enumerated(EnumType.STRING)
    @Column(name = "estado_venta", nullable = false, length = 10)
    private EstadoVenta estadoVenta = EstadoVenta.CONFIRMADA;

    @Column(name = "motivo_anulacion", length = 200)
    private String motivoAnulacion;

    @Column(name = "fecha_anulacion")
    private LocalDateTime fechaAnulacion;

    @OneToMany(mappedBy = "venta", cascade = CascadeType.ALL)
    @Setter(AccessLevel.NONE)
    private List<DetalleVenta> detalles = new ArrayList<>();

    public void agregarDetalle(DetalleVenta detalle) {
        detalle.setVenta(this);
        detalles.add(detalle);
    }

    /** Suma de los subtotales. El servicio la guarda en totalVenta antes de confirmar. */
    public BigDecimal calcularTotal() {
        return detalles.stream().map(DetalleVenta::getSubtotal).reduce(BigDecimal.ZERO, BigDecimal::add);
    }

    /** Vuelto que se entrega al cliente; en una transferencia es cero (RF-18). */
    public BigDecimal getCambio() {
        if (formaPago != FormaPago.EFECTIVO) {
            return BigDecimal.ZERO;
        }
        return montoRecibido.subtract(totalVenta);
    }

    /** Marca la venta como anulada (RF-21). El stock lo repone el servicio. */
    public void anular(Usuario administrador, String motivo) {
        if (estadoVenta == EstadoVenta.ANULADA) {
            throw new IllegalStateException("La venta ya está anulada");
        }
        estadoVenta = EstadoVenta.ANULADA;
        usuarioAnulacion = administrador;
        motivoAnulacion = motivo;
        fechaAnulacion = LocalDateTime.now();
    }
}
