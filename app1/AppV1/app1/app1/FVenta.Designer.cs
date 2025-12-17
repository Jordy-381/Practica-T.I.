
namespace Negocio1
{
    partial class FVenta
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.DTP1 = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.T1 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.T2 = new System.Windows.Forms.TextBox();
            this.DGV1 = new System.Windows.Forms.DataGridView();
            this.lblSubtotalText = new System.Windows.Forms.Label();
            this.lblDescText = new System.Windows.Forms.Label();
            this.lblIVAText = new System.Windows.Forms.Label();
            this.lblSubtotalTotal = new System.Windows.Forms.Label();
            this.lblTotalGenText = new System.Windows.Forms.Label();
            this.lblDescuentoTotal = new System.Windows.Forms.Label();
            this.lblTotalGeneral = new System.Windows.Forms.Label();
            this.lblIVATotal = new System.Windows.Forms.Label();
            this.Codigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Producto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Precio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Subtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Descuento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IVA = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Total = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.DGV1)).BeginInit();
            this.SuspendLayout();
            // 
            // DTP1
            // 
            this.DTP1.Location = new System.Drawing.Point(32, 66);
            this.DTP1.Name = "DTP1";
            this.DTP1.Size = new System.Drawing.Size(206, 20);
            this.DTP1.TabIndex = 0;
            this.DTP1.ValueChanged += new System.EventHandler(this.DTP1_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(32, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(158, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Fecha de Facturacion";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // T1
            // 
            this.T1.Location = new System.Drawing.Point(369, 29);
            this.T1.Name = "T1";
            this.T1.Size = new System.Drawing.Size(260, 20);
            this.T1.TabIndex = 2;
            this.T1.TextChanged += new System.EventHandler(this.T1_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(284, 31);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Fecha Corta";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(284, 71);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(84, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "Fecha Larga";
            // 
            // T2
            // 
            this.T2.Location = new System.Drawing.Point(369, 69);
            this.T2.Name = "T2";
            this.T2.Size = new System.Drawing.Size(260, 20);
            this.T2.TabIndex = 4;
            this.T2.TextChanged += new System.EventHandler(this.T2_TextChanged);
            // 
            // DGV1
            // 
            this.DGV1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Codigo,
            this.Producto,
            this.Cantidad,
            this.Precio,
            this.Subtotal,
            this.Descuento,
            this.IVA,
            this.Total});
            this.DGV1.Location = new System.Drawing.Point(32, 164);
            this.DGV1.Name = "DGV1";
            this.DGV1.Size = new System.Drawing.Size(1021, 225);
            this.DGV1.TabIndex = 6;
            this.DGV1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGV1_CellContentClick);
            this.DGV1.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGV1_CellEndEdit);
            // 
            // lblSubtotalText
            // 
            this.lblSubtotalText.AutoSize = true;
            this.lblSubtotalText.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtotalText.Location = new System.Drawing.Point(818, 409);
            this.lblSubtotalText.Name = "lblSubtotalText";
            this.lblSubtotalText.Size = new System.Drawing.Size(70, 18);
            this.lblSubtotalText.TabIndex = 8;
            this.lblSubtotalText.Text = "Subtotal";
            // 
            // lblDescText
            // 
            this.lblDescText.AutoSize = true;
            this.lblDescText.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescText.Location = new System.Drawing.Point(818, 444);
            this.lblDescText.Name = "lblDescText";
            this.lblDescText.Size = new System.Drawing.Size(89, 18);
            this.lblDescText.TabIndex = 9;
            this.lblDescText.Text = "Descuento";
            // 
            // lblIVAText
            // 
            this.lblIVAText.AutoSize = true;
            this.lblIVAText.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIVAText.Location = new System.Drawing.Point(818, 479);
            this.lblIVAText.Name = "lblIVAText";
            this.lblIVAText.Size = new System.Drawing.Size(32, 18);
            this.lblIVAText.TabIndex = 10;
            this.lblIVAText.Text = "IVA";
            // 
            // lblSubtotalTotal
            // 
            this.lblSubtotalTotal.AutoSize = true;
            this.lblSubtotalTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSubtotalTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtotalTotal.Location = new System.Drawing.Point(959, 409);
            this.lblSubtotalTotal.Name = "lblSubtotalTotal";
            this.lblSubtotalTotal.Size = new System.Drawing.Size(41, 18);
            this.lblSubtotalTotal.TabIndex = 12;
            this.lblSubtotalTotal.Text = "$0.00";
            // 
            // lblTotalGenText
            // 
            this.lblTotalGenText.AutoSize = true;
            this.lblTotalGenText.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalGenText.Location = new System.Drawing.Point(818, 514);
            this.lblTotalGenText.Name = "lblTotalGenText";
            this.lblTotalGenText.Size = new System.Drawing.Size(110, 18);
            this.lblTotalGenText.TabIndex = 11;
            this.lblTotalGenText.Text = "Total General";
            // 
            // lblDescuentoTotal
            // 
            this.lblDescuentoTotal.AutoSize = true;
            this.lblDescuentoTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDescuentoTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescuentoTotal.Location = new System.Drawing.Point(959, 444);
            this.lblDescuentoTotal.Name = "lblDescuentoTotal";
            this.lblDescuentoTotal.Size = new System.Drawing.Size(41, 18);
            this.lblDescuentoTotal.TabIndex = 13;
            this.lblDescuentoTotal.Text = "$0.00";
            // 
            // lblTotalGeneral
            // 
            this.lblTotalGeneral.AutoSize = true;
            this.lblTotalGeneral.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotalGeneral.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalGeneral.Location = new System.Drawing.Point(959, 514);
            this.lblTotalGeneral.Name = "lblTotalGeneral";
            this.lblTotalGeneral.Size = new System.Drawing.Size(41, 18);
            this.lblTotalGeneral.TabIndex = 14;
            this.lblTotalGeneral.Text = "$0.00";
            // 
            // lblIVATotal
            // 
            this.lblIVATotal.AutoSize = true;
            this.lblIVATotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblIVATotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIVATotal.Location = new System.Drawing.Point(959, 479);
            this.lblIVATotal.Name = "lblIVATotal";
            this.lblIVATotal.Size = new System.Drawing.Size(41, 18);
            this.lblIVATotal.TabIndex = 15;
            this.lblIVATotal.Text = "$0.00";
            // 
            // Codigo
            // 
            this.Codigo.HeaderText = "Codigo";
            this.Codigo.Name = "Codigo";
            // 
            // Producto
            // 
            this.Producto.HeaderText = "Producto";
            this.Producto.Name = "Producto";
            this.Producto.Width = 280;
            // 
            // Cantidad
            // 
            this.Cantidad.HeaderText = "Cantidad";
            this.Cantidad.Name = "Cantidad";
            // 
            // Precio
            // 
            this.Precio.HeaderText = "Precio";
            this.Precio.Name = "Precio";
            // 
            // Subtotal
            // 
            this.Subtotal.HeaderText = "Subtotal";
            this.Subtotal.Name = "Subtotal";
            this.Subtotal.ReadOnly = true;
            // 
            // Descuento
            // 
            this.Descuento.HeaderText = "Descuento";
            this.Descuento.Name = "Descuento";
            // 
            // IVA
            // 
            this.IVA.HeaderText = "IVA";
            this.IVA.Name = "IVA";
            this.IVA.ReadOnly = true;
            // 
            // Total
            // 
            this.Total.HeaderText = "Total";
            this.Total.Name = "Total";
            this.Total.ReadOnly = true;
            // 
            // FVenta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1064, 691);
            this.Controls.Add(this.lblIVATotal);
            this.Controls.Add(this.lblTotalGeneral);
            this.Controls.Add(this.lblDescuentoTotal);
            this.Controls.Add(this.lblSubtotalTotal);
            this.Controls.Add(this.lblTotalGenText);
            this.Controls.Add(this.lblIVAText);
            this.Controls.Add(this.lblDescText);
            this.Controls.Add(this.lblSubtotalText);
            this.Controls.Add(this.DGV1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.T2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.T1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.DTP1);
            this.Name = "FVenta";
            this.Text = "FVenta";
            this.Load += new System.EventHandler(this.FVenta_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGV1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker DTP1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox T1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox T2;
        private System.Windows.Forms.DataGridView DGV1;
        private System.Windows.Forms.Label lblSubtotalText;
        private System.Windows.Forms.Label lblDescText;
        private System.Windows.Forms.Label lblIVAText;
        private System.Windows.Forms.Label lblSubtotalTotal;
        private System.Windows.Forms.Label lblTotalGenText;
        private System.Windows.Forms.Label lblDescuentoTotal;
        private System.Windows.Forms.Label lblTotalGeneral;
        private System.Windows.Forms.Label lblIVATotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn Codigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Producto;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn Precio;
        private System.Windows.Forms.DataGridViewTextBoxColumn Subtotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn Descuento;
        private System.Windows.Forms.DataGridViewTextBoxColumn IVA;
        private System.Windows.Forms.DataGridViewTextBoxColumn Total;
    }
}