using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClasificadorVirusWinForms
{
    public partial class Form1 : Form
    {
        private List<Virus> listaVirus = new List<Virus>();
        public Form1()
        {

            InitializeComponent();
            dataGridView1.ColumnCount = 4; 
            dataGridView1.Columns[0].Name = "Nombre del Virus";
            dataGridView1.Columns[1].Name = "Tipo de Virus"; 
            dataGridView1.Columns[2].Name = "Forma de Propagación";
            dataGridView1.Columns[3].Name = "Acción Destructiva";
        }
        // Clase Virus
        public class Virus 
        { public string Nombre { get; set; }
            public string Tipo { get; set; } 
            public string Propagacion { get; set; }
             public string Accion { get; set; }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var virus = new Virus
            {
                Nombre = txtNombre.Text,
                Tipo = cmbTipo.SelectedItem?.ToString() ?? "",
                Propagacion = cmbPropagacion.SelectedItem?.ToString() ?? "",
                Accion = txtAccion.Text
            };
            listaVirus.Add(virus);
            // Refresca el DataGridView
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = listaVirus;

        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            using (var writer = new StreamWriter("virus.txt"))
            {
                foreach (var virus in listaVirus)
                {
                    writer.WriteLine($"{virus.Nombre} | {virus.Tipo} | {virus.Propagacion} | {virus.Accion}");

                }
                MessageBox.Show("Archivo exportado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }
    }
}
