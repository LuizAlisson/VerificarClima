using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VerificarClima
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnVerificar_Click(object sender, EventArgs e)
            
        {
            double temperatura;
            if (!Double.TryParse(txbTemperatura.Text, out temperatura))
            {
                MessageBox.Show("Digite uma temperatura válida!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }
            if (temperatura < 15)
            {
                pibClima.Image = Properties.Resources.Gelado;
            }
            else if (temperatura <= 30)
            {
                pibClima.Image = Properties.Resources.ClimaBom;
            }
            else if (temperatura > 30)
            {
                pibClima.Image = Properties.Resources.Hot;
            }
            lblData.Text = DateTime.Now.ToString();
        }
    }
}
