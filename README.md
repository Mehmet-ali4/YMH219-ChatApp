# YMH219-ChatApp

Nesne Tabanlı Programlama (YMH 219) dersi için temel bir **istemci-sunucu sohbet uygulaması**. Aynı bilgisayarda veya aynı yerel ağda çalışan bir sunucu ile birden fazla istemci, satır tabanlı TCP protokolü üzerinden mesajlaşır.

## Kullanılan teknoloji / NuGet paketleri

- Visual Studio, C#, Windows Forms
- Hedef çerçeve: **.NET 8.0** (`net8.0` / `net8.0-windows`)
- Ağ: `System.Net.Sockets` (`TcpListener`, `TcpClient`), `NetworkStream`, `StreamReader` / `StreamWriter`, `async` / `await`
- **Harici NuGet paketi yok.**

## Kurulum ve çalıştırma adımları

### 1. Projeyi derleme

1. Depoyu klonlayın veya ZIP olarak indirip klasöre çıkartın.
2. Çözümü aşağıdaki yollardan biriyle derleyin:
   - **Terminal / PowerShell ile:** Proje kök klasöründe (`YMH219-ChatApp`) şu komutu çalıştırın:
     ```powershell
     dotnet build ChatApp.sln
     ```
   - **Visual Studio ile:** `ChatApp.sln` dosyasını açın ve üst menüden **Build → Build Solution** (`Ctrl+Shift+B`) seçeneğine tıklayın.

### 2. Uygulamaları başlatma (1 Sunucu + Çoklu İstemci)

Sohbet odasını denemek için **1 adet Sunucu** ve **en az 2 adet İstemci** penceresi açık olmalıdır. Size uygun yöntemi seçebilirsiniz:

**Yöntem A — PowerShell ile hızlı başlatma (Önerilen)**

Proje kök dizininde PowerShell açarak derlenmiş sunucuyu ve iki istemci penceresini tek seferde başlatabilirsiniz:

```powershell
Start-Process .\ChatApp.Server\bin\Debug\net8.0-windows\ChatApp.Server.exe
Start-Process .\ChatApp.Client\bin\Debug\net8.0-windows\ChatApp.Client.exe
Start-Process .\ChatApp.Client\bin\Debug\net8.0-windows\ChatApp.Client.exe
```

*(Alternatif olarak ayrı terminal pencerelerinde `dotnet run --project ChatApp.Server` ve `dotnet run --project ChatApp.Client` komutlarını da çalıştırabilirsiniz.)*

**Yöntem B — Visual Studio (Multiple startup projects)**

1. **Solution Explorer** panelinde çözüme (`Solution 'ChatApp'`) sağ tıklayın → **Configure Startup Projects...** (veya **Properties**).
2. **Multiple startup projects** seçeneğini işaretleyin.
3. `ChatApp.Server` ve `ChatApp.Client` projelerinin **Action** sütununu **Start** olarak ayarlayıp **OK** deyin ve projeyi başlatın (`F5` veya `Ctrl+F5`).
4. İkinci istemci penceresini açmak için **Solution Explorer**'da `ChatApp.Client` projesine sağ tıklayıp **Debug → Start New Instance** seçin veya `ChatApp.Client\bin\Debug\net8.0-windows\ChatApp.Client.exe` dosyasını çalıştırın.

**Yöntem C — Derleme çıktısındaki `.exe` dosyalarını doğrudan açma**

Çözümü derledikten sonra dosya gezgininden doğrudan çalıştırabilirsiniz:

1. **Sunucu:** `ChatApp.Server\bin\Debug\net8.0-windows\ChatApp.Server.exe`
2. **İstemci:** `ChatApp.Client\bin\Debug\net8.0-windows\ChatApp.Client.exe` *(birden fazla kopya açılabilir)*

### 3. Bağlanma ve mesajlaşma

