using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ProyectoCriaturasApp
{
    public class ComunicacionTCPServidor
    {
        private const int CONEXIONES_ACTIVAS = 2;
        private readonly TcpListener servidor;
        private volatile bool servidorActivo;
        private readonly SemaphoreSlim limiteConexiones = new SemaphoreSlim(CONEXIONES_ACTIVAS, CONEXIONES_ACTIVAS);
        private readonly ConcurrentDictionary<string, Func<JToken, object>> comandos = new();
        //Significa que varios threads pueden leer o escribir al mismo tiempo sin que ocurra una excepción ni corrupción de datos.
        /*Esto significa que el valor guardado en el diccionario es una función (delegado) con la siguiente firma: ConcurrentDictionary<TKey, TValue>
         * JToken → es el parámetro de entrada, proveniente del JSON recibido del cliente.
                (Ejemplo: un jugador en formato JSON o un ID de tipo entero.)
                object → es el resultado que la función devuelve, y que el servidor enviará de vuelta al cliente en la respuesta.
         */
        public ComunicacionTCPServidor(string direccionIp, int puerto)
        {
            servidor = new TcpListener(IPAddress.Parse(direccionIp), puerto);
        }

        /// <summary>
        /// Registra un comando que podrá ser invocado por el cliente.
        /// </summary>
        public void RegistrarComando(string nombreComando, Func<JToken, object> accion)
        {
            comandos[nombreComando] = accion;
        }

        /// <summary>
        /// Inicia el servidor y comienza a escuchar solicitudes.
        /// </summary>
        public void Iniciar()
        {
            servidorActivo = true;
            servidor.Start();

            var hiloAceptador = new Thread(AceptarClientes) { IsBackground = true };
            hiloAceptador.Start();
        }

        /// <summary>
        /// Detiene el servidor y libera los recursos.
        /// </summary>
        public void Detener()
        {
            servidorActivo = false;
            try { servidor.Stop(); } catch { /* ignorar errores al detener */ }
        }

        private void AceptarClientes()
        {
            while (servidorActivo)
            {
                try
                {
                    var cliente = servidor.AcceptTcpClient();

                    // Intentar tomar cupo SIN bloquear
                    if (!limiteConexiones.Wait(0))
                    {
                        // No hay cupo: enviar respuesta amable y cerrar
                        try
                        {
                            using var flujo = cliente.GetStream();
                            using var escritor = new StreamWriter(flujo, Encoding.UTF8, 1024, leaveOpen: false)
                            { AutoFlush = true };

                            var json = JsonConvert.SerializeObject(new
                            {
                                Exito = false,
                                Error = string.Format("El servidor alcanzó el máximo de conexiones activas ({0}). Intente nuevamente en unos minutos.", CONEXIONES_ACTIVAS)
                            });

                            escritor.WriteLine(json);
                        }
                        catch
                        {
                            // Ignorar errores al avisar; de todos modos cerramos.
                        }
                        finally
                        {
                            try { cliente.Close(); cliente.Dispose(); } catch { }
                        }

                        // Volver a aceptar a otros clientes sin bloquearse
                        continue;
                    }

                    // Hay cupo: atender en un subproceso
                    var hiloCliente = new Thread(AtenderCliente) { IsBackground = true };
                    hiloCliente.Start(cliente);
                }
                catch (SocketException)
                {
                    if (!servidorActivo) break;
                }
            }
        }


        private void AtenderCliente(object objetoCliente)
        {
            var cliente = (TcpClient)objetoCliente;

            using var flujo = cliente.GetStream();
            using var lector = new StreamReader(flujo, Encoding.UTF8, false, 1024, leaveOpen: false);
            using var escritor = new StreamWriter(flujo, Encoding.UTF8, 1024, leaveOpen: false) { AutoFlush = true };

            try
            {
                while (servidorActivo)
                {
                    var mensaje = lector.ReadLine();
                    if (mensaje is null) break;

                    var respuesta = ProcesarSolicitud(mensaje);
                    escritor.WriteLine(respuesta);
                }
            }
            catch
            {
                // Cliente desconectado o error en la comunicación
            }
            finally
            {
                cliente.Close();
                limiteConexiones.Release();
            }
        }

        private string ProcesarSolicitud(string mensajeJson)
        {
            try
            {
                var objeto = JObject.Parse(mensajeJson);
                var comando = objeto["Metodo"]?.Value<string>();
                var datos = objeto["Entidad"];

                if (string.IsNullOrWhiteSpace(comando) || !comandos.TryGetValue(comando, out var accion))
                {
                    return JsonConvert.SerializeObject(new { Exito = false, Error = $"Comando no reconocido: {comando}" });
                }

                var resultado = accion(datos!);
                return JsonConvert.SerializeObject(new { Exito = true, Datos = resultado });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new { Exito = false, Error = ex.Message });
            }
        }
    }
}
