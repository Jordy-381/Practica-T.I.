using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Negocio1
{
    public partial class FCostos : Form
    {
        public FCostos()
        {
            InitializeComponent();
        }

        private void FCostos_Load(object sender, EventArgs e)
        {

        }

        private void BCalcular_Click(object sender, EventArgs e)
        {
            Calcular_Venta();
        }

        private void Calcular_Venta()
        {
            if (ch1.Checked)
            {
                T4.Text = ((float.Parse(T1.Text) * float.Parse(T2.Text) * float.Parse(T3.Text) / 100)).ToString();
                T5.Text = (float.Parse(T1.Text) * float.Parse(T2.Text) - float.Parse(T4.Text)).ToString();
            }
            else
            {
                T5.Text = (float.Parse(T1.Text) * float.Parse(T2.Text)).ToString();
            }
        }

        private void T4_TextChanged(object sender, EventArgs e)
        {

        }

        private void T3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
