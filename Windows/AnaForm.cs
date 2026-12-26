using System;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using System.Windows.Forms;

namespace SeriSaatSicaklik
{
    public partial class AnaForm : Form
    {
        private string bekleyen = "";
        private DateTime sonOlcum;

        public AnaForm()
        {
            InitializeComponent();
            PortlariListele();
        }

        private void PortlariListele()
        {
            string secim = portSecimi.Text;
            string[] portlar = SerialPort.GetPortNames();
            Array.Sort(portlar);
            portSecimi.Items.Clear();
            portSecimi.Items.AddRange(portlar);
            if (portSecimi.Items.Contains(secim))
                portSecimi.SelectedItem = secim;
            else if (portlar.Length > 0)
                portSecimi.SelectedIndex = 0;
        }

        private void PortListesiAcildi(object sender, EventArgs e)
        {
            PortlariListele();
        }

        private void BaglantiTiklandi(object sender, EventArgs e)
        {
            if (okuma.Enabled) {
                BaglantiyiKapat("Bağlantı kapatıldı.");
                return;
            }
            if (portSecimi.SelectedItem == null) {
                durum.Text = "Kartı bağla ve seri portu seç.";
                return;
            }
            try {
                seri.PortName = portSecimi.Text;
                seri.Open();
                bekleyen = "";
                sonOlcum = DateTime.UtcNow;
                adcDegeri.Text = sicaklikDegeri.Text = "—";
                portSecimi.Enabled = false;
                baglan.Text = "Bağlantıyı kes";
                durum.Text = "Karttan ölçüm bekleniyor.";
                okuma.Start();
            } catch (Exception hata) {
                if (!(hata is IOException || hata is UnauthorizedAccessException ||
                      hata is InvalidOperationException || hata is ArgumentException)) throw;
                BaglantiyiKapat(hata.Message);
            }
        }

        private void BaglantiyiKapat(string ileti)
        {
            okuma.Stop();
            try {
                if (seri.IsOpen) seri.Close();
            } catch (IOException hata) {
                ileti = hata.Message;
            }
            portSecimi.Enabled = true;
            baglan.Text = "Bağlan";
            adcDegeri.Text = sicaklikDegeri.Text = "—";
            durum.Text = ileti;
        }

        private void OlcumleriOku(object sender, EventArgs e)
        {
            string gelen;
            try {
                gelen = seri.ReadExisting();
            } catch (Exception hata) {
                if (!(hata is IOException || hata is InvalidOperationException ||
                      hata is UnauthorizedAccessException)) throw;
                BaglantiyiKapat(hata.Message);
                return;
            }
            string[] satirlar = (bekleyen + gelen).Split('\n');
            bekleyen = satirlar[satirlar.Length - 1];
            if (bekleyen.Length > 32) bekleyen = "";
            for (int i = 0; i < satirlar.Length - 1; ++i) {
                string satir = satirlar[i].TrimEnd('\r');
                int adc;
                if (!satir.StartsWith("ADC=", StringComparison.Ordinal) ||
                    !int.TryParse(satir.Substring(4), NumberStyles.None,
                                  CultureInfo.InvariantCulture, out adc) || adc > 4095)
                    continue;
                int onda = (3300 * adc + 2048) / 4096;
                adcDegeri.Text = adc.ToString();
                sicaklikDegeri.Text = (onda / 10m).ToString("0.0") + " °C";
                sonOlcum = DateTime.UtcNow;
                durum.Text = "Son ölçüm " + DateTime.Now.ToString("HH:mm:ss");
            }
            if ((DateTime.UtcNow - sonOlcum).TotalSeconds > 3) {
                adcDegeri.Text = sicaklikDegeri.Text = "—";
                durum.Text = "Ölçüm gelmiyor. Kartı ve portu kontrol et.";
            }
        }
    }
}
