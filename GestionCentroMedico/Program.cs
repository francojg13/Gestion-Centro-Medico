using System;
using System.Windows.Forms;
using GestionCentroMedico.Formularios;
using GestionCentroMedico.Modelos;

namespace GestionCentroMedico
{
    internal static class Program
    {
        // Variable estática para almacenar el usuario actual
        public static Usuario UsuarioActual { get; set; }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Mostrar login primero
            FormLogin formLogin = new FormLogin();

            if (formLogin.ShowDialog() == DialogResult.OK)
            {
                // Usuario autenticado correctamente
                UsuarioActual = formLogin.UsuarioAutenticado;

                // Abrir formulario principal
                Application.Run(new FormPrincipal());
            }
            else
            {
                // Usuario canceló el login, cerrar aplicación
                Application.Exit();
            }
        }
    }
}