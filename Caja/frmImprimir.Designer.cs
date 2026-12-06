namespace Caja
{
    partial class frmImprimir
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtPasaporte = new TextBox();
            btnBuscar = new Button();
            pbVista = new PictureBox();
            lblEstado = new Label();
            btnImprimir = new Button();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)pbVista).BeginInit();
            SuspendLayout();
            //
            // label1
            //
            label1.AutoSize = true;
            label1.Location = new Point(20, 20);
            label1.Name = "label1";
            label1.Size = new Size(122, 15);
            label1.TabIndex = 0;
            label1.Text = "Número de pasaporte";
            //
            // txtPasaporte
            //
            txtPasaporte.Location = new Point(20, 40);
            txtPasaporte.Name = "txtPasaporte";
            txtPasaporte.Size = new Size(180, 23);
            txtPasaporte.TabIndex = 1;
            //
            // btnBuscar
            //
            btnBuscar.Location = new Point(215, 39);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(95, 25);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "&Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            //
            // pbVista
            //
            pbVista.Location = new Point(20, 84);
            pbVista.Name = "pbVista";
            pbVista.Size = new Size(625, 440);
            pbVista.SizeMode = PictureBoxSizeMode.Zoom;
            pbVista.TabIndex = 3;
            pbVista.TabStop = false;
            //
            // lblEstado
            //
            lblEstado.Location = new Point(20, 534);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(625, 36);
            lblEstado.TabIndex = 4;
            lblEstado.Text = "Busque un pasaporte para ver cómo quedará impreso.";
            //
            // btnImprimir
            //
            btnImprimir.Location = new Point(20, 580);
            btnImprimir.Name = "btnImprimir";
            btnImprimir.Size = new Size(110, 25);
            btnImprimir.TabIndex = 5;
            btnImprimir.Text = "&Imprimir";
            btnImprimir.UseVisualStyleBackColor = true;
            btnImprimir.Click += btnImprimir_Click;
            //
            // btnCancelar
            //
            btnCancelar.Location = new Point(145, 580);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(110, 25);
            btnCancelar.TabIndex = 6;
            btnCancelar.Text = "&Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            //
            // frmImprimir
            //
            AcceptButton = btnBuscar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 640);
            Controls.Add(btnCancelar);
            Controls.Add(btnImprimir);
            Controls.Add(lblEstado);
            Controls.Add(pbVista);
            Controls.Add(btnBuscar);
            Controls.Add(txtPasaporte);
            Controls.Add(label1);
            Name = "frmImprimir";
            Text = "Imprimir pasaporte";
            ((System.ComponentModel.ISupportInitialize)pbVista).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtPasaporte;
        private Button btnBuscar;
        private PictureBox pbVista;
        private Label lblEstado;
        private Button btnImprimir;
        private Button btnCancelar;
    }
}
