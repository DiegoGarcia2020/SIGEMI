package ec.edu.uteq.sigemi.controlador;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertNotNull;
import static org.junit.jupiter.api.Assertions.assertTrue;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.get;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.post;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.jsonPath;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.status;

import ec.edu.uteq.sigemi.modelo.NombreRol;
import ec.edu.uteq.sigemi.modelo.Usuario;
import ec.edu.uteq.sigemi.repositorio.RolRepository;
import ec.edu.uteq.sigemi.repositorio.UsuarioRepository;
import jakarta.servlet.http.Cookie;
import java.nio.charset.StandardCharsets;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.boot.webmvc.test.autoconfigure.AutoConfigureMockMvc;
import org.springframework.http.MediaType;
import org.springframework.mock.web.MockHttpSession;
import org.springframework.security.crypto.password.PasswordEncoder;
import org.springframework.test.web.servlet.MockMvc;
import org.springframework.test.web.servlet.ResultActions;
import org.springframework.transaction.annotation.Transactional;

/** Usa la base de desarrollo; cada prueba deshace sus cambios al terminar. */
@SpringBootTest
@AutoConfigureMockMvc
@Transactional
class AuthControllerTest {

    private static final String USUARIO = "auth.controller.test";
    private static final String CLAVE_DE_PRUEBA = "clave-de-prueba";

    @Autowired
    private MockMvc mockMvc;

    @Autowired
    private UsuarioRepository usuarioRepository;

    @Autowired
    private RolRepository rolRepository;

    @Autowired
    private PasswordEncoder passwordEncoder;

    private Usuario usuario;
    private Cookie cookieCsrf;

    @BeforeEach
    void preparar() throws Exception {
        usuario = new Usuario();
        usuario.setRol(rolRepository.findByNombreRol(NombreRol.CAJERO).orElseThrow());
        usuario.setNombreUsuario(USUARIO);
        usuario.setNombreCompleto("Cajero de prueba");
        usuario.setContrasenaHash(passwordEncoder.encode(CLAVE_DE_PRUEBA));
        usuarioRepository.saveAndFlush(usuario);

        cookieCsrf = mockMvc.perform(get("/api/auth/sesion"))
                .andExpect(status().isNoContent())
                .andReturn().getResponse().getCookie("XSRF-TOKEN");
        assertNotNull(cookieCsrf);
    }

    @Test
    void iniciarSesion_datosCorrectos_abreLaSesionYRegistraElAcceso() throws Exception {
        MockHttpSession sesion = (MockHttpSession) iniciarSesion(USUARIO, CLAVE_DE_PRUEBA)
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.nombreCompleto").value("Cajero de prueba"))
                .andExpect(jsonPath("$.rol").value("CAJERO"))
                .andExpect(jsonPath("$.length()").value(3))
                .andReturn().getRequest().getSession(false);

        assertNotNull(usuario.getUltimoAcceso());
        mockMvc.perform(get("/api/auth/sesion").session(sesion))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.idUsuario").value(usuario.getIdUsuario()));
    }

    @Test
    void iniciarSesion_datosIncorrectos_noDiceCualFallo() throws Exception {
        String claveMala = cuerpoDeError(iniciarSesion(USUARIO, "otra-clave"));
        String usuarioMalo = cuerpoDeError(iniciarSesion("no.existe", CLAVE_DE_PRUEBA));
        usuario.setActivo(false);
        String desactivado = cuerpoDeError(iniciarSesion(USUARIO, CLAVE_DE_PRUEBA));

        assertTrue(claveMala.contains("Usuario o contraseña incorrectos"));
        assertEquals(claveMala, usuarioMalo);
        assertEquals(claveMala, desactivado);
    }

    @Test
    void iniciarSesion_sinTokenCsrf_responde403() throws Exception {
        mockMvc.perform(post("/api/auth/login")
                        .contentType(MediaType.APPLICATION_JSON)
                        .content(json(USUARIO, CLAVE_DE_PRUEBA)))
                .andExpect(status().isForbidden())
                .andExpect(jsonPath("$.mensaje").exists());
    }

    @Test
    void iniciarSesion_sinContrasena_responde400() throws Exception {
        iniciarSesion(USUARIO, "")
                .andExpect(status().isBadRequest())
                .andExpect(jsonPath("$.mensaje").value("Escriba su contraseña"));
    }

    @Test
    void cerrarSesion_sesionAbierta_laInvalida() throws Exception {
        MockHttpSession sesion = (MockHttpSession) iniciarSesion(USUARIO, CLAVE_DE_PRUEBA)
                .andReturn().getRequest().getSession(false);

        mockMvc.perform(post("/api/auth/logout").session(sesion)
                        .cookie(cookieCsrf).header("X-XSRF-TOKEN", cookieCsrf.getValue()))
                .andExpect(status().isNoContent());

        assertTrue(sesion.isInvalid());
    }

    @Test
    void consultarApi_sinSesion_responde401() throws Exception {
        mockMvc.perform(get("/api/productos"))
                .andExpect(status().isUnauthorized())
                .andExpect(jsonPath("$.mensaje").value("Inicie sesión para continuar"));
    }

    private ResultActions iniciarSesion(String nombreUsuario, String contrasena) throws Exception {
        return mockMvc.perform(post("/api/auth/login")
                .cookie(cookieCsrf).header("X-XSRF-TOKEN", cookieCsrf.getValue())
                .contentType(MediaType.APPLICATION_JSON)
                .content(json(nombreUsuario, contrasena)));
    }

    private static String cuerpoDeError(ResultActions respuesta) throws Exception {
        return respuesta.andExpect(status().isUnauthorized())
                .andReturn().getResponse().getContentAsString(StandardCharsets.UTF_8);
    }

    private static String json(String nombreUsuario, String contrasena) {
        return "{\"nombreUsuario\":\"" + nombreUsuario + "\",\"contrasena\":\"" + contrasena + "\"}";
    }
}
