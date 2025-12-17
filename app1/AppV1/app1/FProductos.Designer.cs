
namespace Negocio1
{
    partial class FProductos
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
            this.label1 = new System.Windows.Forms.Label();
            this.T1 = new System.Windows.Forms.TextBox();
            this.T2 = new System.Windows.Forms.TextBox();
            this.T3 = new System.Windows.Forms.TextBox();
            this.T4 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.b_guardar = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.b_nuevo = new System.Windows.Forms.Button();
            this.b_derecha = new System.Windows.Forms.Button();
            this.b_izquierda = new System.Windows.Forms.Button();
            this.DGV1 = new System.Windows.Forms.DataGridView();
            this.codigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Producto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label6 = new System.Windows.Forms.Label();
            this.T5 = new System.Windows.Forms.TextBox();
            this.b_actualizar = new System.Windows.Forms.Button();
            this.b_eliminar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.DGV1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(24, 93);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Codigo";
            // 
            // T1
            // 
            this.T1.Location = new System.Drawing.Point(131, 96);
            this.T1.Margin = new System.Windows.Forms.Padding(2);
            this.T1.Name = "T1";
            this.T1.Size = new System.Drawing.Size(111, 20);
            this.T1.TabIndex = 1;
            this.T1.TextChanged += new System.EventHandler(this.T1_TextChanged);
            // 
            // T2
            // 
            this.T2.Location = new System.Drawing.Point(131, 153);
            this.T2.Margin = new System.Windows.Forms.Padding(2);
            this.T2.Name = "T2";
            this.T2.Size = new System.Drawing.Size(198, 20);
            this.T2.TabIndex = 2;
            this.T2.TextChanged += new System.EventHandler(this.T2_TextChanged);
            // 
            // T3
            // 
            this.T3.Location = new System.Drawing.Point(131, 211);
            this.T3.Margin = new System.Windows.Forms.Padding(2);
            this.T3.Name = "T3";
            this.T3.Size = new System.Drawing.Size(111, 20);
            this.T3.TabIndex = 3;
            this.T3.TextChanged += new System.EventHandler(this.T3_TextChanged);
            // 
            // T4
            // 
            this.T4.Location = new System.Drawing.Point(131, 282);
            this.T4.Margin = new System.Windows.Forms.Padding(2);
            this.T4.Name = "T4";
            this.T4.Size = new System.Drawing.Size(111, 20);
            this.T4.TabIndex = 4;
            this.T4.TextChanged += new System.EventHandler(this.T4_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(24, 153);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 20);
            this.label2.TabIndex = 5;
            this.label2.Text = "Producto";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(24, 218);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 20);
            this.label3.TabIndex = 6;
            this.label3.Text = "Cantidad";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(24, 282);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(81, 20);
            this.label4.TabIndex = 7;
            this.label4.Text = "Precio C.";
            // 
            // b_guardar
            // 
            this.b_guardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.b_guardar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b_guardar.Location = new System.Drawing.Point(763, 148);
            this.b_guardar.Margin = new System.Windows.Forms.Padding(2);
            this.b_guardar.Name = "b_guardar";
            this.b_guardar.Size = new System.Drawing.Size(70, 65);
            this.b_guardar.TabIndex = 8;
            this.b_guardar.Text = "Guardar";
            this.b_guardar.UseVisualStyleBackColor = false;
            this.b_guardar.Click += new System.EventHandler(this.b_guardar_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(260, 64);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(260, 20);
            this.label5.TabIndex = 9;
            this.label5.Text = "Gestion de Productos con BDD";
            // 
            // b_nuevo
            // 
            this.b_nuevo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.b_nuevo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b_nuevo.Location = new System.Drawing.Point(763, 76);
            this.b_nuevo.Margin = new System.Windows.Forms.Padding(2);
            this.b_nuevo.Name = "b_nuevo";
            this.b_nuevo.Size = new System.Drawing.Size(70, 65);
            this.b_nuevo.TabIndex = 10;
            this.b_nuevo.Text = "Nuevo";
            this.b_nuevo.UseVisualStyleBackColor = false;
            this.b_nuevo.Click += new System.EventHandler(this.b_nuevo_Click);
            // 
            // b_derecha
            // 
            this.b_derecha.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b_derecha.Location = new System.Drawing.Point(85, 24);
            this.b_derecha.Name = "b_derecha";
            this.b_derecha.Size = new System.Drawing.Size(47, 41);
            this.b_derecha.TabIndex = 11;
            this.b_derecha.Text = ">";
            this.b_derecha.UseVisualStyleBackColor = true;
            this.b_derecha.Click += new System.EventHandler(this.b_derecha_Click);
            // 
            // b_izquierda
            // 
            this.b_izquierda.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b_izquierda.Location = new System.Drawing.Point(32, 24);
            this.b_izquierda.Name = "b_izquierda";
            this.b_izquierda.Size = new System.Drawing.Size(47, 41);
            this.b_izquierda.TabIndex = 12;
            this.b_izquierda.Text = "<";
            this.b_izquierda.UseVisualStyleBackColor = true;
            this.b_izquierda.Click += new System.EventHandler(this.b_izquierda_Click);
            // 
            // DGV1
            // 
            this.DGV1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.codigo,
            this.Producto});
            this.DGV1.Location = new System.Drawing.Point(347, 153);
            this.DGV1.Name = "DGV1";
            this.DGV1.Size = new System.Drawing.Size(389, 190);
            this.DGV1.TabIndex = 13;
            this.DGV1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGV1_CellClick);
            // 
            // codigo
            // 
            this.codigo.HeaderText = "Codigo";
            this.codigo.Name = "codigo";
            // 
            // Producto
            // 
            this.Producto.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Producto.HeaderText = "Producto";
            this.Producto.Name = "Producto";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(381, 114);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(81, 20);
            this.label6.TabIndex = 14;
            this.label6.Text = "Producto";
            // 
            // T5
            // 
            this.T5.Location = new System.Drawing.Point(467, 121);
            this.T5.Margin = new System.Windows.Forms.Padding(2);
            this.T5.Name = "T5";
            this.T5.Size = new System.Drawing.Size(111, 20);
            this.T5.TabIndex = 15;
            this.T5.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.T5_KeyPress);
            // 
            // b_actualizar
            // 
            this.b_actualizar.BackColor = System.Drawing.Color.Fuchsia;
            this.b_actualizar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b_actualizar.Location = new System.Drawing.Point(755, 237);
            this.b_actualizar.Margin = new System.Windows.Forms.Padding(2);
            this.b_actualizar.Name = "b_actualizar";
            this.b_actualizar.Size = new System.Drawing.Size(87, 65);
            this.b_actualizar.TabIndex = 16;
            this.b_actualizar.Text = "Actualizar";
            this.b_actualizar.UseVisualStyleBackColor = false;
            this.b_actualizar.Click += new System.EventHandler(this.b_actualizar_Click);
            // 
            // b_eliminar
            // 
            this.b_eliminar.BackColor = System.Drawing.Color.Red;
            this.b_eliminar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b_eliminar.Location = new System.Drawing.Point(755, 321);
            this.b_eliminar.Margin = new System.Windows.Forms.Padding(2);
            this.b_eliminar.Name = "b_eliminar";
            this.b_eliminar.Size = new System.Drawing.Size(87, 65);
            this.b_eliminar.TabIndex = 17;
            this.b_eliminar.Text = "Eliminar";
            this.b_eliminar.UseVisualStyleBackColor = false;
            this.b_eliminar.Click += new System.EventHandler(this.b_eliminar_Click);
            // 
            // FProductos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(861, 427);
            this.Controls.Add(this.b_eliminar);
            this.Controls.Add(this.b_actualizar);
            this.Controls.Add(this.T5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.DGV1);
            this.Controls.Add(this.b_izquierda);
            this.Controls.Add(this.b_derecha);
            this.Controls.Add(this.b_nuevo);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.b_guardar);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.T4);
            this.Controls.Add(this.T3);
            this.Controls.Add(this.T2);
            this.Controls.Add(this.T1);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FProductos";
            this.Text = "FProductos";
            this.Load += new System.EventHandler(this.FProductos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGV1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox T1;
        private System.Windows.Forms.TextBox T2;
        private System.Windows.Forms.TextBox T3;
        private System.Windows.Forms.TextBox T4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button b_guardar;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button b_nuevo;
        private System.Windows.Forms.Button b_derecha;
        private System.Windows.Forms.Button b_izquierda;
        private System.Windows.Forms.DataGridView DGV1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox T5;
        private System.Windows.Forms.DataGridViewTextBoxColumn codigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Producto;
        private System.Windows.Forms.Button b_actualizar;
        private System.Windows.Forms.Button b_eliminar;
    }
}