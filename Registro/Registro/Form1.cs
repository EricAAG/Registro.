using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Registro
{
    public partial class Form1 : Form
    {
        private BindingList<Persona> personas = new BindingList<Persona>();

        public Form1()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbProfesion.Items.AddRange(new[] {"ALUMNO", "PROFESOR"} );
            cmbProfesion.SelectedIndex = 0;

            dataGridView1.DataSource = personas;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
           
        }

        private void btnAgregar_Click(object sender, EventArgs e)
    
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) ||
                string.IsNullOrWhiteSpace(txtEdad.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Verificar",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Asignar el foco al primer campo vacío
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                    txtNombre.Focus();
                else if (string.IsNullOrWhiteSpace(txtApellido.Text))
                    txtApellido.Focus();
                else
                    txtEdad.Focus();

                return;
            }

            var persona = new Persona();

            { 
                persona.Nombre = txtNombre.Text.Trim().ToUpper();
                persona.Apellido = txtApellido.Text.Trim().ToUpper();
                persona.Edad = int.Parse(txtEdad.Text.Trim());
                persona.Tipo = cmbProfesion.SelectedItem.ToString();
            }

                personas.Add(persona);
                txtNombre.Clear();
                txtApellido.Clear();
                txtEdad.Clear();
                cmbProfesion.SelectedIndex = 0;
                txtNombre.Focus();
        
}

    }
}
