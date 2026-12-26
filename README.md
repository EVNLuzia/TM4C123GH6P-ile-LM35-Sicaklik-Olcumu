# Ödev 4 · LM35DZ ile sıcaklık ölçümü

Bu ödevde LM35DZ sensörünün çıkış gerilimini Tiva C kartıyla okuyup sıcaklığa dönüştürdüm. 16×2 LCD’nin üst satırında ham ADC değeri, alt satırında sıcaklık görünüyor. Kart aynı ADC değerini USB üzerinden Windows uygulamasına da gönderiyor.

![Örnek ölçümde LCD, ADC=310 ve LM35: 25.0 C gösteriyor. Windows uygulamasında sıcaklık 25,0 °C olarak görünüyor.](./lcd.gif)

*Animasyonda örnek ADC değerleri kullanıldı. Alttaki şeritte Windows uygulamasının hesapladığı sıcaklık ve kartın gönderdiği seri veri yer alıyor.*

[Kart yazılımı · C](./CCS/main.c) · [Windows uygulaması · C#](./Windows/AnaForm.cs) · [Form tasarımı](./Windows/AnaForm.Designer.cs)

## Ölçüm nasıl yapılıyor?

1. **Örnekleme** — LM35DZ çıkışı PE3/AIN0 girişine bağlı. Kart, ADC0 modülünün 3 numaralı örnekleme dizisini kullanarak 16 örneğin ortalamasını donanımda alıyor.
2. **Gösterim** — Kart, 12 bitlik ADC sonucunu sıcaklığa dönüştürüp iki değeri de yaklaşık saniyede bir LCD’ye yazıyor.
3. **Aktarım** — UART0 üzerinden her ölçüm için tek satır gönderiliyor. Örneğin `ADC=310\r\n` satırındaki son iki bayt CR ve LF. Bağlantı ayarları **9600 baud, 8 veri biti, paritesiz, 1 dur biti**.
4. **Windows** — C# uygulaması 0–4095 aralığındaki ADC değerlerini kabul edip sıcaklığı hesaplıyor. Üç saniyeden uzun süre geçerli veri gelmezse ekrandaki eski değerleri kaldırıp uyarı gösteriyor.

## ADC değeri nasıl sıcaklığa dönüşüyor?

Hesapta 3,3 V referans gerilimi ve [LM35’in 10 mV/°C çıkış ölçeği](https://www.ti.com/lit/ds/symlink/lm35.pdf) kullanılıyor. 12 bit ADC için 4096 seviye var.

```text
Sıcaklık (°C) = ADC × 330 / 4096
```

Örneğin **ADC = 310** için sensör gerilimi yaklaşık 249,8 mV olur. Sonuç bir ondalık basamakla **25,0 °C** olarak gösterilir. Kart ve Windows uygulaması aynı yuvarlama işlemini yapar.

```c
onda = (unsigned int)((3300u * adc + 2048u) / 4096u);
```

Burada `onda`, sıcaklığı derecenin onda biri cinsinden tutar. Bölmeden önce 2048 eklemek, sonucu en yakın tam sayıya yuvarlar.

## Sensör ve LCD bağlantıları

Bağlantıları kartın enerjisi kesikken yap. LM35DZ’nin TO-92 kılıfı için [TI veri sayfasındaki pin çizimini](https://www.ti.com/lit/ds/symlink/lm35.pdf#page=3) kontrol et. Çizim alttan görünümü gösterir. **5 V beslemeyi PE3 girişine bağlama.** PE3’e yalnızca sensörün VOUT çıkışı gider.

| Bileşen | EK-TM4C123GXL bağlantısı |
| --- | --- |
| LM35DZ · pin 1 (+VS) | VBUS (+5 V) |
| LM35DZ · pin 2 (VOUT) | PE3 / AIN0 |
| LM35DZ · pin 3 (GND) | GND |
| LCD RS ve E | Sırasıyla PB0 ve PB1 |
| LCD D4, D5, D6 ve D7 | Sırasıyla PB4, PB5, PB6 ve PB7 |
| LCD R/W | GND |
| UART0 RX ve TX | PA0 ve PA1, DEBUG USB sanal seri portu |

Kart üzerindeki pinlerin konumları için [Tiva C LaunchPad kılavuzuna](https://www.ti.com/lit/ug/spmu296/spmu296.pdf) bakabilirsin. LCD’nin besleme ve kontrast bağlantılarını modülün teknik özelliklerine göre yap.

## Çalıştırma

### Kart yazılımı

1. Projeyi Türkçe karakter içermeyen bir dizine çıkar. Code Composer Studio 12.8’de **Project → Import CCS Projects** menüsünden [CCS](./CCS) klasörünü seç.
2. Projede TivaWare dizini `C:\ti\TivaWare_C_Series-2.2.0.295` olarak ayarlı. Kurulum dizinin farklıysa başlık dosyalarının ve `driverlib.lib` kütüphanesinin yollarını güncelle.
3. **Build Project** ile derle. Kartı DEBUG USB üzerinden bağla. **Debug** ile yükleyip **F8** ile çalıştır.

### Windows uygulaması

1. SharpDevelop veya Visual Studio’da [SeriSaatSicaklik.sln](./Windows/SeriSaatSicaklik.sln) dosyasını aç. Uygulama .NET Framework 4.0 ve x86 hedefler.
2. Aynı COM portunu kullanan başka bir terminal varsa kapat. Uygulamayı **F5** ile çalıştır.
3. **Seri port** listesinden kartın sanal COM portunu seçip **Bağlan** düğmesine bas. LCD ve uygulamadaki ham ADC değerleri aynı olduğunda sıcaklık değerlerini karşılaştır.

**Derleme kontrolü** — Kart yazılımı TI ARM 20.2.7.LTS ve TivaWare 2.2.0.295 ile, Windows uygulaması .NET Framework 4.0 başvuru dosyalarıyla derlendi. Bu sürüm fiziksel kart ve sensörle test edilmedi.

---

[EVNLuzia](https://github.com/EVNLuzia) · [Ödev 1 – Kayan yazı](https://github.com/EVNLuzia/TM4C123GH6P-ile-LCD-ye-yazma) · [Ödev 2 – Dijital saat](https://github.com/EVNLuzia/TM4C123GH6P-ile-Dijital-Saat) · [Ödev 3 – SeriSaat](https://github.com/EVNLuzia/TM4C123GH6P-ile-Seri-Saat)
