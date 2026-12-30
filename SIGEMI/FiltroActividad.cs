using SIGEMI.Negocio;

namespace SIGEMI;

/// <summary>Avisa a la sesión cada vez que se usa el teclado o el ratón (A5, DA-07).</summary>
internal class FiltroActividad(SesionActual sesion) : IMessageFilter
{
    private const int TeclaPresionada = 0x0100;
    private const int TeclaDeSistema = 0x0104;
    private const int RatonSeMueve = 0x0200;
    private const int UltimoMensajeDeRaton = 0x020E;

    private Point _posicion = Cursor.Position;

    public bool PreFilterMessage(ref Message m)
    {
        bool teclado = m.Msg is TeclaPresionada or TeclaDeSistema;
        bool raton = m.Msg is > RatonSeMueve and <= UltimoMensajeDeRaton;

        // Windows repite el mensaje de movimiento aunque el ratón esté quieto: se compara la posición
        if (m.Msg == RatonSeMueve && Cursor.Position != _posicion)
        {
            _posicion = Cursor.Position;
            raton = true;
        }
        if (teclado || raton)
        {
            sesion.RegistrarActividad();
        }
        return false;
    }
}
