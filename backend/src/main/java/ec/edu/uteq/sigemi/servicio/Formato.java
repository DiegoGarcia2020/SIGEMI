package ec.edu.uteq.sigemi.servicio;

import java.math.BigDecimal;
import java.text.DecimalFormat;
import java.text.DecimalFormatSymbols;
import java.time.format.DateTimeFormatter;
import java.util.Locale;

/** Dinero y fechas como se escriben en Ecuador (RNF-06). */
final class Formato {

    static final DateTimeFormatter FECHA = DateTimeFormatter.ofPattern("dd/MM/yyyy");
    static final DateTimeFormatter FECHA_HORA = DateTimeFormatter.ofPattern("dd/MM/yyyy HH:mm");

    private Formato() {
    }

    /** Por ejemplo, $1.234,50 o -$0,50. */
    static String dinero(BigDecimal monto) {
        DecimalFormatSymbols simbolos = new DecimalFormatSymbols(Locale.of("es", "EC"));
        simbolos.setDecimalSeparator(',');
        simbolos.setGroupingSeparator('.');
        String signo = monto.signum() < 0 ? "-$" : "$";
        return signo + new DecimalFormat("#,##0.00", simbolos).format(monto.abs());
    }
}
