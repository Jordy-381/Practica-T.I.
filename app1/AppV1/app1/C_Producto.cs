using Capa_Datos;
using Negocio1;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing.Text;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Capa_Negocio
{
    public class C_Producto
    {
        public string codigo;
        public string nombre;
        public DataTable dt { get; set; }
        public float cantidad { get; set; }
        public float precioc { get; set; }

        string sql;
        Capa_Datos.Conexion con = new Capa_Datos.Conexion();

        public void Insertar()
        {
            sql = "Insert Into Productos  values ('" + codigo + "','" + nombre + "'," + cantidad + "," + precioc + ")";

            con.INIO(sql);
        }

        public void Buscar(int tipo)
        {
            string sql;
            if (tipo == 0) 
            {
                sql = "Select Top 1 * from Productos";
                dt = con.Seleccionar(sql);
            }

            if (tipo == 1) 
            {
                sql = "Select Top 1 * from Productos where Pro_Cod < '" + codigo + "' order by Pro_Cod DESC";
                dt = con.Seleccionar(sql);
            }

            if(tipo == 2)
            {
                sql = "Select Top 1 * from Productos where Pro_Cod > '" + codigo + "' order by Pro_Cod ASC";
                dt = con.Seleccionar(sql);
            }

            if (tipo == 3)
            {//FILTRAR POR UNA PARTE DE TEXTO             
                sql = "Select * from Productos where Pro_Desc like '%" + nombre + "%'  ORDER BY Pro_Desc ";
                dt = con.Seleccionar(sql);
            }

            if (tipo == 4)
            {//BUSCAR POR CODIGO              
                sql = "Select * from Productos where Pro_Cod = '" + codigo + "'  ORDER BY Pro_Cod DESC ";
                dt = con.Seleccionar(sql);
            }

        }


        public void actualizar()
        {
            string sql;
            sql = "Update Productos set Pro_Desc='" + nombre + "', Pro_Can=" + cantidad + ", Pro_Pco=" + precioc + " where Pro_Cod='" + codigo + "'";
            con.INIO(sql);
        }

        public void Eliminar()
        {
            string sql;
            sql = "Delete From Productos where Pro_Cod='" + codigo + "'";
            con.INIO(sql);
        }
    }
}