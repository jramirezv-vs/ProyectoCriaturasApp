namespace ProyectoCriaturasApp
{
    partial class FrmCriaturas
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
            btnCrearCriaturas = new Button();
            grdCriaturas = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)grdCriaturas).BeginInit();
            SuspendLayout();
            // 
            // btnCrearCriaturas
            // 
            btnCrearCriaturas.Location = new Point(674, 35);
            btnCrearCriaturas.Name = "btnCrearCriaturas";
            btnCrearCriaturas.Size = new Size(94, 29);
            btnCrearCriaturas.TabIndex = 0;
            btnCrearCriaturas.Text = "Crear";
            btnCrearCriaturas.UseVisualStyleBackColor = true;
            btnCrearCriaturas.Click += btnCrearCriaturas_Click;
            // 
            // grdCriaturas
            // 
            grdCriaturas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grdCriaturas.Location = new Point(24, 181);
            grdCriaturas.Name = "grdCriaturas";
            grdCriaturas.RowHeadersWidth = 51;
            grdCriaturas.Size = new Size(752, 257);
            grdCriaturas.TabIndex = 1;
            // 
            // FrmCriaturas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(grdCriaturas);
            Controls.Add(btnCrearCriaturas);
            Name = "FrmCriaturas";
            Text = "FrmCriaturas";
            Load += FrmCriaturas_Load;
            ((System.ComponentModel.ISupportInitialize)grdCriaturas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnCrearCriaturas;
        private DataGridView grdCriaturas;
    }
}