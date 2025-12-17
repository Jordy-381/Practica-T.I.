using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Capa_Negocio;

namespace Negocio1
{
    public partial class FProductos : Form
    {
        Capa_Negocio.C_Producto neg = new C_Producto();
        public FProductos()
        {
            InitializeComponent();
        }

        private void FProductos_Load(object sender, EventArgs e)
        {
            try
            {
                neg.Buscar(0);

                llenar();
            }
            catch { }
            {

            }
        }

        private void llenar()
        {
            T1.Text = neg.dt.Rows[0].ItemArray[0].ToString();
            T2.Text = neg.dt.Rows[0].ItemArray[1].ToString();
            T3.Text = neg.dt.Rows[0].ItemArray[2].ToString();
            T4.Text = neg.dt.Rows[0].ItemArray[3].ToString();
        }

        private void T1_TextChanged(object sender, EventArgs e)
        {

        }

        private void T2_TextChanged(object sender, EventArgs e)
        {

        }

        private void T3_TextChanged(object sender, EventArgs e)
        {

        }

        private void T4_TextChanged(object sender, EventArgs e)
        {

        }

        private void b_guardar_Click(object sender, EventArgs e)
        {
            try
            {
                neg.codigo = T1.Text;
                neg.nombre = T2.Text;
                neg.cantidad = float.Parse(T3.Text);
                neg.precioc = float.Parse(T4.Text);
                //llamar proceso para crear el sql en la Capa_NegocioI.C_Producto
                neg.Insertar();
                MessageBox.Show("Artículo guardado con éxito");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar, ingrese los datos correctos \n" + ex.Message);
            }
        }

        private void b_nuevo_Click(object sender, EventArgs e)
        {
            T1.Clear();
            T2.Clear();
            T3.Clear();
            T4.Clear();
        }

        private void b_derecha_Click(object sender, EventArgs e)
        {try
            {
                neg.codigo = T1.Text;
                neg.Buscar(2);
                llenar();
            }
            catch(Exception ex)
            {

            }
        }

        private void b_izquierda_Click(object sender, EventArgs e)
        {try
            {
                neg.codigo = T1.Text;
                neg.Buscar(1);
                llenar();
            }
            catch (Exception ex)
            {

            }

        }

        private void llenar2()
        {
            foreach (DataRow fila in neg.dt.Rows)
            {

                DGV1.Rows.Add(fila.ItemArray);
            }
        }

        private void DGV1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            neg.codigo = DGV1.CurrentRow.Cells[0].Value.ToString();
            neg.Buscar(4);
            llenar();

        }

        private void T5_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                neg.nombre = T5.Text;
                neg.Buscar(3);
                DGV1.Rows.Clear();

                llenar2();
            }
        }

        private void b_actualizar_Click(object sender, EventArgs e)
        {
            try
            {
                neg.codigo = T1.Text;
                neg.nombre = T2.Text;
                neg.cantidad = float.Parse(T3.Text.Trim());
                neg.precioc = float.Parse(T4.Text.Trim());
                neg.actualizar();
                MessageBox.Show("Artículo actualizado con éxito");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar " + ex.Message);
            }
        }

        private void b_eliminar_Click(object sender, EventArgs e)
        {
            {
                //int k;
                //MessageBox.Show("Estas seguro de eliminar este registro?",k);
                DialogResult k = MessageBox.Show(
                    "¿Desea Eliminar este registro?",
                    "Confirmación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                    );

                if (k == DialogResult.Yes)
                {

                    neg.codigo = T1.Text;
                    neg.Eliminar();
                    MessageBox.Show("Registro eliminado con exito");
                }
            }

        }
    }
}
