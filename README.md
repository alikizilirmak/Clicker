# Clicker

Ekranın otomatik kapanmasını engellemek için kullanılabilecek basit bir Windows masaüstü uygulaması.

İmleci istediğiniz noktaya götürün, **F6** tuşuna basın. Uygulama, fareyi hareket ettirmeden imlecin o anki konumuna sol tık atar. Varsayılan aralık **5 saniyedir**. F6’ya yeniden basınca tıklama durur.

## Kullanım

1. `Clicker.exe` dosyasını çalıştırın.
2. Aralık kutusuna saniye cinsinden süreyi yazın. Varsayılan 5’tir. Sıfır ve negatif değerler kabul edilmez.
3. Fareyi tıklanacak noktaya götürün.
4. **F6** ile başlatın. Penceredeki durum **Çalışıyor** olur.
5. Durdurmak için tekrar **F6** kullanın. Durum **Durdu** olur.

Penceredeki **Başlat** / **Durdur** düğmesi ve tepsi menüsü de aynı işi görür. Pencereyi kapatmak uygulamayı tepsiye küçültür; çıkmak için tepsi menüsünden **Çıkış** seçin.

Çalışırken uygulama Windows’tan ekranın ve uykunun açık kalmasını da ister; asıl etkileşim yine imleç konumundaki sol tıklamadır.

## Gereksinimler

- Windows 10 veya Windows 11
- Kaynaktan derlemek için [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Yalnızca yayımlanmış kendi kendine yeten `.exe` kullanıyorsanız ayrıca .NET kurulumu gerekmez

## Windows’ta derleme ve çalıştırma

Depoyu klonlayın, ardından PowerShell veya Komut İstemi’nde:

```powershell
git clone https://github.com/alikizilirmak/Clicker.git
cd Clicker
dotnet test
dotnet run --project src/Clicker.App
```

Tek dosyalık bir `.exe` üretmek için:

```powershell
dotnet publish src/Clicker.App -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

Çıktı:

`src/Clicker.App/bin/Release/net8.0-windows/win-x64/publish/Clicker.exe`

.NET 8 yüklü bir bilgisayarda daha küçük, çerçeveye bağlı çıktı:

```powershell
dotnet publish src/Clicker.App -c Release -r win-x64 --self-contained false
```

## Notlar

- Kısayol geneldir; Clicker odakta olmasa da F6 çalışır.
- Tıklama `SendInput` ile gönderilir. Yönetici olarak çalışan pencerelere tıklamak için Clicker’ı da yönetici olarak çalıştırmanız gerekebilir.
- F6 başka bir uygulamada kayıtlıysa uygulama uyarı verir; başlat/durdur düğmesi yine kullanılabilir.
