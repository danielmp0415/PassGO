namespace Caja
{
    partial class frmUsuario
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
            txtNombre = new TextBox();
            textBox1 = new TextBox();
            txtApellido = new Label();
            txtCedula = new TextBox();
            label2 = new Label();
            txtClave = new TextBox();
            label3 = new Label();
            label4 = new Label();
            cbSexo = new ComboBox();
            btnAceptar = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(164, 88);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 2;
            label1.Text = "Nombre";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(252, 80);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(209, 23);
            txtNombre.TabIndex = 3;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(252, 109);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(209, 23);
            textBox1.TabIndex = 3;
            // 
            // txtApellido
            // 
            txtApellido.AutoSize = true;
            txtApellido.Location = new Point(164, 117);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(51, 15);
            txtApellido.TabIndex = 2;
            txtApellido.Text = "Apellido";
            // 
            // txtCedula
            // 
            txtCedula.Location = new Point(252, 138);
            txtCedula.Name = "txtCedula";
            txtCedula.Size = new Size(209, 23);
            txtCedula.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(164, 146);
            label2.Name = "label2";
            label2.Size = new Size(44, 15);
            label2.TabIndex = 2;
            label2.Text = "Cedula";
            // 
            // txtClave
            // 
            txtClave.Location = new Point(252, 167);
            txtClave.Name = "txtClave";
            txtClave.Size = new Size(209, 23);
            txtClave.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(164, 175);
            label3.Name = "label3";
            label3.Size = new Size(36, 15);
            label3.TabIndex = 2;
            label3.Text = "Clave";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(164, 204);
            label4.Name = "label4";
            label4.Size = new Size(32, 15);
            label4.TabIndex = 2;
            label4.Text = "Sexo";
            // 
            // cbSexo
            // 
            cbSexo.FormattingEnabled = true;
            cbSexo.Items.AddRange(new object[] { "M", "F" });
            cbSexo.Location = new Point(252, 196);
            cbSexo.Name = "cbSexo";
            cbSexo.Size = new Size(209, 23);
            cbSexo.TabIndex = 4;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(252, 236);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(97, 23);
            btnAceptar.TabIndex = 5;
            btnAceptar.Text = "&Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnEnviar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(364, 236);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(97, 23);
            btnCancelar.TabIndex = 6;
            btnCancelar.Text = "&Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // frmUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(675, 343);
            Controls.Add(btnCancelar);
            Controls.Add(btnAceptar);
            Controls.Add(cbSexo);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtApellido);
            Controls.Add(label1);
            Controls.Add(txtClave);
            Controls.Add(txtCedula);
            Controls.Add(textBox1);
            Controls.Add(txtNombre);
            Name = "frmUsuario";
            Text = "frmUsuario";
            Load += frmUsuario_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNombre;
        private TextBox textBox1;
        private Label txtApellido;
        private TextBox txtCedula;
        private Label label2;
        private TextBox txtClave;
        private Label label3;
        private Label label4;
        private ComboBox cbSexo;
        private Button btnAceptar;
        private Button btnCancelar;
    }
}