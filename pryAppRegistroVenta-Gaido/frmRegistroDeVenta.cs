namespace pryAppRegistroVenta_Gaido
{
    public partial class frmRegistroDeVenta : Form
    {
        public frmRegistroDeVenta()
        {
            InitializeComponent();
        }
        DateTime vFecha = DateTime.Now;
        String vProducto = "";
        int vCantidad = 0;
        int vPrecioU = 0;
        private void App_Registro_De_Venta_De_Hardware_Load(object sender, EventArgs e)
        {

        }

        private void lstProducto_TextChanged(object sender, EventArgs e)
        {
            if (lstProducto.Text != "")
            {
                nudCantidad.Enabled = true;
            }
            else
            {
                nudCantidad.Enabled = false;
            }
        }

        private void nudCantidad_ValueChanged(object sender, EventArgs e)
        {
            if (nudCantidad.Value > 0)
            {
                mtbPrecioU.Enabled = true;
            }
            else
            {
                mtbPrecioU.Enabled = false;
            }
        }

        private void mtbPrecioU_TextChanged(object sender, EventArgs e)
        {
            if (mtbPrecioU.Text != "")
            {
                btnRegistrar.Enabled = true;
            }
            else
            {
                btnRegistrar.Enabled = false;
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            vFecha = dtpFecha.Value;
            vProducto = lstProducto.Text;
            vCantidad = Convert.ToInt32(nudCantidad.Value);
            vPrecioU = Convert.ToInt32(mtbPrecioU.Text);


            lblResultado.Text += vFecha + " " + vProducto + " " + vCantidad + +vPrecioU;

            LimpiarControles();

        }

        private void LimpiarControles()
        {
            dtpFecha.Value = DateTime.Now;
            lstProducto.SelectedIndex = -1;
            nudCantidad.Value = 0;
            mtbPrecioU.Text = "";
            lstProducto.Focus();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea salir del programa?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}

