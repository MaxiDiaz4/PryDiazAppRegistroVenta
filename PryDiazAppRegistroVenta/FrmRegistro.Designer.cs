namespace PryDiazAppRegistroVenta
{
    partial class FrmRegistro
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
            LblFecha = new Label();
            LblProducto = new Label();
            LblCantidad = new Label();
            LblPrecioUnidad = new Label();
            TxtPrecioUnitario = new TextBox();
            DtpFecha = new DateTimePicker();
            CmbProducto = new ComboBox();
            CmbCantidad = new ComboBox();
            BtnRegistrar = new Button();
            BtnCancelar = new Button();
            SuspendLayout();
            // 
            // LblFecha
            // 
            LblFecha.AutoSize = true;
            LblFecha.Location = new Point(77, 88);
            LblFecha.Name = "LblFecha";
            LblFecha.Size = new Size(38, 15);
            LblFecha.TabIndex = 0;
            LblFecha.Text = "Fecha";
            // 
            // LblProducto
            // 
            LblProducto.AutoSize = true;
            LblProducto.Location = new Point(77, 152);
            LblProducto.Name = "LblProducto";
            LblProducto.Size = new Size(56, 15);
            LblProducto.TabIndex = 1;
            LblProducto.Text = "Producto";
            // 
            // LblCantidad
            // 
            LblCantidad.AutoSize = true;
            LblCantidad.Location = new Point(77, 212);
            LblCantidad.Name = "LblCantidad";
            LblCantidad.Size = new Size(55, 15);
            LblCantidad.TabIndex = 2;
            LblCantidad.Text = "Cantidad";
            // 
            // LblPrecioUnidad
            // 
            LblPrecioUnidad.AutoSize = true;
            LblPrecioUnidad.Location = new Point(77, 280);
            LblPrecioUnidad.Name = "LblPrecioUnidad";
            LblPrecioUnidad.Size = new Size(85, 15);
            LblPrecioUnidad.TabIndex = 3;
            LblPrecioUnidad.Text = "Precio Unitario";
            // 
            // TxtPrecioUnitario
            // 
            TxtPrecioUnitario.Location = new Point(237, 277);
            TxtPrecioUnitario.Name = "TxtPrecioUnitario";
            TxtPrecioUnitario.Size = new Size(100, 23);
            TxtPrecioUnitario.TabIndex = 6;
            // 
            // DtpFecha
            // 
            DtpFecha.Format = DateTimePickerFormat.Short;
            DtpFecha.Location = new Point(237, 88);
            DtpFecha.Name = "DtpFecha";
            DtpFecha.Size = new Size(100, 23);
            DtpFecha.TabIndex = 7;
            // 
            // CmbProducto
            // 
            CmbProducto.FormattingEnabled = true;
            CmbProducto.Location = new Point(237, 149);
            CmbProducto.Name = "CmbProducto";
            CmbProducto.Size = new Size(200, 23);
            CmbProducto.TabIndex = 8;
            // 
            // CmbCantidad
            // 
            CmbCantidad.FormattingEnabled = true;
            CmbCantidad.Location = new Point(237, 209);
            CmbCantidad.Name = "CmbCantidad";
            CmbCantidad.Size = new Size(100, 23);
            CmbCantidad.TabIndex = 9;
            // 
            // BtnRegistrar
            // 
            BtnRegistrar.Location = new Point(445, 336);
            BtnRegistrar.Name = "BtnRegistrar";
            BtnRegistrar.Size = new Size(134, 51);
            BtnRegistrar.TabIndex = 10;
            BtnRegistrar.Text = "Registrar";
            BtnRegistrar.UseVisualStyleBackColor = true;
            // 
            // BtnCancelar
            // 
            BtnCancelar.Location = new Point(270, 336);
            BtnCancelar.Name = "BtnCancelar";
            BtnCancelar.Size = new Size(130, 51);
            BtnCancelar.TabIndex = 11;
            BtnCancelar.Text = "Cancelar";
            BtnCancelar.UseVisualStyleBackColor = true;
            // 
            // FrmRegistro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(BtnCancelar);
            Controls.Add(BtnRegistrar);
            Controls.Add(CmbCantidad);
            Controls.Add(CmbProducto);
            Controls.Add(DtpFecha);
            Controls.Add(TxtPrecioUnitario);
            Controls.Add(LblPrecioUnidad);
            Controls.Add(LblCantidad);
            Controls.Add(LblProducto);
            Controls.Add(LblFecha);
            Name = "FrmRegistro";
            Text = "Registro";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LblFecha;
        private Label LblProducto;
        private Label LblCantidad;
        private Label LblPrecioUnidad;
        private TextBox TxtPrecioUnitario;
        private DateTimePicker DtpFecha;
        private ComboBox CmbProducto;
        private ComboBox CmbCantidad;
        private Button BtnRegistrar;
        private Button BtnCancelar;
    }
}
