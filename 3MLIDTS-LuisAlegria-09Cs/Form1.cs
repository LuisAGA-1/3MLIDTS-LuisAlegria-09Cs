using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3MLIDTS_LuisAlegria_09Cs
{
    public partial class Form1 : Form
    {

        delegate void SetTextDelegate(string value);
        public SerialPort ArduinoPort { get; }



        public Form1()
        {
            InitializeComponent();
            ArduinoPort = new SerialPort();
            ArduinoPort.PortName = "COM8"; // Cambia según el puerto de tu equipo
            ArduinoPort.BaudRate = 9600;
            ArduinoPort.DataBits = 8;
            ArduinoPort.ReadTimeout = 500;
            ArduinoPort.WriteTimeout = 500;

            ArduinoPort.DataReceived += new SerialDataReceivedEventHandler(DataReceivedHandler);
            btnConectar.Click += btnConectar_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
        {
            string dato = ArduinoPort.ReadLine();
            EscribirTxt(dato);
        }

        private void EscribirTxt(string dato)
        {
            if (InvokeRequired)
            {
                try
                {
                    Invoke(new SetTextDelegate(EscribirTxt), dato);
                }
                catch
                {
                    Console.WriteLine("Error");
                }
            }
            else
            {
                lbTemperatura.Text = dato;
            }
        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            btnDesconectar.Enabled = true;

            try
            {
                if (!ArduinoPort.IsOpen)
                {
                    ArduinoPort.Open();
                }

                if (int.TryParse(tbLimiteTemp.Text, out int temperaturaLimit))
                {
                    string LimiteString = temperaturaLimit.ToString();
                    ArduinoPort.Write(LimiteString);
                }
                else
                {
                    MessageBox.Show("Ingrese los valores numéricos en el límite de temperatura",
                                    "Error del Valor", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                lbConexxion.Text = "Conexión OK";
                lbConexxion.ForeColor = System.Drawing.Color.Lime;
            }
            catch
            {
                MessageBox.Show("Configure el puerto de comunicación correcto o desconecte",
                                "Error de Puerto de Comunicación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDesconectar_Click(object sender, EventArgs e)
        {
            btnConectar.Enabled = true;
            btnDesconectar.Enabled = false;

            if (ArduinoPort.IsOpen)
            {
                ArduinoPort.Close();
            }

            lbConexxion.Text = "Desconectado";
            lbConexxion.ForeColor = System.Drawing.Color.Red;
            lbTemperatura.Text = "00.00";
        }
    }
}

