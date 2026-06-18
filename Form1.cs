using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EscapeRoom
{
    public partial class Form1 : Form
    {
        private readonly EstadoJuego estado;
        private readonly JuegoController controlador;
        private readonly Label lblTituloJuego;
        private readonly Label lblCreditosJuego;

        public Form1()
        {
            InitializeComponent();

            estado = new EstadoJuego();
            controlador = new JuegoController(estado);

            // Inicializar etiquetas de créditos dinámicamente con buena presentación
            lblTituloJuego = new Label();
            lblTituloJuego.Font = new Font("Georgia", 11F, FontStyle.Bold | FontStyle.Italic);
            lblTituloJuego.ForeColor = Color.DarkRed;
            lblTituloJuego.TextAlign = ContentAlignment.MiddleCenter;
            lblTituloJuego.AutoSize = false;
            panelInventario.Controls.Add(lblTituloJuego);

            lblCreditosJuego = new Label();
            lblCreditosJuego.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular);
            lblCreditosJuego.ForeColor = Color.DimGray;
            lblCreditosJuego.TextAlign = ContentAlignment.MiddleCenter;
            lblCreditosJuego.AutoSize = false;
            panelInventario.Controls.Add(lblCreditosJuego);

            // Estilizar botón de Idioma
            btnIdioma.Cursor = Cursors.Hand;
            btnIdioma.FlatStyle = FlatStyle.Flat;
            btnIdioma.FlatAppearance.BorderSize = 1;
            btnIdioma.FlatAppearance.BorderColor = Color.Silver;
            btnIdioma.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnIdioma.BackColor = Color.WhiteSmoke;

            // Iniciar la música de fondo de ambiente
            controlador.IniciarMusicaFondo();

            // Configurar interactividad en etiquetas de inventario
            lblLlaveEscritorio.Click += LblLlaveEscritorio_Click;
            lblPerilla.Click += LblPerilla_Click;
            lblNota.Click += LblNota_Click;
            lblLlaveSalida.Click += LblLlaveSalida_Click;

            lblLlaveEscritorio.Cursor = Cursors.Hand;
            lblPerilla.Cursor = Cursors.Hand;
            lblNota.Cursor = Cursors.Hand;
            lblLlaveSalida.Cursor = Cursors.Hand;

            // Asegurarse de detener la música al cerrar el formulario
            this.FormClosing += (s, e) => controlador.DetenerMusicaFondo();

            // Ajustar dinámicamente el tamaño inicial de la ventana
            try
            {
                // Medir el alto disponible en pantalla (excluyendo barra de tareas)
                int altoPantalla = Screen.PrimaryScreen.WorkingArea.Height;
                
                // Usar el 65% del alto de la pantalla para tamaño mediano adaptable
                int altoInicial = (int)(altoPantalla * 0.65);
                if (altoInicial < 500) altoInicial = 500; // Límite inferior para evitar que sea muy pequeño
                
                int anchoInicial = altoInicial * 4 / 3;
                this.ClientSize = new Size(anchoInicial, altoInicial);
            }
            catch
            {
                // Tamaño por defecto si falla la medicion de pantalla (ej. entorno de pruebas)
                this.ClientSize = new Size(960, 720);
            }

            ActualizarPantalla();
        }

        private void LblLlaveEscritorio_Click(object sender, EventArgs e)
        {
            if (estado.TieneLlaveEscritorio)
            {
                MessageBox.Show(IdiomaManager.Obtener("MsgLlaveEscritorio"), IdiomaManager.Obtener("TituloLlaveEscritorio"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void LblPerilla_Click(object sender, EventArgs e)
        {
            if (estado.TienePerilla)
            {
                MessageBox.Show(IdiomaManager.Obtener("MsgPerilla"), IdiomaManager.Obtener("TituloPerilla"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void LblNota_Click(object sender, EventArgs e)
        {
            if (estado.TieneNota)
            {
                MessageBox.Show(IdiomaManager.Obtener("MsgNotaPoema"), IdiomaManager.Obtener("TituloNota"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void LblLlaveSalida_Click(object sender, EventArgs e)
        {
            if (estado.TieneLlaveSalida)
            {
                MessageBox.Show(IdiomaManager.Obtener("MsgLlaveSalida"), IdiomaManager.Obtener("TituloLlaveSalida"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnIdioma_Click(object sender, EventArgs e)
        {
            IdiomaManager.IdiomaActual = IdiomaManager.IdiomaActual == Idioma.Espanol ? Idioma.Ingles : Idioma.Espanol;
            ActualizarPantalla();
        }

        private void ActualizarPantalla()
        {
            // Cargar imagen según dirección
            string baseDir = AppDomain.CurrentDomain.BaseDirectory ?? string.Empty;
            string carpeta = Path.Combine(baseDir, "Assets", "Imagenes");
            string archivo = "techo.png";

            switch (estado.DireccionActual)
            {
                case Direccion.Norte:
                    archivo = "pared_norte.png";
                    break;
                case Direccion.Este:
                    archivo = "pared_este.png";
                    break;
                case Direccion.Sur:
                    if (!estado.CuadroMovido)
                    {
                        archivo = "pared_sur_inicial.png";
                    }
                    else if (estado.CuadroMovido && !estado.TieneNota)
                    {
                        archivo = "pared_sur_caida.png";
                    }
                    else
                    {
                        archivo = "pared_sur_recogido.png";
                    }
                    break;
                case Direccion.Oeste:
                    archivo = "pared_oeste.png";
                    break;
                case Direccion.Techo:
                    archivo = "techo.png";
                    break;
            }

            string rutaImagen = Path.Combine(carpeta, archivo);
            if (File.Exists(rutaImagen))
            {
                try
                {
                    using (var bmp = new Bitmap(rutaImagen))
                    {
                        pictureBoxHabitacion.Image?.Dispose();
                        pictureBoxHabitacion.Image = new Bitmap(bmp);
                    }
                }
                catch
                {
                    // Ignorar errores de carga de imagen
                }
            }

            // Traducir textos dinámicos de UI
            lblTituloJuego.Text = IdiomaManager.Obtener("TituloJuego");
            lblCreditosJuego.Text = IdiomaManager.Obtener("CreditosJuego");
            btnIdioma.Text = IdiomaManager.Obtener("BtnIdioma");
            btnArriba.Text = IdiomaManager.Obtener("BtnArriba");
            btnAbajo.Text = IdiomaManager.Obtener("BtnAbajo");
            btnIzquierda.Text = IdiomaManager.Obtener("BtnIzquierda");
            btnDerecha.Text = IdiomaManager.Obtener("BtnDerecha");

            // Actualizar inventario (con instrucciones de interactividad)
            string siVer = IdiomaManager.Obtener("SiVer");
            string siLeer = IdiomaManager.Obtener("SiLeer");
            string no = IdiomaManager.Obtener("No");
            string instalada = IdiomaManager.Obtener("Instalada");

            lblLlaveEscritorio.Text = IdiomaManager.Obtener("InvLlaveEscritorio") + (estado.TieneLlaveEscritorio ? siVer : no);
            lblPerilla.Text = IdiomaManager.Obtener("InvPerilla") + (estado.TienePerilla ? siVer : (estado.PerillaColocada ? instalada : no));
            lblNota.Text = IdiomaManager.Obtener("InvNota") + (estado.TieneNota ? siLeer : no);
            lblLlaveSalida.Text = IdiomaManager.Obtener("InvLlaveSalida") + (estado.TieneLlaveSalida ? siVer : no);

            // Habilitar/deshabilitar botones
            bool enTecho = estado.DireccionActual == Direccion.Techo;
            btnArriba.Enabled = !enTecho;
            btnAbajo.Enabled = enTecho;
            btnIzquierda.Enabled = !enTecho;
            btnDerecha.Enabled = !enTecho;
        }

        private void btnIzquierda_Click(object sender, EventArgs e)
        {
            controlador.GirarIzquierda();
            ActualizarPantalla();
        }

        private void btnDerecha_Click(object sender, EventArgs e)
        {
            controlador.GirarDerecha();
            ActualizarPantalla();
        }

        private void btnArriba_Click(object sender, EventArgs e)
        {
            controlador.MirarArriba();
            ActualizarPantalla();
        }

        private void btnAbajo_Click(object sender, EventArgs e)
        {
            controlador.MirarAbajo();
            ActualizarPantalla();
        }

        private void pictureBoxHabitacion_MouseClick(object sender, MouseEventArgs e)
        {
            int x = e.X * 600 / pictureBoxHabitacion.Width;
            int y = e.Y * 600 / pictureBoxHabitacion.Height;

            void AlwaysUpdate() => ActualizarPantalla();

            switch (estado.DireccionActual)
            {
                case Direccion.Techo:
                    // Lámpara
                    var rectLampara = new Rectangle(200, 234, 188, 234);
                    if (rectLampara.Contains(x, y))
                    {
                        if (controlador.InteractuarConLampara())
                        {
                            MessageBox.Show(IdiomaManager.Obtener("MsgLamparaCae"), IdiomaManager.Obtener("TituloObjetoObtenido"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            if (!estado.TieneNota)
                            {
                                MessageBox.Show(IdiomaManager.Obtener("MsgLamparaFirme"), IdiomaManager.Obtener("TituloLampara"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                            else
                            {
                                MessageBox.Show(IdiomaManager.Obtener("MsgLamparaSilencio"), IdiomaManager.Obtener("TituloLampara"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                        AlwaysUpdate();
                        return;
                    }
                    break;

                case Direccion.Norte:
                    var rectPuerta = new Rectangle(210, 205, 175, 345);
                    if (rectPuerta.Contains(x, y))
                    {
                        if (controlador.InteractuarConPuerta())
                        {
                            AlwaysUpdate();
                            MessageBox.Show(IdiomaManager.Obtener("MsgPuertaEscape"), IdiomaManager.Obtener("TituloVictoria"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show(IdiomaManager.Obtener("MsgPuertaCerrada"), IdiomaManager.Obtener("TituloPuertaSalida"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        AlwaysUpdate();
                        return;
                    }

                    var rectBusto = new Rectangle(260, 40, 75, 125);
                    if (rectBusto.Contains(x, y))
                    {
                        MessageBox.Show(IdiomaManager.Obtener("MsgBustoPalas"), IdiomaManager.Obtener("TituloBustoPalas"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                        AlwaysUpdate();
                        return;
                    }

                    // Escritorio izquierdo (Mesa auxiliar con libros)
                    var rectMesa = new Rectangle(0, 445, 130, 155);
                    if (rectMesa.Contains(x, y))
                    {
                        if (estado.TieneNota)
                        {
                            MessageBox.Show(IdiomaManager.Obtener("MsgMesaLibrosPista"), IdiomaManager.Obtener("TituloMesaLibros"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show(IdiomaManager.Obtener("MsgMesaLibrosSinPista"), IdiomaManager.Obtener("TituloMesaLibros"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        AlwaysUpdate();
                        return;
                    }
                    break;

                case Direccion.Oeste:
                    var rectCajon = new Rectangle(222, 375, 140, 41);
                    if (rectCajon.Contains(x, y))
                    {
                        if (estado.CajonEscritorioAbierto)
                        {
                            if (controlador.RecogerPerilla())
                            {
                                MessageBox.Show(IdiomaManager.Obtener("MsgCajonEncontrado"), IdiomaManager.Obtener("TituloObjetoObtenido"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show(IdiomaManager.Obtener("MsgCajonVacio"), IdiomaManager.Obtener("TituloCajonAbierto"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                        else
                        {
                            if (controlador.InteractuarConCajon())
                            {
                                MessageBox.Show(IdiomaManager.Obtener("MsgCajonAbiertoExito"), IdiomaManager.Obtener("TituloCajonAbierto"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                                // Intentar recoger perilla inmediatamente al abrir
                                if (controlador.RecogerPerilla())
                                {
                                    MessageBox.Show(IdiomaManager.Obtener("MsgCajonEncontrado"), IdiomaManager.Obtener("TituloObjetoObtenido"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                            }
                            else
                            {
                                MessageBox.Show(IdiomaManager.Obtener("MsgCajonCerrado"), IdiomaManager.Obtener("TituloCajonCerrado"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                        AlwaysUpdate();
                        return;
                    }

                    var rectLibro = new Rectangle(228, 290, 130, 75);
                    if (rectLibro.Contains(x, y))
                    {
                        MessageBox.Show(IdiomaManager.Obtener("MsgLibroAbierto"), IdiomaManager.Obtener("TituloLibroAbierto"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                        AlwaysUpdate();
                        return;
                    }
                    break;

                case Direccion.Sur:
                    var rectCuadro = new Rectangle(193, 158, 193, 234);
                    if (rectCuadro.Contains(x, y))
                    {
                        if (controlador.InteractuarConCuadro())
                        {
                            MessageBox.Show(IdiomaManager.Obtener("MsgRetratoMovido"), IdiomaManager.Obtener("TituloRetratoLeonora"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show(IdiomaManager.Obtener("MsgRetratoInclinado"), IdiomaManager.Obtener("TituloRetratoLeonora"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        AlwaysUpdate();
                        return;
                    }

                    var rectNota = new Rectangle(258, 492, 64, 41);
                    if (rectNota.Contains(x, y))
                    {
                        if (controlador.RecogerNota())
                        {
                            MessageBox.Show(IdiomaManager.Obtener("MsgNotaRecogida"), IdiomaManager.Obtener("TituloObjetoObtenido"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else if (estado.TieneNota)
                        {
                            MessageBox.Show(IdiomaManager.Obtener("MsgNotaYaTenes"), IdiomaManager.Obtener("TituloNotaSuelo"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        AlwaysUpdate();
                        return;
                    }
                    break;

                case Direccion.Este:
                    var rectCaja = new Rectangle(117, 258, 158, 158);
                    if (rectCaja.Contains(x, y))
                    {
                        if (!estado.CajaFuerteAbierta)
                        {
                            // Si no se ha colocado la perilla, intentar colocarla
                            if (!estado.PerillaColocada)
                            {
                                if (controlador.IntentarColocarPerilla())
                                {
                                    MessageBox.Show(IdiomaManager.Obtener("MsgCajaFuerteInstalada"), IdiomaManager.Obtener("TituloCajaFuerte"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else
                                {
                                    MessageBox.Show(IdiomaManager.Obtener("MsgCajaFuerteEjeVacio"), IdiomaManager.Obtener("TituloCajaFuerte"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    AlwaysUpdate();
                                    return; // Se detiene, no permite introducir código
                                }
                            }

                            // Si ya tiene la perilla, pedir el código
                            if (estado.PerillaColocada)
                            {
                                string codigo = InputBox.Show(IdiomaManager.Obtener("InputBoxCodigo"), IdiomaManager.Obtener("InputBoxTitulo"));
                                if (!string.IsNullOrEmpty(codigo))
                                {
                                    if (controlador.ValidarCombinacion(codigo))
                                    {
                                        MessageBox.Show(IdiomaManager.Obtener("MsgCajaFuerteAbiertaExito"), IdiomaManager.Obtener("TituloCajaFuerteAbierta"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                    else
                                    {
                                        MessageBox.Show(IdiomaManager.Obtener("MsgCajaFuerteIncorrecta"), IdiomaManager.Obtener("TituloCajaFuerte"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    }
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show(IdiomaManager.Obtener("MsgCajaFuerteVacia"), IdiomaManager.Obtener("TituloCajaFuerte"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }

                        AlwaysUpdate();
                        return;
                    }
                    break;
            }

            AlwaysUpdate();
        }

        private bool reescalando = false;

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (reescalando) return;

            reescalando = true;
            try
            {
                // Forzar que el ancho del área del cliente sea exactamente 4/3 del alto (Aspecto 4:3)
                int nuevoAlto = this.ClientSize.Height;
                if (nuevoAlto < 400) nuevoAlto = 400; // Altura mínima de seguridad para que quepan los controles

                int nuevoAncho = nuevoAlto * 4 / 3;

                // Redimensionar el área cliente manteniendo el aspecto
                this.ClientSize = new Size(nuevoAncho, nuevoAlto);

                // Acomodar los controles proporcionalmente
                AcomodarControlesProporcionalmente();
            }
            catch
            {
                // Ignorar posibles errores en diseño o inicialización de controles
            }
            finally
            {
                reescalando = false;
            }
        }

        private void AcomodarControlesProporcionalmente()
        {
            if (pictureBoxHabitacion == null || panelInventario == null) return;

            int altoCliente = this.ClientSize.Height;
            int anchoCliente = this.ClientSize.Width;

            // El PictureBox de la habitación siempre debe ser cuadrado (proporción 1:1)
            pictureBoxHabitacion.Location = new Point(0, 0);
            pictureBoxHabitacion.Size = new Size(altoCliente, altoCliente);

            // El Panel de Inventario ocupa el área restante a la derecha (ancho = altoCliente / 3)
            int anchoInventario = anchoCliente - altoCliente;
            panelInventario.Location = new Point(altoCliente, 0);
            panelInventario.Size = new Size(anchoInventario, altoCliente);

            // Acomodar los labels de inventario arriba de forma consecutiva para evitar empalmes
            int padding = 15;
            int espacioVertical = 15; // Espacio entre etiquetas

            // Posicionar botón de idioma
            btnIdioma.Width = anchoInventario - (padding * 2);
            btnIdioma.Height = 25;
            btnIdioma.Location = new Point(padding, 15);

            // Forzar el ancho de las etiquetas para que el texto haga wrap si es muy largo
            lblLlaveEscritorio.Width = anchoInventario - (padding * 2);
            lblPerilla.Width = anchoInventario - (padding * 2);
            lblNota.Width = anchoInventario - (padding * 2);
            lblLlaveSalida.Width = anchoInventario - (padding * 2);

            lblLlaveEscritorio.Location = new Point(padding, btnIdioma.Bottom + espacioVertical);
            
            // Posicionamiento dinámico secuencial (incluyendo lblNota)
            lblPerilla.Location = new Point(padding, lblLlaveEscritorio.Bottom + espacioVertical);
            lblNota.Location = new Point(padding, lblPerilla.Bottom + espacioVertical);
            lblLlaveSalida.Location = new Point(padding, lblNota.Bottom + espacioVertical);

            // Acomodar los botones de navegación al centro del panel de inventario
            int centroX = anchoInventario / 2;
            int centroY = altoCliente / 2;

            // Posiciones relativas para las flechas de navegación
            btnArriba.Location = new Point(centroX - btnArriba.Width / 2, centroY - 60);
            btnAbajo.Location = new Point(centroX - btnAbajo.Width / 2, centroY + 60);
            btnIzquierda.Location = new Point(centroX - btnIzquierda.Width - 10, centroY);
            btnDerecha.Location = new Point(centroX + 10, centroY);

            // Acomodar los créditos dinámicamente al fondo del panel de inventario
            int paddingFondo = 15;
            int altoCreditos = 80;
            int altoTitulo = 25;

            if (lblTituloJuego != null)
            {
                lblTituloJuego.Width = anchoInventario - (padding * 2);
                lblTituloJuego.Height = altoTitulo;
                lblTituloJuego.Location = new Point(padding, altoCliente - altoCreditos - altoTitulo - paddingFondo - 5);
            }

            if (lblCreditosJuego != null)
            {
                lblCreditosJuego.Width = anchoInventario - (padding * 2);
                lblCreditosJuego.Height = altoCreditos;
                lblCreditosJuego.Location = new Point(padding, altoCliente - altoCreditos - paddingFondo);
            }
        }
    }
}
