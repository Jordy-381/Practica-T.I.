using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Capa_Datos
{
    public class Conexion
    {
        public OleDbConnection cnn = new OleDbConnection(
            @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\Users\admin\Downloads\appv1\app1\Tienda.mdb");
        
        public void AbrirConexion()
        {
            try
            {
                cnn.Open();
                MessageBox.Show("Conexión abierta correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir la conexión: " + ex.Message);
            }
        }

        public void INIO(string sql)
        {
            //Insertar(insert into), actualizar(update), eliminar(delete) datos de ida hacia la base de datos
            cnn.Close();
            // abre la conexión (NOTA: Esta línea no abre la conexión, revisa la lógica)
            cnn.Open();
            // OleDbCommand cdo = new OleDbCommand(sql, cnn); // Línea comentada en la imagen
            OleDbCommand cdo = new OleDbCommand(sql, cnn);
            cdo.ExecuteNonQuery();
            cnn.Close();
        }

        public DataTable Seleccionar(string sql)
        { DataTable dt = new DataTable();
            cnn.Close();
            cnn.Open();
            OleDbDataAdapter da = new OleDbDataAdapter(sql, cnn);

            da.Fill(dt);
            cnn.Close();

            return dt;
        }
    }
}