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

namespace Negocio1
{
    public partial class FVenta : Form
    {
        public FVenta()
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-US");
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void DTP1_ValueChanged(object sender, EventArgs e)
        {
            T1.Text = DTP1.Value.ToShortDateString();
            T2.Text = DTP1.Value.ToLongTimeString();
        }

        private void T2_TextChanged(object sender, EventArgs e)
        {

        }

        private void T1_TextChanged(object sender, EventArgs e)
        {

        }

        private void DGV1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void DGV1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 2 || e.ColumnIndex == 3 || e.ColumnIndex == 5) // Cantidad, Precio o % Descuento
            {
                CalcularFilaCompleta(e.RowIndex);
                CalcularTotalesGenerales();
            }
        }

        private void FVenta_Load(object sender, EventArgs e)
        {

        }

        private void CalcularFilaCompleta(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= DGV1.Rows.Count - 1) return;

            DataGridViewRow fila = DGV1.Rows[rowIndex];

            // Validar que tenga valores necesarios
            if (fila.Cells[2].Value == null || fila.Cells[3].Value == null)
                return;

            float can = Convert.ToSingle(fila.Cells[2].Value);
            float precio = Convert.ToSingle(fila.Cells[3].Value);
            float subtotal = can * precio;

            // Obtener descuento (si existe)
            float descuentoPorcentaje = 0;
            if (fila.Cells[5].Value != null && !string.IsNullOrEmpty(fila.Cells[5].Value.ToString()))
            {
                descuentoPorcentaje = Convert.ToSingle(fila.Cells[5].Value);
            }

            // Calcular montos
            float descuentoMonto = subtotal * (descuentoPorcentaje / 100);
            float subtotalConDescuento = subtotal - descuentoMonto;
            float iva = subtotalConDescuento * 0.15f; // IVA 15%
            float total = subtotalConDescuento + iva;

            // Asignar valores a las celdas
            fila.Cells[4].Value = subtotal; // Subtotal
            fila.Cells[6].Value = iva;      // IVA
            fila.Cells[7].Value = total;    // Total final
        }

        private void CalcularTotalesGenerales()
        {
            float totalSubtotal = 0;
            float totalDescuento = 0;
            float totalIVA = 0;
            float totalGeneral = 0;

            foreach (DataGridViewRow fila in DGV1.Rows)
            {
                if (!fila.IsNewRow)
                {
                    totalSubtotal += Convert.ToSingle(fila.Cells[4].Value ?? 0);

                    // Calcular descuento de esta fila
                    float subtotalFila = Convert.ToSingle(fila.Cells[4].Value ?? 0);
                    float descuentoPorcentaje = Convert.ToSingle(fila.Cells[5].Value ?? 0);
                    totalDescuento += subtotalFila * (descuentoPorcentaje / 100);

                    totalIVA += Convert.ToSingle(fila.Cells[6].Value ?? 0);
                    totalGeneral += Convert.ToSingle(fila.Cells[7].Value ?? 0);
                }
            }

            // Mostrar en labels (los crearemos en el siguiente paso)
            if (lblSubtotalTotal != null) lblSubtotalTotal.Text = totalSubtotal.ToString("C2");
            if (lblDescuentoTotal != null) lblDescuentoTotal.Text = totalDescuento.ToString("C2");
            if (lblIVATotal != null) lblIVATotal.Text = totalIVA.ToString("C2");
            if (lblTotalGeneral != null) lblTotalGeneral.Text = totalGeneral.ToString("C2");
        }

        private void lblSubtotalTotal_Click(object sender, EventArgs e)
        {

        }

    }
} 