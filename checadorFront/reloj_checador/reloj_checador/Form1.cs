using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace reloj_checador
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ConfigurarTimer();
            ActualizarFecha();

            // Texto inicial en el campo userId
            userId.Text = "Ingrese ID";
            userId.ForeColor = Color.Gray;

            // Asignar eventos
            userId.Enter += userId_Enter;
            userId.Leave += userId_Leave;
        }

        private void ConfigurarTimer()
        {
            Timer timer = new Timer();
            timer.Interval = 1000; // Actualización cada segundo
            timer.Tick += timer_Tick;
            timer.Start();
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            // Actualiza la hora en tiempo real
            timer_lab.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void ActualizarFecha()
        {
            // Actualizar la fecha en formato día, mes y año
            DateTime fechaActual = DateTime.Now;
            fechaCompleta.Text = fechaActual.ToString("dd 'de' MMMM yyyy",
                                new System.Globalization.CultureInfo("es-ES"));
        }

        private async void checar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(userId.Text))
            {
                txtSalid.Text = "Por favor, ingrese un ID válido.";
                return;
            }

            string apiUrl = "http://localhost:8000/check";
            string userIdInput = userId.Text.Trim();

            int idParsed;
            if (!int.TryParse(userIdInput, out idParsed))
            {
                txtSalid.Text = "El ID debe ser un número válido.";
                return;
            }

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    var data = new { empleado_id = idParsed };
                    string json = JsonConvert.SerializeObject(data);

                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    HttpResponseMessage response = await client.PostAsync(apiUrl, content);

                    string responseBody = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        dynamic responseObject = JsonConvert.DeserializeObject(responseBody);
                        string message = responseObject.message;
                        string hora = responseObject.hora;

                        if (!string.IsNullOrEmpty(hora))
                            txtSalid.Text = $"✅ {message}\n📅 Fecha y Hora: {hora}";
                        else
                            txtSalid.Text = $"✅ {message}";
                    }
                    else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        // Empleado no encontrado
                        dynamic error = JsonConvert.DeserializeObject(responseBody);
                        string detail = error.detail;
                        txtSalid.Text = $"❌ {detail}";
                    }
                    else
                    {
                        txtSalid.Text = $"❌ Error {response.StatusCode}: {responseBody}";
                    }
                }
                catch (Exception ex)
                {
                    txtSalid.Text = $"⚠️ Error inesperado: {ex.Message}";
                }
            }
        }


        private void userId_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void userId_Enter(object sender, EventArgs e)
        {
            if (userId.Text == "Ingrese ID")
            {
                userId.Text = "";
                userId.ForeColor = Color.Black;
            }
        }

        private void userId_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(userId.Text))
            {
                userId.Text = "Ingrese ID";
                userId.ForeColor = Color.Gray;
            }
        }

    }
}
