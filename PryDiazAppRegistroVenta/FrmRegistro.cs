using System.Diagnostics.Eventing.Reader;

namespace PryDiazAppRegistroVenta
{
    public partial class FrmRegistro : Form
    {
        public FrmRegistro()
        {
            InitializeComponent();
        }
        DateTime vFecha = DateTime.Now;
        string vProducto = "";
        int vCantidad = 0;
        int vPrecio;

        private void CmbProducto_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void CmbProducto_TextChanged(object sender, EventArgs e)
        {
            if (CmbProducto.Text != "")
            {
                CmbProducto.Enabled = true;
            }
            else
            {
                CmbProducto.Enabled = false;
            }

        }

        private void NudCantidad_ValueChanged(object sender, EventArgs e)
        {
            if (NudCantidad.Value > 0)
            {
                MtbPrecioUnitario.Enabled = true;
            }
            else
            {
                MtbPrecioUnitario.Enabled = false;
            }
        }

        private void MtbPrecioUnitario_TextChanged(object sender, EventArgs e)
        {
            if (MtbPrecioUnitario.Text != "")
            {
                BtnRegistrar.Enabled = true;
            }
        }

        private void FrmRegistro_Load(object sender, EventArgs e)
        {
            vFecha = DateTime.Now;
            vProducto = "";
            vCantidad = 0;
            vPrecio = 0;

            // messageBox.Show("APAREZCO")
            // CARGAR DCOMBO PRODUCTO

            CmbProducto.Items.Add("gabinete");
            CmbProducto.Items.Add("CPU");
            CmbProducto.Items.Add("RAM");

        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            vFecha = DtpFecha.Value;
            vProducto = CmbProducto.Text;
            //cmbProducto.SelectedItem
            vCantidad = Convert.ToInt32(NudCantidad.Value);
            //Otra manera es vCantidad = intParce(NudCantidad.Value.Tostring);
            vPrecio = Convert.ToInt32(MtbPrecioUnitario.Text);

            //Mostrar los resultados
            // +/n salto de linea 
            LblResultado.Text
        }

        private void MtbPrecioUnitario_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }
    }
}
