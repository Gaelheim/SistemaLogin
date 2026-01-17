using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CapaDatos;

namespace CapaNegocio
{
     public class CN_Usuarios
    {
        private CD_Usuarios objetoCD = new CD_Usuarios(); 
        // Método para validar credenciales
        public bool ValidarCredenciales(string usuario, string contrasena, out string nombreCompleto) 
        { nombreCompleto = string.Empty; try 
            { 
                // Validaciones de negocio
                if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contrasena)) 
                { throw new Exception("El usuario y contraseña son obligatorios"); } 
                if (usuario.Length < 3) { throw new Exception("El usuario debe tener al menos 3 caracteres"); 
                } // Llamar a la capa de datos
                  DataTable resultado = objetoCD.ValidarUsuario(usuario, contrasena); 
                if (resultado.Rows.Count > 0) 
                { nombreCompleto = resultado.Rows[0]["NombreCompleto"].ToString(); return true; } 
                else { return false; } } catch (Exception ex) { throw new Exception("Error en la validación: " + ex.Message); } 
        } // Método para obtener lista de usuarios
          public DataTable ObtenerUsuarios() 
        { try { return objetoCD.ListarUsuarios(); } catch (Exception ex) { throw new Exception("Error al obtener usuarios: " + ex.Message); 
            
          } 
        } 
    } 
    
}
