namespace SeriSaatSicaklik
{
    public partial class AnaForm
    {
        private System.ComponentModel.IContainer components;
        private System.IO.Ports.SerialPort seri;
        private System.Windows.Forms.Timer okuma;
        private System.Windows.Forms.Label portEtiketi;
        private System.Windows.Forms.ComboBox portSecimi;
        private System.Windows.Forms.Button baglan;
        private System.Windows.Forms.Label adcEtiketi;
        private System.Windows.Forms.Label adcDegeri;
        private System.Windows.Forms.Label sicaklikEtiketi;
        private System.Windows.Forms.Label sicaklikDegeri;
        private System.Windows.Forms.Label durum;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.seri = new System.IO.Ports.SerialPort(this.components);
            this.okuma = new System.Windows.Forms.Timer(this.components);
            this.portEtiketi = new System.Windows.Forms.Label();
            this.portSecimi = new System.Windows.Forms.ComboBox();
            this.baglan = new System.Windows.Forms.Button();
            this.adcEtiketi = new System.Windows.Forms.Label();
            this.adcDegeri = new System.Windows.Forms.Label();
            this.sicaklikEtiketi = new System.Windows.Forms.Label();
            this.sicaklikDegeri = new System.Windows.Forms.Label();
            this.durum = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.seri.BaudRate = 9600;
            this.okuma.Interval = 150;
            this.okuma.Tick += new System.EventHandler(this.OlcumleriOku);
            this.portSecimi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.portSecimi.DropDown += new System.EventHandler(this.PortListesiAcildi);
            this.baglan.Click += new System.EventHandler(this.BaglantiTiklandi);
            this.portEtiketi.Name = "portEtiketi";
            this.portEtiketi.Location = new System.Drawing.Point(16, 20);
            this.portEtiketi.Size = new System.Drawing.Size(100, 23);
            this.portEtiketi.Text = "Seri port";
            this.Controls.Add(this.portEtiketi);
            this.portSecimi.Name = "portSecimi";
            this.portSecimi.Location = new System.Drawing.Point(135, 16);
            this.portSecimi.Size = new System.Drawing.Size(120, 25);
            this.Controls.Add(this.portSecimi);
            this.baglan.Name = "baglan";
            this.baglan.Location = new System.Drawing.Point(265, 15);
            this.baglan.Size = new System.Drawing.Size(115, 28);
            this.baglan.Text = "Bağlan";
            this.Controls.Add(this.baglan);
            this.adcEtiketi.Name = "adcEtiketi";
            this.adcEtiketi.Location = new System.Drawing.Point(16, 66);
            this.adcEtiketi.Size = new System.Drawing.Size(150, 24);
            this.adcEtiketi.Text = "Ham ADC (0–4095)";
            this.Controls.Add(this.adcEtiketi);
            this.adcDegeri.Name = "adcDegeri";
            this.adcDegeri.Location = new System.Drawing.Point(180, 63);
            this.adcDegeri.Size = new System.Drawing.Size(180, 32);
            this.adcDegeri.Text = "—";
            this.adcDegeri.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.Controls.Add(this.adcDegeri);
            this.sicaklikEtiketi.Name = "sicaklikEtiketi";
            this.sicaklikEtiketi.Location = new System.Drawing.Point(16, 106);
            this.sicaklikEtiketi.Size = new System.Drawing.Size(160, 24);
            this.sicaklikEtiketi.Text = "LM35DZ sıcaklığı";
            this.Controls.Add(this.sicaklikEtiketi);
            this.sicaklikDegeri.Name = "sicaklikDegeri";
            this.sicaklikDegeri.Location = new System.Drawing.Point(180, 103);
            this.sicaklikDegeri.Size = new System.Drawing.Size(190, 32);
            this.sicaklikDegeri.Text = "—";
            this.sicaklikDegeri.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.Controls.Add(this.sicaklikDegeri);
            this.durum.Name = "durum";
            this.durum.Location = new System.Drawing.Point(16, 155);
            this.durum.Size = new System.Drawing.Size(368, 42);
            this.durum.Text = "Ölçümleri görmek için karta bağlan.";
            this.Controls.Add(this.durum);
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 205);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Text = "SeriSaatSıcaklık";
            this.ResumeLayout(false);
        }
    }
}
