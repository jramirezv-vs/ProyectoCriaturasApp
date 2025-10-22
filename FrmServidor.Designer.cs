namespace ProyectoCriaturasApp
{
    partial class FrmServidor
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
            btnConectar = new Button();
            btnDesconectar = new Button();
            txtBitacora = new TextBox();
            label1 = new Label();
            label2 = new Label();
            frmCriaturas = new Button();
            lstUsuarios = new ListBox();
            SuspendLayout();
            // 
            // btnConectar
            // 
            btnConectar.Location = new Point(515, 55);
            btnConectar.Name = "btnConectar";
            btnConectar.Size = new Size(94, 29);
            btnConectar.TabIndex = 0;
            btnConectar.Text = "Conectar";
            btnConectar.UseVisualStyleBackColor = true;
            btnConectar.Click += button1_Click;
            // 
            // btnDesconectar
            // 
            btnDesconectar.Location = new Point(515, 104);
            btnDesconectar.Name = "btnDesconectar";
            btnDesconectar.Size = new Size(94, 29);
            btnDesconectar.TabIndex = 1;
            btnDesconectar.Text = "Desconectar";
            btnDesconectar.UseVisualStyleBackColor = true;
            btnDesconectar.Click += btnDesconectar_Click;
            // 
            // txtBitacora
            // 
            txtBitacora.Location = new Point(227, 52);
            txtBitacora.Multiline = true;
            txtBitacora.Name = "txtBitacora";
            txtBitacora.Size = new Size(262, 267);
            txtBitacora.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 20);
            label1.Name = "label1";
            label1.Size = new Size(145, 20);
            label1.TabIndex = 4;
            label1.Text = "Usuarios conectados";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(227, 20);
            label2.Name = "label2";
            label2.Size = new Size(64, 20);
            label2.TabIndex = 5;
            label2.Text = "Bitácora";
            // 
            // frmCriaturas
            // 
            frmCriaturas.Location = new Point(515, 153);
            frmCriaturas.Name = "frmCriaturas";
            frmCriaturas.Size = new Size(94, 29);
            frmCriaturas.TabIndex = 6;
            frmCriaturas.Text = "Mantenimiento";
            frmCriaturas.UseVisualStyleBackColor = true;
            frmCriaturas.Click += frmCriaturas_Click;
            // 
            // lstUsuarios
            // 
            lstUsuarios.FormattingEnabled = true;
            lstUsuarios.Location = new Point(25, 55);
            lstUsuarios.Name = "lstUsuarios";
            lstUsuarios.Size = new Size(176, 264);
            lstUsuarios.TabIndex = 7;
            // 
            // FrmServidor
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(638, 336);
            Controls.Add(lstUsuarios);
            Controls.Add(frmCriaturas);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtBitacora);
            Controls.Add(btnDesconectar);
            Controls.Add(btnConectar);
            Name = "FrmServidor";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnConectar;
        private Button btnDesconectar;
        private TextBox txtBitacora;
        private Label label1;
        private Label label2;
        private Button frmCriaturas;
        private ListBox lstUsuarios;
    }
}
