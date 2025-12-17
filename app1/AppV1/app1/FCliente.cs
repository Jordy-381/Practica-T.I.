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
    public partial class FCliente : Form
    {
        public FCliente()
        {
            InitializeComponent();
        }

        private void T1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8)
            {
                e.Handled = true;
            }
            // valida tecla ENTER
            if (e.KeyChar == (char)13)
            {
                T2.Focus();
            }
        }

        private void T2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8)
            {
                e.Handled = true;
            }
            // valida tecla ENTER 
            if (e.KeyChar == (char)13)
            {
                T2.Focus();
            }
        }

        private void T2_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8)
            {
                e.Handled = true;
            }
            // valida tecla ENTER
            if (e.KeyChar == (char)13)
            {
                T3.Focus();
            }
        }

        private void T3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8)
            {
                e.Handled = true;
            }
            // valida tecla ENTER
            if (e.KeyChar == (char)13)
            {
                T4.Focus();
            }
        }

        private void T4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8)
            {
                e.Handled = true;
            }
            // valida tecla ENTER
            if (e.KeyChar == (char)13)
            {
                T1.Focus();
            }
        }

        private void FCliente_Load(object sender, EventArgs e)
        {

        }
    }
}
