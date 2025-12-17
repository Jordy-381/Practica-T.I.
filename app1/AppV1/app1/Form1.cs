using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace app1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo("es-ES");
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("es-ES");
            InitializeComponent();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void gestionDeCostosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Negocio1.FCostos f1 = new Negocio1.FCostos();
            f1.MdiParent = this;
            f1.Show();
        }

        private void gestionDeProductosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Negocio1.FProductos f1 = new Negocio1.FProductos();
            f1.MdiParent = this;
            f1.Show();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void generarVentaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Negocio1.FVenta f1 = new Negocio1.FVenta();
            f1.MdiParent = this;
            f1.Show();
        }

        private void gestionarClientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Negocio1.FCliente f1 = new Negocio1.FCliente();
            f1.MdiParent = this;
            f1.Show();
        }
    }
}
