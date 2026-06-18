using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Media;

namespace EscapeRoom
{
    public class JuegoController
    {
        private readonly EstadoJuego estado;

        public JuegoController(EstadoJuego estadoJuego)
        {
            estado = estadoJuego ?? throw new ArgumentNullException(nameof(estadoJuego));
        }

        // Navegación
        public void GirarIzquierda()
        {
            if (estado.DireccionActual == Direccion.Techo) return;

            switch (estado.DireccionActual)
            {
                case Direccion.Norte:
                    estado.DireccionActual = Direccion.Oeste;
                    break;
                case Direccion.Oeste:
                    estado.DireccionActual = Direccion.Sur;
                    break;
                case Direccion.Sur:
                    estado.DireccionActual = Direccion.Este;
                    break;
                case Direccion.Este:
                    estado.DireccionActual = Direccion.Norte;
                    break;
            }
        }

        public void GirarDerecha()
        {
            if (estado.DireccionActual == Direccion.Techo) return;

            switch (estado.DireccionActual)
            {
                case Direccion.Norte:
                    estado.DireccionActual = Direccion.Este;
                    break;
                case Direccion.Este:
                    estado.DireccionActual = Direccion.Sur;
                    break;
                case Direccion.Sur:
                    estado.DireccionActual = Direccion.Oeste;
                    break;
                case Direccion.Oeste:
                    estado.DireccionActual = Direccion.Norte;
                    break;
            }
        }

        public void MirarArriba()
        {
            estado.DireccionPrevia = estado.DireccionActual;
            estado.DireccionActual = Direccion.Techo;
        }

        public void MirarAbajo()
        {
            if (estado.DireccionActual == Direccion.Techo)
            {
                estado.DireccionActual = estado.DireccionPrevia;
            }
        }

        // Soporte para música de fondo
        private MediaPlayer reproductorMusica;

        public void IniciarMusicaFondo()
        {
            var baseDir = AppDomain.CurrentDomain.BaseDirectory ?? string.Empty;
            var ruta = Path.Combine(baseDir, "Assets", "Audio", "musica_fondo.wav");

            // MediaPlayer se inicializa en el hilo de UI
            try
            {
                if (!File.Exists(ruta)) return;

                if (reproductorMusica == null)
                {
                    reproductorMusica = new MediaPlayer();
                    reproductorMusica.Open(new Uri(ruta));
                    
                    // Configurar bucle infinito al terminar la pista
                    reproductorMusica.MediaEnded += (s, e) =>
                    {
                        reproductorMusica.Position = TimeSpan.Zero;
                        reproductorMusica.Play();
                    };
                }
                reproductorMusica.Play();
            }
            catch
            {
                // Ignorar error al cargar música
            }
        }

        public void DetenerMusicaFondo()
        {
            try
            {
                reproductorMusica?.Stop();
                reproductorMusica?.Close();
                reproductorMusica = null;
            }
            catch
            {
                // Ignorar
            }
        }

        // Interacciones
        public bool InteractuarConLampara()
        {
            if (estado.DireccionActual == Direccion.Techo && !estado.LamparaMovida && estado.TieneNota)
            {
                estado.LamparaMovida = true;
                estado.TieneLlaveEscritorio = true; // Recolección automática de la llave al caer
                ReproducirSonido("llave_cae.wav");
                return true;
            }
            return false;
        }

        public bool RecogerLlaveEscritorio()
        {
            // Ya no es necesario que el usuario busque la llave en el suelo
            return false;
        }

        public bool InteractuarConCajon()
        {
            if (!estado.CajonEscritorioAbierto)
            {
                if (estado.TieneLlaveEscritorio)
                {
                    estado.CajonEscritorioAbierto = true;
                    estado.TieneLlaveEscritorio = false;
                    ReproducirSonido("abrir_cerradura.wav");
                    return true;
                }
                else
                {
                    ReproducirSonido("error.wav");
                }
            }
            return false;
        }

        public bool RecogerPerilla()
        {
            if (estado.CajonEscritorioAbierto && !estado.TienePerilla && !estado.PerillaColocada && !estado.CajaFuerteAbierta)
            {
                estado.TienePerilla = true;
                ReproducirSonido("click.wav");
                return true;
            }
            return false;
        }

        public bool InteractuarConCuadro()
        {
            if (!estado.CuadroMovido)
            {
                estado.CuadroMovido = true;
                ReproducirSonido("cuadro_cae.wav");
                return true;
            }
            return false;
        }

        public bool RecogerNota()
        {
            if (estado.CuadroMovido && !estado.TieneNota)
            {
                estado.TieneNota = true;
                ReproducirSonido("click.wav");
                return true;
            }
            return false;
        }

        public bool IntentarColocarPerilla()
        {
            if (estado.TienePerilla && !estado.PerillaColocada && !estado.CajaFuerteAbierta)
            {
                estado.TienePerilla = false;
                estado.PerillaColocada = true;
                ReproducirSonido("colocar_perilla.wav");
                return true;
            }

            return false;
        }

        public bool ValidarCombinacion(string codigo)
        {
            if (!estado.PerillaColocada || estado.CajaFuerteAbierta) return false;

            if (codigo == "1845")
            {
                estado.CajaFuerteAbierta = true;
                estado.TieneLlaveSalida = true;
                ReproducirSonido("abrir_cerradura.wav");
                return true;
            }
            else
            {
                ReproducirSonido("error.wav");
                return false;
            }
        }

        public bool InteractuarConPuerta()
        {
            if (estado.TieneLlaveSalida)
            {
                estado.PuertaSalidaAbierta = true;
                ReproducirSonido("victoria.wav");
                return true;
            }
            else
            {
                ReproducirSonido("error.wav");
                return false;
            }
        }

        // Reproducción de sonido usando SoundPlayer en un hilo de fondo
        private void ReproducirSonido(string nombreArchivo)
        {
            if (string.IsNullOrWhiteSpace(nombreArchivo)) return;

            var baseDir = AppDomain.CurrentDomain.BaseDirectory ?? string.Empty;
            var ruta = Path.Combine(baseDir, "Assets", "Audio", nombreArchivo);

            try
            {
                if (!File.Exists(ruta)) return;

                // Crear un MediaPlayer temporal para la reproduccion concurrente
                var player = new MediaPlayer();
                player.Open(new Uri(ruta));
                player.Play();

                // Liberar recursos al terminar de reproducir el efecto
                player.MediaEnded += (s, e) =>
                {
                    player.Close();
                };
            }
            catch
            {
                // Ignorar errores de reproducción para no romper la lógica del juego
            }
        }
    }
}
