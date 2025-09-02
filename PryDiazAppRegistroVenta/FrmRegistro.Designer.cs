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
            DtpFecha = new DateTimePicker();
            CmbProducto = new ComboBox();
            BtnRegistrar = new Button();
            BtnCancelar = new Button();
            MtbPrecioUnitario = new MaskedTextBox();
            NudCantidad = new NumericUpDown();
            LblResultado = new Label();
            ((System.ComponentModel.ISupportInitialize)NudCantidad).BeginInit();
            SuspendLayout();
            // 
            // LblFecha
            // 
            LblFecha.AutoSize = true;
            LblFecha.Location = new Point(77, 60);
            LblFecha.Name = "LblFecha";
            LblFecha.Size = new Size(38, 15);
            LblFecha.TabIndex = 0;
            LblFecha.Text = "Fecha";
            // 
            // LblProducto
            // 
            LblProducto.AutoSize = true;
            LblProducto.Location = new Point(77, 124);
            LblProducto.Name = "LblProducto";
            LblProducto.Size = new Size(56, 15);
            LblProducto.TabIndex = 1;
            LblProducto.Text = "Producto";
            // 
            // LblCantidad
            // 
            LblCantidad.AutoSize = true;
            LblCantidad.Location = new Point(77, 184);
            LblCantidad.Name = "LblCantidad";
            LblCantidad.Size = new Size(55, 15);
            LblCantidad.TabIndex = 2;
            LblCantidad.Text = "Cantidad";
            // 
            // LblPrecioUnidad
            // 
            LblPrecioUnidad.AutoSize = true;
            LblPrecioUnidad.Location = new Point(77, 252);
            LblPrecioUnidad.Name = "LblPrecioUnidad";
            LblPrecioUnidad.Size = new Size(85, 15);
            LblPrecioUnidad.TabIndex = 3;
            LblPrecioUnidad.Text = "Precio Unitario";
            // 
            // DtpFecha
            // 
            DtpFecha.Format = DateTimePickerFormat.Short;
            DtpFecha.Location = new Point(237, 60);
            DtpFecha.Name = "DtpFecha";
            DtpFecha.Size = new Size(120, 23);
            DtpFecha.TabIndex = 7;
            // 
            // CmbProducto
            // 
            CmbProducto.FormattingEnabled = true;
            CmbProducto.Location = new Point(237, 121);
            CmbProducto.Name = "CmbProducto";
            CmbProducto.Size = new Size(160, 23);
            CmbProducto.TabIndex = 8;
            CmbProducto.SelectedIndexChanged += CmbProducto_SelectedIndexChanged;
            CmbProducto.TextChanged += CmbProducto_TextChanged;
            // 
            // BtnRegistrar
            // 
            BtnRegistrar.Enabled = false;
            BtnRegistrar.Location = new Point(405, 293);
            BtnRegistrar.Name = "BtnRegistrar";
            BtnRegistrar.Size = new Size(129, 24);
            BtnRegistrar.TabIndex = 10;
            BtnRegistrar.Text = "Registrar";
            BtnRegistrar.UseVisualStyleBackColor = true;
            BtnRegistrar.Click += BtnRegistrar_Click;
            // 
            // BtnCancelar
            // 
            BtnCancelar.Location = new Point(258, 293);
            BtnCancelar.Name = "BtnCancelar";
            BtnCancelar.Size = new Size(129, 24);
            BtnCancelar.TabIndex = 11;
            BtnCancelar.Text = "Cancelar";
            BtnCancelar.UseVisualStyleBackColor = true;
            // 
            // MtbPrecioUnitario
            // 
            MtbPrecioUnitario.Location = new Point(237, 244);
            MtbPrecioUnitario.Mask = "00000000";
            MtbPrecioUnitario.Name = "MtbPrecioUnitario";
            MtbPrecioUnitario.Size = new Size(100, 23);
            MtbPrecioUnitario.TabIndex = 12;
            MtbPrecioUnitario.ValidatingType = typeof(int);
            MtbPrecioUnitario.MaskInputRejected += MtbPrecioUnitario_MaskInputRejected;
            MtbPrecioUnitario.TextChanged += MtbPrecioUnitario_TextChanged;
            // 
            // NudCantidad
            // 
            NudCantidad.Location = new Point(237, 184);
            NudCantidad.Name = "NudCantidad";
            NudCantidad.Size = new Size(120, 23);
            NudCantidad.TabIndex = 13;
            NudCantidad.ValueChanged += NudCantidad_ValueChanged;
            // 
            // LblResultado
            // 
            LblResultado.BorderStyle = BorderStyle.Fixed3D;
            LblResultado.Location = new Point(118, 345);
            LblResultado.Name = "LblResultado";
            LblResultado.Size = new Size(433, 84);
            LblResultado.TabIndex = 14;
            LblResultado.Text = "______";
            // 
            // FrmRegistro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(LblResultado);
            Controls.Add(NudCantidad);
            Controls.Add(MtbPrecioUnitario);
            Controls.Add(BtnCancelar);
            Controls.Add(BtnRegistrar);
            Controls.Add(CmbProducto);
            Controls.Add(DtpFecha);
            Controls.Add(LblPrecioUnidad);
            Controls.Add(LblCantidad);
            Controls.Add(LblProducto);
            Controls.Add(LblFecha);
            Name = "FrmRegistro";
            Text = "Registro";
            Load += FrmRegistro_Load;
            ((System.ComponentModel.ISupportInitialize)NudCantidad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LblFecha;
        private Label LblProducto;
        private Label LblCantidad;
        private Label LblPrecioUnidad;
        private DateTimePicker DtpFecha;
        private ComboBox CmbProducto;
        private Button BtnRegistrar;
        private Button BtnCancelar;
        private MaskedTextBox MtbPrecioUnitario;
        private NumericUpDown NudCantidad;
        private Label LblResultado;
    }
}
