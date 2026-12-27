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
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import lombok.AccessLevel;
import lombok.Getter;
import lombok.Setter;

/** Factura de mercadería recibida. No se modifica: solo se anula (RN-10). */
@Entity
@Table(name = "ingreso")
@Getter
@Setter
public class Ingreso {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "id_ingreso")
    @Setter(AccessLevel.NONE)
    private Integer idIngreso;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "id_proveedor", nullable = false)
    private Proveedor proveedor;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "id_usuario_registro", nullable = false)
    private Usuario usuarioRegistro;

    @Column(name = "numero_factura", nullable = false, length = 20)
    private String numeroFactura;

    @Column(name = "fecha_factura", nullable = false)
    private LocalDate fechaFactura;

    /** La asigna el servicio después de bloquear los productos; por eso no tiene valor inicial (A9, E23). */
    @Column(name = "fecha_registro", nullable = false)
    private LocalDateTime fechaRegistro;

    @Column(name = "total_ingreso", nullable = false, precision = 10, scale = 2)
    private BigDecimal totalIngreso;

    @Enumerated(EnumType.STRING)
    @Column(name = "estado_ingreso", nullable = false, length = 10)
    private EstadoIngreso estadoIngreso = EstadoIngreso.REGISTRADO;

    @Column(name = "motivo_anulacion", length = 200)
    private String motivoAnulacion;

    @Column(name = "fecha_anulacion")
    private LocalDateTime fechaAnulacion;

    @OneToMany(mappedBy = "ingreso", cascade = CascadeType.ALL)
    @Setter(AccessLevel.NONE)
    private List<DetalleIngreso> detalles = new ArrayList<>();

    public void agregarDetalle(DetalleIngreso detalle) {
        detalle.setIngreso(this);
        detalles.add(detalle);
    }

    /** Marca el ingreso como anulado (RF-11). El stock y el costo los corrige el servicio. */
    public void anular(String motivo) {
        if (estadoIngreso == EstadoIngreso.ANULADO) {
            throw new IllegalStateException("El ingreso ya está anulado");
        }
        estadoIngreso = EstadoIngreso.ANULADO;
        motivoAnulacion = motivo;
        fechaAnulacion = LocalDateTime.now();
    }
}