1. **Sunucuyu aktif edin:** Açılan **Sohbet Sunucusu** penceresinde port değerinin **5000** olduğunu kontrol edip **Sunucuyu Başlat** düğmesine tıklayın. Durum etiketi **● Çalışıyor** olmalıdır.
2. **İstemcileri bağlayın:** Açılan her **Sohbet İstemcisi** penceresinde farklı bir **Kullanıcı Adı** (ör. `Ali` ve `Ayse`) yazıp **Bağlan** düğmesine basın. Durum etiketi **● Bağlı** olduğunda sohbete hazırsınız.
3. **Mesaj gönderin:** Mesaj kutusuna metni yazıp **Gönder** düğmesine tıklayın veya `Enter` tuşuna basın. Odadan ayrılmak için **Bağlantıyı Kes** düğmesini kullanabilirsiniz.

### Aynı PC ve yerel ağ

- **Aynı bilgisayar:** İstemcideki **Sunucu IP** alanı **127.0.0.1** (varsayılan) olarak kalabilir.
- **Aynı yerel ağ (LAN):** Sunucunun çalıştığı bilgisayarın IPv4 adresini öğrenin:
  - PowerShell / Komut İstemi'nde `ipconfig` komutunu çalıştırın.
  - Aktif ağ bağdaştırıcısındaki **IPv4 Address** değerini (ör. `192.168.1.20`) istemcinin **Sunucu IP** kutusuna yazın.
  - Port numarası sunucu ile aynı olmalıdır (varsayılan **5000**).

### Windows Güvenlik Duvarı

Başka bir bilgisayardan bağlanırken Windows Güvenlik Duvarı, `ChatApp.Server` için ağ erişim izni sorabilir. Yerel ağ testi için **Özel ağlar (Private networks)** seçeneğine izin verin. İnternet üzerinden kullanım bu ödevin kapsamında değildir.

## Uygulamanın temel özellikleri

- Kullanıcı adı ile bağlanma (boş olamaz, en fazla 20 karakter, `|` içeremez, aynı anda tekrar kullanılamaz)
- Çoklu istemci: herkesin mesajı diğerlerine iletilir
- Zaman damgalı mesajlar (`[14:32:10] Ali: Merhaba`)
- İstemci: **Bağlan**, **Gönder**, **Bağlantıyı Kes**
- Sunucu: bağlı kullanıcı listesi (ad, IP:port, bağlanma saati) ve olay günlüğü
- Bağlantı hataları uygulamayı kapatmaz; kullanıcıya bildirilir
- Katılma / ayrılma için sistem mesajları

## Protokol özeti

Satır tabanlı, UTF-8 metin. Her satır:

`TYPE|SENDER|TEXT`

`TEXT` içinde `|` olabilir; ayrıştırma `Split('|', 3)` ile yapılır.

| Tür | Anlam |
| --- | --- |
| `Join` | İstemci bağlanırken kullanıcı adını bildirir |
| `Ok` | Sunucu bağlantıyı kabul etti |
| `Error` | Red (ör. kullanıcı adı kullanımda) |
| `Message` | Sohbet mesajı (gönderen hariç herkese) |
| `System` | Katılma / ayrılma / sunucu kapatıldı |
| `Leave` | İstemci bilinçli olarak ayrılıyor |

Varsayılan port: **5000**.

## Ekran görüntüleri

### Sunucu arayüzü
![Sunucu arayüzü](docs/screenshots/server.png)

### İstemci arayüzü
![İstemci arayüzü](docs/screenshots/client.png)

### Çoklu istemci bağlantısı ve anlık mesajlaşma
![Çoklu istemci ve sunucu mesajlaşma](docs/screenshots/multi-client.jpg)

## Bilinen sınırlamalar / geliştirme notları

- Mesajlar şifrelenmez; kimlik doğrulama yoktur.
- İnternet üzerinden (NAT/firewall) kullanım için tasarlanmamıştır; ders amaçlı yerel ağ / aynı PC içindir.
- Özel mesaj ve mesaj geçmişi dosyası yoktur (föydeki isteğe bağlılardan yalnızca ortak oda yayınlanmıştır).
- Bağlantı koptuğunda mesajlar sunucuda saklanmaz.

## Öğrenci bilgisi

- Ad Soyad: **Mehmet Ali KIRAÇÇAKALI**
- Öğrenci No: **250541069**
