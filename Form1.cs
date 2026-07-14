using AplicacionesEscritorioCRUD.Clases;
using System.Runtime.CompilerServices;

namespace AplicacionesEscritorioCRUD
{
    public partial class FrmEstudiante : Form
    {
        private string Modo = "N";

        public FrmEstudiante()
        {
            InitializeComponent();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            limpiar();
            this.Modo = "N";
            this.txtCedula.Enabled = true;
        }

        private void limpiar()
        {
            this.txtCedula.Text = "";
            this.txtNombres.Text = "";
            this.txtApellidos.Text = "";
            this.dtpFechaNacimiento.Value = DateTime.Now;
            this.rdbMasculino.Checked = false;
            this.rdbFemenino.Checked = false;
            this.cbxEstado.SelectedIndex = -1;
            this.cbxBecado.Checked = false;
            this.txtDireccion.Text = "";
            this.cbxCarrera.SelectedIndex = -1;
            this.txtPension.Text = "";
            this.cbxSemestre.SelectedIndex = -1;



        }

        private void btnGrabar_Click(object sender, EventArgs e)
        {
            if (validar())
            {
                if (Modo == "N")
                {
                    Estudiante objEstudiante = new Estudiante(
                        this.txtCedula.Text,
                        this.txtNombres.Text,
                        this.txtApellidos.Text,
                        this.dtpFechaNacimiento.Value,
                        this.rdbMasculino.Checked ? "Masculino" : "Femeenino",
                        this.cbxEstado.SelectedItem.ToString(),
                        this.cbxBecado.Checked,
                         this.txtDireccion.Text,
                         this.cbxCarrera.SelectedItem.ToString(),
                         decimal.Parse(this.txtPension.Text),
                         int.Parse(this.cbxSemestre.SelectedItem.ToString())
                     );
                    Database.estudiantes.Add(objEstudiante);
                    MessageBox.Show($"Estudiante {this.txtNombres.Text + " " + this.txtApellidos.Text} registrado correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    limpiar();

                }
                else if (Modo == "A")
                {
                    Estudiante estudiante_encontrado = Database.estudiantes.Find(x => x.Cedula == this.txtCedula.Text);
                    estudiante_encontrado.actualizar(
                     this.txtNombres.Text,
                     this.txtApellidos.Text,
                     this.dtpFechaNacimiento.Value,
                     this.rdbMasculino.Checked ? "Masculino" : "Femenino",
                     this.cbxEstado.SelectedItem.ToString(),
                     this.cbxBecado.Checked,
                     this.txtDireccion.Text,
                     this.cbxCarrera.SelectedItem.ToString(),
                     decimal.Parse(this.txtPension.Text),
                     int.Parse(this.cbxSemestre.SelectedItem.ToString())
                    );

                    MessageBox.Show($"Estudiante {this.txtNombres.Text + " " + this.txtApellidos.Text} actualizado correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }


            }
        }
        private bool validar()
        {
            if (txtCedula.Text == "")
            {
                MessageBox.Show("Debe ingresar la cédula del estudiante", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtCedula.Focus();
                return false;
            }

            if (txtNombres.Text == "")
            {
                MessageBox.Show("Debe ingresar el nombre  del estudiante", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtNombres.Focus();
                return false;
            }

            if (txtApellidos.Text == "")
            {
                MessageBox.Show("Debe ingresar el apellido  del estudiante", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtApellidos.Focus();
                return false;
            }

            if (dtpFechaNacimiento.Value == DateTime.Now)
            {
                MessageBox.Show("Debe ingresar la fecha de nacimiento  del estudiante", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtApellidos.Focus();
                return false;
            }

            if (cbxEstado.SelectedIndex == -1)
            {
                MessageBox.Show("Debe ingresar un estado civil   del estudiante", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.cbxEstado.Focus();
                return false;
            }
            if (cbxCarrera.SelectedIndex == -1)
            {
                MessageBox.Show("Debe ingresar una carrera   del estudiante", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.cbxCarrera.Focus();
                return false;
            }







            return true;
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            String cedula_ingresada = this.txtCedula.Text;
            Estudiante estudiante_encontrado = Database.estudiantes.Find(x => x.Cedula == cedula_ingresada);
            if (estudiante_encontrado == null)
            {
                MessageBox.Show($"Estudiante con cédula {cedula_ingresada} no encontrado", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            llenarPantalla(estudiante_encontrado);
            this.Modo = "A";
            this.txtCedula.Enabled = false;
        }

        private void llenarPantalla(Estudiante? estudiante_encontrado)
        {
            this.txtCedula.Text = estudiante_encontrado.Cedula;
            this.txtNombres.Text = estudiante_encontrado.Nombres;
            this.txtApellidos.Text = estudiante_encontrado.Apellidos;
            this.dtpFechaNacimiento.Value = estudiante_encontrado.FechaNacimiento;
            if (estudiante_encontrado.Sexo == "Masculino")
            {
                this.rdbMasculino.Checked = true;
            }
            else
            {
                this.rdbFemenino.Checked = true;
            }
            this.cbxEstado.SelectedItem = estudiante_encontrado.Estado_civil;
            this.cbxBecado.Checked = estudiante_encontrado.Es_becado;
            this.txtDireccion.Text = estudiante_encontrado.Direccion;
            this.cbxCarrera.SelectedItem = estudiante_encontrado.Carrera;
            this.txtPension.Text = estudiante_encontrado.Costo_pension.ToString();
            this.cbxSemestre.SelectedItem = estudiante_encontrado.Semestre.ToString();
        }




        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (Modo != "A")
            {
                MessageBox.Show("Debe consultar un estudiante para poder eliminarlo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                if (MessageBox.Show($"¿Está seguro que desea eliminar al estudiante {this.txtNombres.Text + " " + this.txtApellidos.Text}?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Estudiante estudiante_encontrado = Database.estudiantes.Find(x => x.Cedula == this.txtCedula.Text);
                    Database.estudiantes.Remove(estudiante_encontrado);
                    MessageBox.Show($"Estudiante {this.txtNombres.Text + " " + this.txtApellidos.Text} eliminado correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    limpiar();
                }
            }
        }
    }
}