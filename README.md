C# Signature-Based Antivirus Scanner
Bu proje, C# ve WPF kullanılarak geliştirilmiş, dosya tabanlı zararlı yazılım tespiti yapabilen temel bir antivirüs tarama motorudur. Uygulama, dosyaların benzersiz SHA256 "parmak izlerini" (hash) analiz ederek bilinen tehditlerle karşılaştırır.

✨ Özellikler
Hash Tabanlı Tespit: SHA256 algoritması kullanarak yüksek doğrulukta dosya kimliği doğrulama.

Asenkron Tarama Motoru: Task-based yapısı sayesinde binlerce dosyayı tararken kullanıcı arayüzü (UI) donmaz.

Görsel İlerleme Takibi: Tarama sürecini anlık gösteren ProgressBar ve durum bildirimleri.

Geniş Kapsamlı Tarama: Seçilen klasör ve tüm alt klasörleri (SearchOption.AllDirectories) tarayabilme yeteneği.

Modern WPF Arayüzü: Sade, anlaşılır ve kullanıcı dostu tasarım.

⚙️ Çalışma Mantığı
Uygulama, klasik bir antivirüsün en temel bileşeni olan "İmza Tabanlı Tarama" (Signature Scanning) yöntemini kullanır:

Klasör Seçimi: Kullanıcı taramak istediği dizini seçer.

Dosya Listeleme: Seçilen dizindeki tüm dosyalar indekslenir.

Hash Hesaplama: Her bir dosyanın SHA256 özeti çıkarılır.

Karşılaştırma: Hesaplanan hash, yerel zararlı yazılım veritabanındaki (_virusDatabase) kayıtlarla eşleştirilir.

Raporlama: Eşleşme durumunda kullanıcıya "TEHDİT" uyarısı verilir.

🛠️ Kurulum ve Gereksinimler
Visual Studio 2022

.NET 8.0 SDK

Windows Forms Desteği: Klasör seçici (FolderBrowserDialog) için proje ayarlarından UseWindowsForms etkinleştirilmelidir.

NuGet Paketleri:
Projenin çalışması için standart .NET kütüphaneleri yeterlidir:

System.Security.Cryptography

System.IO

🚀 Kullanım
Uygulamayı çalıştırın.

"Klasör Seç ve Tara" butonuna basın.

Taramak istediğiniz klasörü seçin.

Sonuçları alt paneldeki "Tarama Günlüğü" kısmından takip edin.

🧪 Test Etme (EICAR)
Uygulamanın çalıştığını test etmek için içine hiçbir karakter yazılmamış (boş) bir .txt dosyası oluşturup taratabilirsiniz. Kod içerisindeki örnek veritabanı, boş dosya hash'ini varsayılan olarak "tehdit" olarak algılayacak şekilde ayarlanmıştır.

⚠️ Feragatname (Disclaimer)
Bu yazılım eğitim amaçlı geliştirilmiştir. Gerçek zamanlı koruma (Real-time protection) veya sezgisel analiz (Heuristic analysis) özelliklerini içermez. Tam kapsamlı sistem güvenliği için profesyonel antivirüs yazılımlarının yerini tutmaz.

📝 Lisans
Bu proje MIT lisansı altında sunulmaktadır.
![Uygulama Ekran Görüntüsü](<img width="1282" height="851" alt="image" src="https://github.com/user-attachments/assets/5651a87b-ef43-4730-9e78-4edc5aed096d" />)
