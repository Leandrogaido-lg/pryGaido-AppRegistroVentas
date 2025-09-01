namespace pryAppRegistroVenta_Gaido
{
    partial class frmRegistroDeVenta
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
            dtpFecha = new DateTimePicker();
            lstCantidad = new ComboBox();
            txtProducto = new TextBox();
            txtPrecioUnitario = new TextBox();
            lblFecha = new Label();
            lblProducto = new Label();
            lblCantidad = new Label();
            lblPrecioUnitario = new Label();
            btnRegistrar = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(199, 53);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(216, 23);
            dtpFecha.TabIndex = 0;
            // 
            // lstCantidad
            // 
            lstCantidad.FormattingEnabled = true;
            lstCantidad.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7" });
            lstCantidad.Location = new Point(199, 127);
            lstCantidad.Name = "lstCantidad";
            lstCantidad.Size = new Size(216, 23);
            lstCantidad.TabIndex = 1;
            // 
            // txtProducto
            // 
            txtProducto.Location = new Point(199, 90);
            txtProducto.Name = "txtProducto";
            txtProducto.Size = new Size(216, 23);
            txtProducto.TabIndex = 2;
            // 
            // txtPrecioUnitario
            // 
            txtPrecioUnitario.Location = new Point(199, 160);
            txtPrecioUnitario.Name = "txtPrecioUnitario";
            txtPrecioUnitario.Size = new Size(216, 23);
            txtPrecioUnitario.TabIndex = 3;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Segoe UI", 12F);
            lblFecha.Location = new Point(83, 54);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(50, 21);
            lblFecha.TabIndex = 4;
            lblFecha.Text = "Fecha";
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Font = new Font("Segoe UI", 12F);
            lblProducto.Location = new Point(83, 88);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(73, 21);
            lblProducto.TabIndex = 5;
            lblProducto.Text = "Producto";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI", 12F);
            lblCantidad.Location = new Point(83, 125);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(72, 21);
            lblCantidad.TabIndex = 6;
            lblCantidad.Text = "Cantidad";
            // 
            // lblPrecioUnitario
            // 
            lblPrecioUnitario.AutoSize = true;
            lblPrecioUnitario.Font = new Font("Segoe UI", 12F);
            lblPrecioUnitario.Location = new Point(83, 160);
            lblPrecioUnitario.Name = "lblPrecioUnitario";
            lblPrecioUnitario.Size = new Size(113, 21);
            lblPrecioUnitario.TabIndex = 7;
            lblPrecioUnitario.Text = "Precio Unitario";
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = SystemColors.AppWorkspace;
            btnRegistrar.Location = new Point(363, 230);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(75, 23);
            btnRegistrar.TabIndex = 8;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = SystemColors.AppWorkspace;
            btnCancelar.Location = new Point(266, 230);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 8;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            // 
            // frmRegistroDeVenta
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(524, 303);
            Controls.Add(btnCancelar);
            Controls.Add(btnRegistrar);
            Controls.Add(lblPrecioUnitario);
            Controls.Add(lblCantidad);
            Controls.Add(lblProducto);
            Controls.Add(lblFecha);
            Controls.Add(txtPrecioUnitario);
            Controls.Add(txtProducto);
            Controls.Add(lstCantidad);
            Controls.Add(dtpFecha);
            Name = "frmRegistroDeVenta";
            Text = "App_Registro_Venta_De_Hardware";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dtpFecha;
        private ComboBox lstCantidad;
        private TextBox txtProducto;
        private TextBox txtPrecioUnitario;
        private Label lblFecha;
        private Label lblProducto;
        private Label lblCantidad;
        private Label lblPrecioUnitario;
        private Button btnRegistrar;
        private Button btnCancelar;
    }
}
