using ProyectoCriaturasApp.Entidades;
using ProyectoCriaturasApp.Negocio;

namespace ProyectoCriaturasApp
{
    public partial class FrmServidor : Form
    {
        static ComunicacionTCPServidor servidor;
        static LNJugador logicaJugador = new LNJugador();
        public FrmServidor()
        {
            InitializeComponent();
            servidor = new ComunicacionTCPServidor("127.0.0.1", 30000);
            RegistrarComandos();
        }

        private void RegistrarComandos()
        {
            servidor.RegistrarComando("Jugador.Login", datos =>
            {
                var usuario = datos?.ToObject<string>();
                BeginInvoke(new Action(() => ModificarListBox(usuario, true)));
                EscribirEnTextbox($"{usuario} se ha conectado.");
                return true;
            });

            servidor.RegistrarComando("Jugador.Logout", datos =>
            {
                var usuario = datos.ToObject<string>();
                BeginInvoke(new Action(() => ModificarListBox(usuario, false)));
                EscribirEnTextbox($"{usuario} se ha desconectado.");
                return true;
            });

            servidor.RegistrarComando("Jugador.ObtenerPorId", datos =>
            {
                var id = datos.ToObject<int>();
                return logicaJugador.ObtenerPorId(id);
            });

            servidor.RegistrarComando("Jugador.Crear", datos =>
            {
                var jugador = datos.ToObject<Jugador>();
                return logicaJugador.Crear(jugador);
            });

            servidor.RegistrarComando("Jugador.Listar", _ => logicaJugador.Listar());
        }

        private void frmCriaturas_Click(object sender, EventArgs e)
        {
            FrmCriaturas formCriaturas = new FrmCriaturas();
            formCriaturas.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            servidor.Iniciar();
            EscribirEnTextbox("Servidor iniciado en 127.0.0.1:30000");
        }

        private void btnDesconectar_Click(object sender, EventArgs e)
        {
            servidor.Detener();
            EscribirEnTextbox("Servidor detenido");
            lstUsuarios.Items.Clear();
        }

        private void ModificarListBox(string texto, bool agregar)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string, bool>(ModificarListBox), texto, agregar);
                return;
            }

            if (agregar)
                lstUsuarios.Items.Add(texto);
            else
                lstUsuarios.Items.Remove(texto);
        }

        private void EscribirEnTextbox(string texto)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(EscribirEnTextbox), texto);
                return;
            }
            txtBitacora.AppendText($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {texto}{Environment.NewLine}");

        }
    }
}
