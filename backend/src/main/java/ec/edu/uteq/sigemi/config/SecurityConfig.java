package ec.edu.uteq.sigemi.config;

import java.util.List;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.security.authentication.AuthenticationManager;
import org.springframework.security.authentication.InsufficientAuthenticationException;
import org.springframework.security.config.annotation.authentication.configuration.AuthenticationConfiguration;
import org.springframework.security.config.annotation.method.configuration.EnableMethodSecurity;
import org.springframework.security.config.annotation.web.builders.HttpSecurity;
import org.springframework.security.config.annotation.web.configurers.AbstractHttpConfigurer;
import org.springframework.security.config.annotation.web.configurers.CsrfConfigurer;
import org.springframework.security.core.session.SessionRegistry;
import org.springframework.security.core.session.SessionRegistryImpl;
import org.springframework.security.crypto.bcrypt.BCryptPasswordEncoder;
import org.springframework.security.crypto.password.PasswordEncoder;
import org.springframework.security.web.SecurityFilterChain;
import org.springframework.security.web.authentication.session.ChangeSessionIdAuthenticationStrategy;
import org.springframework.security.web.authentication.session.CompositeSessionAuthenticationStrategy;
import org.springframework.security.web.authentication.session.RegisterSessionAuthenticationStrategy;
import org.springframework.security.web.authentication.session.SessionAuthenticationStrategy;
import org.springframework.security.web.context.HttpSessionSecurityContextRepository;
import org.springframework.security.web.context.SecurityContextRepository;
import org.springframework.security.web.session.HttpSessionEventPublisher;
import org.springframework.web.servlet.HandlerExceptionResolver;

/** Seguridad de la API: sesión HTTP, token CSRF en cookie y permisos por rol (A10, decisión «Seguridad»). */
@Configuration
@EnableMethodSecurity
public class SecurityConfig {

    private static final int SIN_LIMITE = -1;

    @Bean
    public SecurityFilterChain securityFilterChain(
            HttpSecurity http,
            SessionRegistry sessionRegistry,
            SecurityContextRepository securityContextRepository,
            @Qualifier("handlerExceptionResolver") HandlerExceptionResolver resolver) throws Exception {
        http
                .csrf(CsrfConfigurer::spa)
                .authorizeHttpRequests(rutas -> rutas
                        .requestMatchers("/api/auth/login", "/api/auth/sesion").permitAll()
                        .requestMatchers("/api/**").authenticated()
                        // Fuera de /api solo están los archivos de la interfaz de Angular.
                        .anyRequest().permitAll())
                .securityContext(contexto -> contexto.securityContextRepository(securityContextRepository))
                // Permite cerrar las sesiones de un usuario al desactivarlo (RTF-09, H09).
                .sessionManagement(sesion -> sesion
                        .maximumSessions(SIN_LIMITE)
                        .sessionRegistry(sessionRegistry)
                        .expiredSessionStrategy(evento -> resolver.resolveException(
                                evento.getRequest(), evento.getResponse(), null,
                                new InsufficientAuthenticationException("Sesión cerrada por el sistema"))))
                // Los errores de seguridad también salen de ManejadorErrores.
                .exceptionHandling(errores -> errores
                        .authenticationEntryPoint((request, response, error) ->
                                resolver.resolveException(request, response, null, error))
                        .accessDeniedHandler((request, response, error) ->
                                resolver.resolveException(request, response, null, error)))
                .requestCache(AbstractHttpConfigurer::disable)
                .formLogin(AbstractHttpConfigurer::disable)
                .httpBasic(AbstractHttpConfigurer::disable)
                .logout(AbstractHttpConfigurer::disable);
        return http.build();
    }

    @Bean
    public PasswordEncoder passwordEncoder() {
        return new BCryptPasswordEncoder();
    }

    @Bean
    public AuthenticationManager authenticationManager(AuthenticationConfiguration configuracion) throws Exception {
        return configuracion.getAuthenticationManager();
    }

    @Bean
    public SecurityContextRepository securityContextRepository() {
        return new HttpSessionSecurityContextRepository();
    }

    @Bean
    public SessionRegistry sessionRegistry() {
        return new SessionRegistryImpl();
    }

    /** Avisa a SessionRegistry cuando una sesión vence o se cierra. */
    @Bean
    public HttpSessionEventPublisher httpSessionEventPublisher() {
        return new HttpSessionEventPublisher();
    }

    @Bean
    public SessionAuthenticationStrategy sessionAuthenticationStrategy(SessionRegistry sessionRegistry) {
        return new CompositeSessionAuthenticationStrategy(List.of(
                new ChangeSessionIdAuthenticationStrategy(),
                new RegisterSessionAuthenticationStrategy(sessionRegistry)));
    }
}
