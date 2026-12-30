using System.Globalization;
using System.Security.Principal;
using SIGEMI.Entidades;
using SIGEMI.Negocio;

namespace SIGEMI;

/// <summary>Inicio de la aplicación (A5, E-3 y DA-08).</summary>
internal static class Program
{
    private const string ModoRecuperacion = "--recuperar-administrador";

    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        var cultura = new CultureInfo("es-EC");
        CultureInfo.DefaultThreadCurrentCulture = cultura;
        CultureInfo.CurrentCulture = cultura;
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => MostrarErrorInesperado(e.Exception);

        // Solo se permite una instancia abierta (DA-01)
        using var unica = new Mutex(true, @"Global\SIGEMI", out bool primera);
        if (!primera)
        {
            Dialogos.Avisar("SIGEMI ya está abierto.");
            return;
        }

        try
        {
            if (args.Contains(ModoRecuperacion))
            {
                RecuperarAdministrador();
            }
            else
            {
                Iniciar();
            }
        }
        catch (ReglaNegocioException error)
        {
            Dialogos.Avisar(error.Message);
        }
        catch (Exception error)
        {
            MostrarErrorInesperado(error);
        }
    }

    // Cuando la sesión se cierra, vuelve al inicio de sesión. Si se cierra la ventana, el programa termina
    private static void Iniciar()
    {
        var sesion = new SesionActual();
        do
        {
            sesion.Cerrar();
            using var login = new FrmLogin(sesion);
            if (login.ShowDialog() != DialogResult.OK)
            {
                return;
            }
            using var principal = new FrmPrincipal(sesion);
            Application.Run(principal);
        }
        while (sesion.Usuario is null);
    }

    private static void RecuperarAdministrador()
    {
        using var cuenta = WindowsIdentity.GetCurrent();
        if (!new WindowsPrincipal(cuenta).IsInRole(WindowsBuiltInRole.Administrator))
        {
            Dialogos.Avisar("Use una cuenta administradora de Windows y acepte el permiso que pide la pantalla.");
            return;
        }
        if (Dialogos.PedirContrasena("Recuperar el acceso", "Escriba la contraseña nueva del Administrador de SIGEMI.")
            is string contrasena)
        {
            string usuario = new AccesoService(new SesionActual()).RecuperarAdministrador(contrasena);
            Dialogos.Informar($"La contraseña del usuario «{usuario}» se cambió.");
        }
    }

    private static void MostrarErrorInesperado(Exception error)
    {
        Registro.Escribir("Error inesperado", error);
        Dialogos.Avisar("Ocurrió un error inesperado. Intente de nuevo; "
            + "si se repite, avise a quien da soporte a SIGEMI.");
    }
}
