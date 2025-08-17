using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace MiAgenda1
{
    public class Cita
    {
        public string Paciente { get; set; }
        public DateTime FechaHora { get; set; }

        public override string ToString()
        {
            return $"{FechaHora:dd/MM/yyyy HH:mm} - {Paciente}";
        }
    }

    public class FormAgenda : Form
    {
        private TextBox txtPaciente;
        private DateTimePicker dtpFechaHora;
        private Button btnAgregar;
        private Button btnEditar;
        private Button btnEliminar;
        private ListBox lstCitas;

        private List<Cita> citas = new List<Cita>();
        private string tipoUsuario;

        // Constructor con parámetro para recibir el tipo de usuario
        public FormAgenda(string usuario)
        {
            tipoUsuario = usuario;
            InitializeForm();
        }

        // Constructor vacío por si quieres crear sin parámetros
        public FormAgenda()
        {
            tipoUsuario = "general";
            InitializeForm();
        }

        private void InitializeForm()
        {
            this.Text = $"Agenda - Usuario: {tipoUsuario}";
            this.Width = 600;
            this.Height = 400;

            // Campos y controles
            txtPaciente = new TextBox { Left = 20, Top = 20, Width = 200 };
            this.Controls.Add(txtPaciente);

            dtpFechaHora = new DateTimePicker
            {
                Left = 240,
                Top = 20,
                Width = 200,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy HH:mm"
            };
            this.Controls.Add(dtpFechaHora);

            btnAgregar = new Button { Text = "Agregar", Left = 460, Top = 20, Width = 100 };
            btnAgregar.Click += BtnAgregar_Click;
            this.Controls.Add(btnAgregar);

            btnEditar = new Button { Text = "Editar", Left = 460, Top = 60, Width = 100 };
            btnEditar.Click += BtnEditar_Click;
            this.Controls.Add(btnEditar);

            // Mostrar botón Eliminar solo si es admin
            if (tipoUsuario.ToLower() == "admin")
            {
                btnEliminar = new Button { Text = "Eliminar", Left = 460, Top = 100, Width = 100 };
                btnEliminar.Click += BtnEliminar_Click;
                this.Controls.Add(btnEliminar);
            }

            lstCitas = new ListBox { Left = 20, Top = 60, Width = 420, Height = 280 };
            this.Controls.Add(lstCitas);
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPaciente.Text))
            {
                MessageBox.Show("Ingrese el nombre del paciente");
                return;
            }

            Cita nuevaCita = new Cita
            {
                Paciente = txtPaciente.Text,
                FechaHora = dtpFechaHora.Value
            };

            citas.Add(nuevaCita);
            lstCitas.Items.Add(nuevaCita);

            txtPaciente.Clear();
            dtpFechaHora.Value = DateTime.Now;
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (lstCitas.SelectedIndex >= 0)
            {
                int index = lstCitas.SelectedIndex;
                citas.RemoveAt(index);
                lstCitas.Items.RemoveAt(index);
            }
            else
            {
                MessageBox.Show("Seleccione una cita para eliminar");
            }
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (lstCitas.SelectedIndex >= 0)
            {
                int index = lstCitas.SelectedIndex;
                Cita cita = citas[index];

                if (string.IsNullOrWhiteSpace(txtPaciente.Text))
                {
                    MessageBox.Show("Ingrese el nombre del paciente para editar");
                    return;
                }

                cita.Paciente = txtPaciente.Text;
                cita.FechaHora = dtpFechaHora.Value;

                lstCitas.Items[index] = cita;
                txtPaciente.Clear();
                dtpFechaHora.Value = DateTime.Now;
            }
            else
            {
                MessageBox.Show("Seleccione una cita para editar");
            }
        }
    }
}
