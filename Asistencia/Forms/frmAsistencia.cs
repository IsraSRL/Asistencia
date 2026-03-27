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
    public partial class frmAsistencia : Form
    {
        DataSet ds = new DataSet();
        Datos datos = new Datos();
        public frmAsistencia()
        {
            InitializeComponent();

        }

        public void Asistencia()
        {
            foreach (DataGridViewRow fila in dgvAsistencia.Rows)
            {
                if (fila.Cells["Asistio"].Value != null)
                {
                    int asistio = Convert.ToInt32(fila.Cells["Asistio"].Value);

                    if (asistio == 1)
                    {
                        fila.DefaultCellStyle.BackColor = Color.FromArgb(120, 255, 120);
                    }
                    else
                    {
                        fila.DefaultCellStyle.BackColor = Color.FromArgb(255, 120, 120);
                    }
                }
            }
        }
        public void Cargar()
        {
            //mostrar los registros del dia, mes y año
            try
            {
                //junta la tabla alumnos con la tabla asistencia, creando una columna llamada asistio la cual ayuda
                // a pintar el fondo de verde si es 1 o rojo si es 0
                ds = datos.Ejecutar("select alu.NumControl, alu.Nombre, alu.ApPaterno, alu.ApMaterno, Fecha, " +
                    " case when asi.NumControl is null then 0 else 1 end as Asistio " +
                    " from ALUMNOS alu left join ASISTENCIA asi on alu.NumControl = asi.NumControl" +
                    $" and Fecha like '{dtpAsistencia.Value:dd/MM/yyyy}'");

                if (ds != null)
                {
                    dgvAsistencia.DataSource = ds.Tables[0];
                    dgvAsistencia.Columns["Asistio"].Visible = false;
                    Asistencia();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //funcion para enfocar al numero de control registrado, para confirmar que se le tomo asistencia
        public void Enfocar(string NumControl)
        {
            foreach (DataGridViewRow fila in dgvAsistencia.Rows)
            {
                if (fila.Cells[0].Value != null)
                {
                    if (fila.Cells[0].Value.ToString() == NumControl)
                    {
                        //deselecciona las filas que tenia seleccionadas
                        dgvAsistencia.ClearSelection();

                        //selecciona la fila con el numero de control
                        fila.Selected = true;
                        dgvAsistencia.CurrentCell = fila.Cells[0];

                        //mueve el scroll en caso de no ser visible sin el scroll
                        dgvAsistencia.FirstDisplayedScrollingRowIndex = fila.Index;

                        //volver a deseleccionar para que el fondo se vea verde y no azul(color de seleccion)
                        dgvAsistencia.ClearSelection();
                    }
                }
            }
        }

        private void frmAsistencia_Load(object sender, EventArgs e)
        {
            Cargar();
        }

        private void txtNumControl_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                // evitar que presionen el Enter a lo tonto
                e.Handled = true;

                string NumeroControl = txtNumControl.Text;

                //checar que tenga un alumno para registrar
                if (NumeroControl == "")
                {
                    MessageBox.Show("Ingrese un numero de control", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                //validar si el alumno ya tiene asistencia
                bool validarAsistencia = datos.EjecutarComando(
                    " select * from ASISTENCIA " +
                    $" where NumControl = {NumeroControl} " +
                    $" and Fecha like '{dtpAsistencia.Value:dd/MM/yyyy}'");

                if (validarAsistencia)
                {
                    MessageBox.Show("Este alumno ya tiene asistencia","Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Enfocar(txtNumControl.Text);

                    txtNumControl.Text = "";
                    txtNumControl.Focus();
                    return;
                }

                //insertar la asistencia en la BD
                bool resultado = datos.EjecutarComando(
                    $"insert into ASISTENCIA(NumControl, Fecha)" +
                    $"values('{txtNumControl.Text}','{dtpAsistencia.Value:dd/MM/yyyy}')");

                if (resultado)
                {
                    Cargar();

                    Enfocar(txtNumControl.Text);
                    txtNumControl.Text = "";

                    //volver a enfocar el txt para volver a tomar asistencia inmediatamente
                    txtNumControl.Focus();
                }
            }
        }

        private void dtpAsistencia_ValueChanged(object sender, EventArgs e)
        {
            Cargar();
        }

        private void quitarAsistenciaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int NC = Convert.ToInt32(dgvAsistencia.CurrentRow.Cells[0].Value);
            if (MessageBox.Show($"¿Deseas quitarle la asistencia a {dgvAsistencia.CurrentRow.Cells["Nombre"].Value}?",
                "Sistema", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                bool eliminar = datos.EjecutarComando(
                    $"Delete from ASISTENCIA where NumControl = {NC}");

                if (eliminar)
                {
                    MessageBox.Show($"Se quito la asistencia al alumno {NC}", "Sistema");
                }
                else
                {
                    MessageBox.Show("Hubo un error al intentar eliminar la asistencia");
                }
                Cargar();
            }
        }
    }
}
