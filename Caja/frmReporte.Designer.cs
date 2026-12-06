namespace Caja
{
    partial class frmReporte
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
            dtpFecha = new DateTimePicker();
            btnGenerar = new Button();
            label1 = new Label();
            label2 = new Label();
            lblSolicitudNormal = new Label();
            lblSolicitudesExpress = new Label();
            panel1 = new Panel();
            lblTotal = new Label();
            SuspendLayout();
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(215, 94);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(227, 23);
            dtpFecha.TabIndex = 0;
            // 
            // btnGenerar
            // 
            btnGenerar.Location = new Point(478, 94);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(75, 23);
            btnGenerar.TabIndex = 1;
            btnGenerar.Text = "&Generar";
            btnGenerar.UseVisualStyleBackColor = true;
            btnGenerar.Click += btnGenerar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(215, 154);
            label1.Name = "label1";
            label1.Size = new Size(99, 15);
            label1.TabIndex = 2;
            label1.Text = "Solicitud Normal:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(215, 187);
            label2.Name = "label2";
            label2.Size = new Size(98, 15);
            label2.TabIndex = 3;
            label2.Text = "Solicitud Express:";
            // 
            // lblSolicitudNormal
            // 
            lblSolicitudNormal.AutoSize = true;
            lblSolicitudNormal.Location = new Point(332, 154);
            lblSolicitudNormal.Name = "lblSolicitudNormal";
            lblSolicitudNormal.Size = new Size(159, 15);
            lblSolicitudNormal.TabIndex = 4;
            lblSolicitudNormal.Text = "Cuadre Solicitudes Normales";
            // 
            // lblSolicitudesExpress
            // 
            lblSolicitudesExpress.AutoSize = true;
            lblSolicitudesExpress.Location = new Point(332, 187);
            lblSolicitudesExpress.Name = "lblSolicitudesExpress";
            lblSolicitudesExpress.Size = new Size(147, 15);
            lblSolicitudesExpress.TabIndex = 4;
            lblSolicitudesExpress.Text = "Cuadre Solicitudes Express";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaptionText;
            panel1.Location = new Point(311, 205);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 1);
            panel1.TabIndex = 5;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(360, 209);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(32, 15);
            lblTotal.TabIndex = 6;
            lblTotal.Text = "Total";
            // 
            // frmReporte
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblTotal);
            Controls.Add(panel1);
            Controls.Add(lblSolicitudesExpress);
            Controls.Add(lblSolicitudNormal);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnGenerar);
            Controls.Add(dtpFecha);
            Name = "frmReporte";
            Text = "frmReporte";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dtpFecha;
        private Button btnGenerar;
        private Label label1;
        private Label label2;
        private Label lblSolicitudNormal;
        private Label lblSolicitudesExpress;
        private Panel panel1;
        private Label lblTotal;
    }
}