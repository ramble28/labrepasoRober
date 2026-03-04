using repaso;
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

namespace labrepasoRober
{
    public partial class Form1 : Form
    {
        List<empleado> empleadoslista = new List<empleado>();
        List<Asistencia> asistencias = new List<Asistencia>();
        List<Reporte> reportes = new List<Reporte>();
        public Form1()
        {
            InitializeComponent();
        }


        private void LeerAsistencia()
        {
            string fileName = "Asistencia.txt";


            FileStream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
            StreamReader reader = new StreamReader(stream);


            while (reader.Peek() > -1)

            {
                Asistencia asistencia = new Asistencia();
                asistencia.NoEmpleado = Convert.ToInt16(reader.ReadLine());
                asistencia.Horastrabajadas = Convert.ToInt16(reader.ReadLine());
                asistencia.Mes = Convert.ToInt16(reader.ReadLine());
                asistencias.Add(asistencia);
            }

            reader.Close();
            mostrarAsistencia();

        }

        private void LeerEmpleado()
        {

            string fileName = "empleados.txt";


            FileStream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
            StreamReader reader = new StreamReader(stream);


            while (reader.Peek() > -1)

            {
                empleado leerempleado = new empleado();
                leerempleado.Numeroempleado = Convert.ToInt16(reader.ReadLine());
                leerempleado.Nombre = reader.ReadLine();
                leerempleado.Apellido = reader.ReadLine();
                leerempleado.Sueldoxhora = Convert.ToDecimal(reader.ReadLine());

                empleadoslista.Add(leerempleado);
            }

            reader.Close();
            mostrar();

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void mostrar()
        {
            dataGridViewEmpleados.DataSource = null;
            dataGridViewEmpleados.DataSource = empleadoslista;
        }

        private void buttonReporte_Click(object sender, EventArgs e)
        {
            foreach (var empleado in empleadoslista)
            {
                foreach (var asistencia in asistencias)
                {
                    if (empleado.Numeroempleado == asistencia.NoEmpleado)
                    {
                        Reporte reporte = new Reporte();
                        reporte.Nombre = empleado.Nombre;
                        reporte.Apellido = empleado.Apellido;
                        reporte.SueldoMes = empleado.Sueldoxhora * asistencia.Horastrabajadas;
                        reporte.Mes = asistencia.Mes;
                        reportes.Add(reporte);
                    }
                }
            }
            mostrarReporte();
        }

        private void mostrarAsistencia()
        {
            dataGridViewAsistencia.DataSource = null;
            dataGridViewAsistencia.DataSource = asistencias;

        }

        private void mostrarReporte()
        {
            dataGridViewReporte.DataSource = null;
            dataGridViewReporte.DataSource = reportes;
        }

        private void GuardarEmpleado()
        {
            FileStream stream = new FileStream("empleados.txt", FileMode.Create, FileAccess.Write);

            StreamWriter writer = new StreamWriter(stream);

            foreach (var item in empleadoslista)
            {
                writer.WriteLine(item.Numeroempleado);
                writer.WriteLine(item.Nombre);
                writer.WriteLine(item.Apellido);
                writer.WriteLine(item.Sueldoxhora);
            }

            writer.Close();
            mostrar();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LeerEmpleado();
            LeerAsistencia();
            mostrar();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //p
            empleado nuevoempleado = new empleado();
            nuevoempleado.Numeroempleado = Convert.ToInt16(numericEmpleado.Value);
            nuevoempleado.Nombre = textBoxNombre.Text;
            nuevoempleado.Apellido = textBoxApellido.Text;
            nuevoempleado.Sueldoxhora = numericSueldo.Value;

            empleadoslista.Add(nuevoempleado);
            GuardarEmpleado();
            mostrar();
            //w
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Asistencia asistencia = new Asistencia();
            asistencia.NoEmpleado = Convert.ToInt16(numericEmpleadoAsistencia.Value);
            asistencia.Horastrabajadas = Convert.ToInt16(numericHorasTrabajadasAsistencia.Value);
            asistencia.Mes = Convert.ToInt16(numericMesAsistencia.Value);
            asistencias.Add(asistencia);
            GuardarAsistencia();
            mostrarAsistencia();
        }

        private void GuardarAsistencia()
        {
            FileStream stream = new FileStream("Asistencia.txt", FileMode.Create, FileAccess.Write);

            StreamWriter writer = new StreamWriter(stream);

            foreach (var item in asistencias)
            {
                writer.WriteLine(item.NoEmpleado);
                writer.WriteLine(item.Horastrabajadas);
                writer.WriteLine(item.Mes);

            }

            writer.Close();
            mostrarAsistencia();

        }
    }
}
