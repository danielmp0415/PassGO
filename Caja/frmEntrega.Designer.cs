namespace Caja
{
    partial class frmEntrega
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
            txtPasaporte = new TextBox();
            btnCancelar = new Button();
            btnEntregar = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // txtPasaporte
            // 
            txtPasaporte.Location = new Point(155, 123);
            txtPasaporte.Name = "txtPasaporte";
            txtPasaporte.Size = new Size(209, 23);
            txtPasaporte.TabIndex = 1;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(260, 177);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(78, 23);
            btnCancelar.TabIndex = 3;
            btnCancelar.Text = "&Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnEntregar
            // 
            btnEntregar.Location = new Point(176, 177);
            btnEntregar.Name = "btnEntregar";
            btnEntregar.Size = new Size(78, 23);
            btnEntregar.TabIndex = 2;
            btnEntregar.Text = "&Entregar";
            btnEntregar.UseVisualStyleBackColor = true;
            btnEntregar.Click += btnEntregar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(155, 83);
            label1.Name = "label1";
            label1.Size = new Size(217, 21);
            label1.TabIndex = 8;
            label1.Text = "Digite el Pasaporte a Entregar:";
            // 
            // frmEntrega
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(590, 327);
            Controls.Add(label1);
            Controls.Add(btnCancelar);
            Controls.Add(btnEntregar);
            Controls.Add(txtPasaporte);
            Name = "frmEntrega";
            Text = "frmEntrega";
            Load += frmEntrega_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPasaporte;
        private Button btnCancelar;
        private Button btnEntregar;
        private Label label1;
    }
}