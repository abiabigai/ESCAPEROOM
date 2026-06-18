namespace EscapeRoom
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pictureBoxHabitacion = new System.Windows.Forms.PictureBox();
            this.panelInventario = new System.Windows.Forms.Panel();
            this.lblLlaveSalida = new System.Windows.Forms.Label();
            this.lblNota = new System.Windows.Forms.Label();
            this.lblPerilla = new System.Windows.Forms.Label();
            this.lblLlaveEscritorio = new System.Windows.Forms.Label();
            this.btnArriba = new System.Windows.Forms.Button();
            this.btnAbajo = new System.Windows.Forms.Button();
            this.btnIzquierda = new System.Windows.Forms.Button();
            this.btnDerecha = new System.Windows.Forms.Button();
            this.btnIdioma = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxHabitacion)).BeginInit();
            this.panelInventario.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBoxHabitacion
            // 
            this.pictureBoxHabitacion.Location = new System.Drawing.Point(0, 0);
            this.pictureBoxHabitacion.Name = "pictureBoxHabitacion";
            this.pictureBoxHabitacion.Size = new System.Drawing.Size(1024, 1024);
            this.pictureBoxHabitacion.TabIndex = 0;
            this.pictureBoxHabitacion.TabStop = false;
            this.pictureBoxHabitacion.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxHabitacion.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pictureBoxHabitacion_MouseClick);
            // 
            // panelInventario
            // 
            this.panelInventario.Controls.Add(this.lblLlaveSalida);
            this.panelInventario.Controls.Add(this.lblNota);
            this.panelInventario.Controls.Add(this.lblPerilla);
            this.panelInventario.Controls.Add(this.lblLlaveEscritorio);
            this.panelInventario.Controls.Add(this.btnArriba);
            this.panelInventario.Controls.Add(this.btnAbajo);
            this.panelInventario.Controls.Add(this.btnIzquierda);
            this.panelInventario.Controls.Add(this.btnDerecha);
            this.panelInventario.Controls.Add(this.btnIdioma);
            this.panelInventario.Location = new System.Drawing.Point(1024, 0);
            this.panelInventario.Name = "panelInventario";
            this.panelInventario.Size = new System.Drawing.Size(200, 1024);
            this.panelInventario.TabIndex = 1;
            // 
            // btnIdioma
            // 
            this.btnIdioma.Location = new System.Drawing.Point(10, 5);
            this.btnIdioma.Name = "btnIdioma";
            this.btnIdioma.Size = new System.Drawing.Size(75, 23);
            this.btnIdioma.TabIndex = 8;
            this.btnIdioma.Text = "Idioma";
            this.btnIdioma.UseVisualStyleBackColor = true;
            this.btnIdioma.Click += new System.EventHandler(this.btnIdioma_Click);
            // 
            // lblLlaveSalida
            // 
            this.lblLlaveSalida.AutoSize = true;
            this.lblLlaveSalida.Location = new System.Drawing.Point(10, 90);
            this.lblLlaveSalida.Name = "lblLlaveSalida";
            this.lblLlaveSalida.Size = new System.Drawing.Size(80, 13);
            this.lblLlaveSalida.TabIndex = 7;
            this.lblLlaveSalida.Text = "Llave Salida: No";
            // 
            // lblNota
            // 
            this.lblNota.AutoSize = true;
            this.lblNota.Location = new System.Drawing.Point(10, 70);
            this.lblNota.Name = "lblNota";
            this.lblNota.Size = new System.Drawing.Size(46, 13);
            this.lblNota.TabIndex = 6;
            this.lblNota.Text = "Nota: No";
            // 
            // lblPerilla
            // 
            this.lblPerilla.AutoSize = true;
            this.lblPerilla.Location = new System.Drawing.Point(10, 50);
            this.lblPerilla.Name = "lblPerilla";
            this.lblPerilla.Size = new System.Drawing.Size(49, 13);
            this.lblPerilla.TabIndex = 5;
            this.lblPerilla.Text = "Perilla: No";
            // 
            // lblLlaveEscritorio
            // 
            this.lblLlaveEscritorio.AutoSize = true;
            this.lblLlaveEscritorio.Location = new System.Drawing.Point(10, 30);
            this.lblLlaveEscritorio.Name = "lblLlaveEscritorio";
            this.lblLlaveEscritorio.Size = new System.Drawing.Size(106, 13);
            this.lblLlaveEscritorio.TabIndex = 4;
            this.lblLlaveEscritorio.Text = "Llave Escritorio: No";
            // 
            // btnArriba
            // 
            this.btnArriba.Location = new System.Drawing.Point(60, 340);
            this.btnArriba.Name = "btnArriba";
            this.btnArriba.Size = new System.Drawing.Size(75, 23);
            this.btnArriba.TabIndex = 3;
            this.btnArriba.Text = "Arriba";
            this.btnArriba.UseVisualStyleBackColor = true;
            this.btnArriba.Click += new System.EventHandler(this.btnArriba_Click);
            // 
            // btnAbajo
            // 
            this.btnAbajo.Location = new System.Drawing.Point(60, 400);
            this.btnAbajo.Name = "btnAbajo";
            this.btnAbajo.Size = new System.Drawing.Size(75, 23);
            this.btnAbajo.TabIndex = 2;
            this.btnAbajo.Text = "Abajo";
            this.btnAbajo.UseVisualStyleBackColor = true;
            this.btnAbajo.Click += new System.EventHandler(this.btnAbajo_Click);
            // 
            // btnIzquierda
            // 
            this.btnIzquierda.Location = new System.Drawing.Point(10, 370);
            this.btnIzquierda.Name = "btnIzquierda";
            this.btnIzquierda.Size = new System.Drawing.Size(75, 23);
            this.btnIzquierda.TabIndex = 1;
            this.btnIzquierda.Text = "Izquierda";
            this.btnIzquierda.UseVisualStyleBackColor = true;
            this.btnIzquierda.Click += new System.EventHandler(this.btnIzquierda_Click);
            // 
            // btnDerecha
            // 
            this.btnDerecha.Location = new System.Drawing.Point(110, 370);
            this.btnDerecha.Name = "btnDerecha";
            this.btnDerecha.Size = new System.Drawing.Size(75, 23);
            this.btnDerecha.TabIndex = 0;
            this.btnDerecha.Text = "Derecha";
            this.btnDerecha.UseVisualStyleBackColor = true;
            this.btnDerecha.Click += new System.EventHandler(this.btnDerecha_Click);
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1224, 1024);
            this.Controls.Add(this.pictureBoxHabitacion);
            this.Controls.Add(this.panelInventario);
            this.Name = "Form1";
            this.Text = "Escape Room";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxHabitacion)).EndInit();
            this.panelInventario.ResumeLayout(false);
            this.panelInventario.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.PictureBox pictureBoxHabitacion;
        private System.Windows.Forms.Panel panelInventario;
        private System.Windows.Forms.Button btnDerecha;
        private System.Windows.Forms.Button btnIzquierda;
        private System.Windows.Forms.Button btnAbajo;
        private System.Windows.Forms.Button btnArriba;
        private System.Windows.Forms.Button btnIdioma;
        private System.Windows.Forms.Label lblLlaveEscritorio;
        private System.Windows.Forms.Label lblPerilla;
        private System.Windows.Forms.Label lblNota;
        private System.Windows.Forms.Label lblLlaveSalida;

        #endregion
    }
}

