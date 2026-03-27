using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinMySQL.Clases;

namespace Asistencia.Forms
{
    public partial class frmAlumno : Form
    {
        Datos datos = new Datos();
        bool update;
        int id;
        public frmAlumno()
        {
            InitializeComponent();
        }

        public frmAlumno(int id, string nc, string nombre, string appaterno, string apmaterno)
        {
            InitializeComponent();
            this.id = id;
            txtNumControl.Text = nc;
            txtNombre.Text = nombre;
            txtPaterno.Text = appaterno;
            txtMaterno.Text = apmaterno;
            update = true;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            //checar que numero de control no este vacio
            if (txtNumControl.Text == "")
            {
                MessageBox.Show("Ingrese un numero de control", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (update == false)
            {
                bool resultado = datos.EjecutarComando(
                    $"insert into ALUMNOS(NumControl, Nombre, ApPaterno, ApMaterno)" +
                    $"values('{txtNumControl.Text}','{txtNombre.Text}','{txtPaterno.Text}','{txtMaterno.Text}')");

                if (resultado)
                {
                    MessageBox.Show("Alumno agregado correctamente");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error al agregar el alumno");
                }
            }
            else
            {
                bool resultado = datos.EjecutarComando(
                    $"update ALUMNOS set NumControl='{txtNumControl.Text}'," +
                    $" Nombre='{txtNombre.Text}',ApPaterno='{txtPaterno.Text}',ApMaterno='{txtMaterno.Text}'" +
                    $"where idALUMNOS = {id}");

                if (resultado)
                {
                    MessageBox.Show("Alumno actualizado correctamente");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error al actualizar el alumno");
                }
            }

        }

    }
}
