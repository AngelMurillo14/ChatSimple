using System.Net;
using System.IO;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.ComponentModel;
//using System.Net.Http.Json;
namespace ChatSimple
{
    public partial class Form1 : Form
    {
        private TcpClient cliente;
        private StreamReader reader;
        private StreamWriter writer;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private async void btnIniciarServidor_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Esta aplicacion es el Servidor?", "Sistema", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            try
            {
                if (respuesta == DialogResult.Yes)
                {
                    int port = int.Parse(txtPuerto.Text);
                    TcpListener server = new TcpListener(IPAddress.Any, port);
                    server.Start();
                    string ip = getIP();
                    rtbHistorial.AppendText("Servidor iniciado en IP: " + ip + " Puerto: " + port + "\n");

                    //Esperar a que un cliente se conecte de una manera asincrona
                    cliente = await server.AcceptTcpClientAsync();
                    rtbHistorial.AppendText("Cliente conectado! \n");

                    ConfigurarStreams();
                    _ = RecibirMensajes();
                }
                else
                {
                    string ip = txtIP.Text;
                    int port = int.Parse(txtPuerto.Text);

                    cliente = new TcpClient();
                    rtbHistorial.AppendText("Conectando  al servidor... \n");

                    await cliente.ConnectAsync(ip, port);
                    rtbHistorial.AppendText("Conectado");

                    ConfigurarStreams();
                    _ = RecibirMensajes();


                }
                
            }
            catch (Exception ex) {
                MessageBox.Show("Error: " + ex.ToString());
            }
        }

        private string getIP()
        {
            string hostName = Dns.GetHostName();
            string myIP = "";
            IPHostEntry host = Dns.GetHostEntry(hostName);

            foreach(IPAddress ip in host.AddressList)
            {
                if(ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    myIP = ip.ToString();
                    break;
                }
            }
            return myIP;
        }
        private void ConfigurarStreams()
        {
            NetworkStream stream = cliente.GetStream();
            reader = new StreamReader(stream);
            writer = new StreamWriter(stream) { AutoFlush = true };
        }
        private async Task RecibirMensajes()
        {
            try
            {
                while (cliente != null && cliente.Connected)
                {
                    string mensajeRecibido = await reader.ReadLineAsync();
                    if (mensajeRecibido != null)
                    {
                        rtbHistorial.Invoke((MethodInvoker)delegate
                        {
                            rtbHistorial.AppendText("Extraño:" + mensajeRecibido + "\n");
                        });
                    }
                }
            }
            catch (Exception)
            {
                rtbHistorial.Invoke((MethodInvoker)delegate
                {
                    rtbHistorial.AppendText("cliente desconectado.\n");
                });
            }
        }

        private async void btnEnviar_Click(object sender, EventArgs e)
        {
            if (cliente != null && cliente.Connected &&
                !string.IsNullOrWhiteSpace(txtMensaje.Text))
            {
                try
                {
                    string mensaje = txtMensaje.Text;
                    await writer.WriteLineAsync(mensaje);

                    rtbHistorial.AppendText("Yo: " + mensaje + "\n");
                    txtMensaje.Clear();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " +
                       ex.ToString());
                }
            }
            else
            {
                MessageBox.Show("No hay clientes conectados", "Sistema"
                    , MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}