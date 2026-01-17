using System;
using System.Windows.Forms;
using CapaNegocio;

namespace SistemaLogin
{
    public partial class Form1 : Form
    {
        CN_Usuarios objetoCN = new CN_Usuarios();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                string nombreCompleto; bool resultado = objetoCN.ValidarCredenciales(txtUsuario.Text.Trim(), txtContrasena.Text.Trim(), out nombreCompleto);

                if (resultado)
                {
                    MessageBox.Show("Bienvenido: " + nombreCompleto, "Acceso Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Aquí puedes abrir otro formulario //
                    //frmPrincipal frm = new frmPrincipal(); 
                    //frm.Show(); 
                    this.Hide();
                }

                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos", "Error de Autenticación", MessageBoxButtons.OK, MessageBoxIcon.Error); txtContrasena.Clear(); txtUsuario.Focus();
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void frmLogin_Load(object sender, EventArgs e) { txtUsuario.Focus(); }
    }
}

