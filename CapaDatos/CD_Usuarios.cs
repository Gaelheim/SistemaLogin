using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class CD_Usuarios
    {
        private Conexion conexion = new Conexion();

        // Método para validar usuario
        public DataTable ValidarUsuario(string nombreUsuario, string contrasena)
        {
            DataTable tabla = new DataTable();
            SqlConnection conn = null;

            try
            {
                conn = conexion.ObtenerConexion();
                SqlCommand cmd = new SqlCommand("SP_ValidarUsuario", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
                cmd.Parameters.AddWithValue("@Contrasena", contrasena);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(tabla);
                return tabla;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de datos: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion(conn);
            }
        }

        // Método para listar todos los usuarios
        public DataTable ListarUsuarios()
        {
            DataTable tabla = new DataTable();
            SqlConnection conn = null;

            try
            {
                conn = conexion.ObtenerConexion();
                SqlCommand cmd = new SqlCommand("SP_ListarUsuarios", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(tabla);
                return tabla;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar usuarios: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion(conn);
            }
        }
    
}
}
