# Bus Ticket Sales and Reservation System

C# Windows Forms kullanılarak geliştirilmiş bir otobüs bileti satış ve sefer yönetim otomasyonudur. Sistem kullanıcı ve admin olmak üzere iki farklı panelden oluşmaktadır.

---

## Özellikler

### Kullanıcı Paneli
- Üye olma ve giriş yapma
- Sefer arama (saat ve rota seçimi)
- Uygun seferleri görüntüleme
- Koltuk seçerek bilet satın alma
- Koltuk doluluk durumunu görüntüleme

### Koltuk Kuralları
- Kadın ve erkek yolcuların yan yana oturması belirli kurallara göre kontrol edilir
- Tek başına oturan yolcular için karşı cinsin yan koltuğu otomatik olarak kısıtlanır
- Koltuk seçimi sırasında çakışma engelleme sistemi bulunur

### Admin Paneli
- Sefer ekleme ve düzenleme
- Sefer saatlerini belirleme
- Bilet ücretlerini tanımlama
- Sistem üzerinden sefer yönetimi

---

## Kullanılan Teknolojiler

- C#
- Windows Forms (WinForms)
- .NET Framework
- SQL Server
- Entity Framework / ADO.NET

---

## Sistem Mantığı

Sistem, kullanıcıların seçtiği rota ve saate göre aktif seferleri listeler. Kullanıcı koltuk seçimi yaptığında sistem koltuk uygunluğunu kontrol eder ve kurallara göre rezervasyon işlemini gerçekleştirir. Admin paneli üzerinden tüm sefer ve fiyat yönetimi yapılır.

---

## Geliştirici

Simay Gür
