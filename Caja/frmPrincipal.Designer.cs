namespace Caja
{
    partial class frmPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            crearSolicitudToolStripMenuItem = new ToolStripMenuItem();
            adultoToolStripMenuItem = new ToolStripMenuItem();
            menorToolStripMenuItem = new ToolStripMenuItem();
            revisarSolicitudToolStripMenuItem = new ToolStripMenuItem();
            adultoToolStripMenuItem1 = new ToolStripMenuItem();
            menorToolStripMenuItem1 = new ToolStripMenuItem();
            imprimirPasaporteToolStripMenuItem = new ToolStripMenuItem();
            entregarPasaporteToolStripMenuItem = new ToolStripMenuItem();
            crearPasaporteToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { crearSolicitudToolStripMenuItem, revisarSolicitudToolStripMenuItem, imprimirPasaporteToolStripMenuItem, entregarPasaporteToolStripMenuItem, crearPasaporteToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // crearSolicitudToolStripMenuItem
            // 
            crearSolicitudToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { adultoToolStripMenuItem, menorToolStripMenuItem });
            crearSolicitudToolStripMenuItem.Name = "crearSolicitudToolStripMenuItem";
            crearSolicitudToolStripMenuItem.Size = new Size(96, 20);
            crearSolicitudToolStripMenuItem.Text = "Crear Solicitud";
            // 
            // adultoToolStripMenuItem
            // 
            adultoToolStripMenuItem.Name = "adultoToolStripMenuItem";
            adultoToolStripMenuItem.Size = new Size(110, 22);
            adultoToolStripMenuItem.Text = "Adulto";
            adultoToolStripMenuItem.Click += adultoToolStripMenuItem_Click;
            // 
            // menorToolStripMenuItem
            // 
            menorToolStripMenuItem.Name = "menorToolStripMenuItem";
            menorToolStripMenuItem.Size = new Size(110, 22);
            menorToolStripMenuItem.Text = "Menor";
            menorToolStripMenuItem.Click += menorToolStripMenuItem_Click;
            // 
            // revisarSolicitudToolStripMenuItem
            // 
            revisarSolicitudToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { adultoToolStripMenuItem1, menorToolStripMenuItem1 });
            revisarSolicitudToolStripMenuItem.Name = "revisarSolicitudToolStripMenuItem";
            revisarSolicitudToolStripMenuItem.Size = new Size(105, 20);
            revisarSolicitudToolStripMenuItem.Text = "Revisar Solicitud";
            // 
            // adultoToolStripMenuItem1
            // 
            adultoToolStripMenuItem1.Name = "adultoToolStripMenuItem1";
            adultoToolStripMenuItem1.Size = new Size(113, 22);
            adultoToolStripMenuItem1.Text = "Adulto ";
            adultoToolStripMenuItem1.Click += adultoToolStripMenuItem1_Click;
            // 
            // menorToolStripMenuItem1
            // 
            menorToolStripMenuItem1.Name = "menorToolStripMenuItem1";
            menorToolStripMenuItem1.Size = new Size(113, 22);
            menorToolStripMenuItem1.Text = "Menor";
            menorToolStripMenuItem1.Click += menorToolStripMenuItem1_Click;
            // 
            // imprimirPasaporteToolStripMenuItem
            // 
            imprimirPasaporteToolStripMenuItem.Name = "imprimirPasaporteToolStripMenuItem";
            imprimirPasaporteToolStripMenuItem.Size = new Size(59, 20);
            imprimirPasaporteToolStripMenuItem.Text = "Usuario";
            imprimirPasaporteToolStripMenuItem.Click += imprimirPasaporteToolStripMenuItem_Click;
            // 
            // entregarPasaporteToolStripMenuItem
            // 
            entregarPasaporteToolStripMenuItem.Name = "entregarPasaporteToolStripMenuItem";
            entregarPasaporteToolStripMenuItem.Size = new Size(118, 20);
            entregarPasaporteToolStripMenuItem.Text = "Entregar Pasaporte";
            entregarPasaporteToolStripMenuItem.Click += entregarPasaporteToolStripMenuItem_Click;
            // 
            // crearPasaporteToolStripMenuItem
            // 
            crearPasaporteToolStripMenuItem.Name = "crearPasaporteToolStripMenuItem";
            crearPasaporteToolStripMenuItem.Size = new Size(60, 20);
            crearPasaporteToolStripMenuItem.Text = "Reporte";
            crearPasaporteToolStripMenuItem.Click += crearPasaporteToolStripMenuItem_Click;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "frmPrincipal";
            Text = "Frm Principal";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem crearSolicitudToolStripMenuItem;
        private ToolStripMenuItem adultoToolStripMenuItem;
        private ToolStripMenuItem menorToolStripMenuItem;
        private ToolStripMenuItem revisarSolicitudToolStripMenuItem;
        private ToolStripMenuItem adultoToolStripMenuItem1;
        private ToolStripMenuItem menorToolStripMenuItem1;
        private ToolStripMenuItem imprimirPasaporteToolStripMenuItem;
        private ToolStripMenuItem entregarPasaporteToolStripMenuItem;
        private ToolStripMenuItem crearPasaporteToolStripMenuItem;
    }
}
