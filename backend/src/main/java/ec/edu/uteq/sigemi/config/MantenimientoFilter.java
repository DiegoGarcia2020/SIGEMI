package ec.edu.uteq.sigemi.config;

import ec.edu.uteq.sigemi.servicio.MantenimientoException;
import ec.edu.uteq.sigemi.servicio.ModoMantenimiento;
import jakarta.servlet.FilterChain;
import jakarta.servlet.ServletException;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import java.io.IOException;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.stereotype.Component;
import org.springframework.web.filter.OncePerRequestFilter;
import org.springframework.web.servlet.HandlerExceptionResolver;

/** Rechaza las peticiones a la API mientras se restaura un respaldo. */
@Component
public class MantenimientoFilter extends OncePerRequestFilter {

    private final ModoMantenimiento mantenimiento;
    private final HandlerExceptionResolver resolver;

    public MantenimientoFilter(
            ModoMantenimiento mantenimiento,
            @Qualifier("handlerExceptionResolver") HandlerExceptionResolver resolver) {
        this.mantenimiento = mantenimiento;
        this.resolver = resolver;
    }

    @Override
    protected void doFilterInternal(HttpServletRequest request, HttpServletResponse response, FilterChain cadena)
            throws ServletException, IOException {
        try {
            mantenimiento.entrar();
        } catch (MantenimientoException error) {
            resolver.resolveException(request, response, null, error);
            return;
        }
        try {
            cadena.doFilter(request, response);
        } finally {
            mantenimiento.salir();
        }
    }
}
