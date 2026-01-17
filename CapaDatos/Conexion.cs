using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class Conexion
    { // Cadena de conexión
      private string cadenaConexion = "Data Source=.;Initial Catalog=DB_SistemaUsuarios;Integrated Security=True"; 
      // Propiedad para obtener la conexión
      public SqlConnection ObtenerConexion() { SqlConnection conexion = new SqlConnection(cadenaConexion); 
            try { conexion.Open(); return conexion; } catch (Exception ex) { throw new Exception("Error al conectar con la base de datos: " + ex.Message); } } 
        // Método para cerrar la conexión
        public void CerrarConexion(SqlConnection conexion) 
        { if (conexion != null && conexion.State == System.Data.ConnectionState.Open) { conexion.Close(); } } }
    }
