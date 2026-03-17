using System;
using System.Drawing;
using System.IO.Ports;
using System.Windows.Forms;
using System.Globalization;
using CefSharp;
using CefSharp.WinForms;
using Microsoft.VisualBasic.Logging;

namespace Pe_portSeries
{
    // le relancer une deuxieme fois pour voir le resultat de la carte, si il n'apparait pas la premiere fois
    public partial class Form1 : Form
    {
        private SerialPort portToRead;
        public ChromiumWebBrowser browser;

        // Variables pour éviter le clignotement de la carte
        private double lastLat = 0;
        private double lastLon = 0;
        

        public Form1()
        {
            InitializeComponent();
            InitCefSharp();
            ListerPorts();
        }

        private void InitCefSharp()
        {
            CefSettings settings = new CefSettings();
            if (Cef.IsInitialized == false)
            {
                Cef.Initialize(settings);
            }
        }

        private void ListerPorts()
        {
            cbPorts.Items.Clear();
            string[] ports = SerialPort.GetPortNames();
            cbPorts.Items.AddRange(ports);
            if (cbPorts.Items.Count > 0) cbPorts.SelectedIndex = 0;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbPorts.SelectedItem == null) return;

                // Fermer le port s'il était déjà ouvert
                if (portToRead != null && portToRead.IsOpen) portToRead.Close();

                portToRead = new SerialPort(cbPorts.SelectedItem.ToString(), 9600, Parity.None, 8, StopBits.One);
                portToRead.DataReceived += DataReceivedHandler;
                portToRead.Open();

                if (browser == null)
                {
                    // URL initiale par défaut (Paris)
                    browser = new ChromiumWebBrowser("https://www.google.com/maps");

                    panelBrowser.Width = 800;
                    browser.Width = 800;
                    panelBrowser.Controls.Add(browser);
                    browser.Dock = DockStyle.Fill;
                }

                btnStart.BackColor = Color.Green;
                btnStart.Text = "Connecté";
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERREUR : " + ex.Message);
            }
        }

        private void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string data = portToRead.ReadLine();

                // On utilise Invoke pour toucher à l'UI (TextBox et Browser)
                this.BeginInvoke(new MethodInvoker(delegate
                {
                    if (!string.IsNullOrWhiteSpace(data))
                    {
                        txtReception.AppendText(data + Environment.NewLine);
                        AnalyseTrameGps(data);
                    }
                }));
            }
            catch { /* Fermeture sécurisée */ }
        }

        private void AnalyseTrameGps(string trame)
        {
            if (trame.Contains("$GPGGA"))
            {
                string[] parts = trame.Split(',');

                // Vérification pour GPGGA : 
                // L'index 6 est le "Fix Quality" (doit être différent de 0)
                if (parts.Length > 6 && parts[6] != "0")
                {
                    try
                    {
                        // Index 2 = Latitude, Index 3 = N/S
                        // Index 4 = Longitude, Index 5 = E/W
                        double latitude = ConvertNmeaToDecimal(parts[2], parts[3]);
                        double longitude = ConvertNmeaToDecimal(parts[4], parts[5]);

                        if (Math.Abs(latitude - lastLat) > 0.0001 || Math.Abs(longitude - lastLon) > 0.0001)
                        {
                            lastLat = latitude;
                            lastLon = longitude;

                            string latStr = latitude.ToString(CultureInfo.InvariantCulture);
                            string lonStr = longitude.ToString(CultureInfo.InvariantCulture);

                           
                            string url = $"https://www.google.com/maps/search/?api=1&query={latStr},{lonStr}";
                            browser.Load(url);

                           
                            System.Diagnostics.Debug.WriteLine($"Map actualisée : {latStr}, {lonStr}");
                        }
                    }
                    catch { /* Erreur de parsing */ }
                }
            }
        }

        private double ConvertNmeaToDecimal(string latLon, string direction)
        {
            if (string.IsNullOrEmpty(latLon) || latLon.Length < 4) return 0;

            int degreeLength = (direction == "N" || direction == "S") ? 2 : 3;

            string degStr = latLon.Substring(0, degreeLength);
            string minStr = latLon.Substring(degreeLength);

            double degrees = double.Parse(degStr, CultureInfo.InvariantCulture);
            double minutes = double.Parse(minStr, CultureInfo.InvariantCulture);
            double decimalDegrees = degrees + (minutes / 60.0);

            if (direction == "S" || direction == "W")
                decimalDegrees *= -1;

            return decimalDegrees;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (portToRead != null && portToRead.IsOpen)
                portToRead.Close();

            Cef.Shutdown();
            base.OnFormClosing(e);
        }
    }
}