# 📬 Postane – E-posta Yönetim Sistemi

**Postane**, ASP.NET Core MVC ve .NET 9 kullanılarak geliştirilmiş web tabanlı bir e-posta yönetim uygulamasıdır.

Projenin amacı; kullanıcıların e-posta işlemlerini yönetebileceği, mesajlarını düzenleyebileceği, bildirimlerini takip edebileceği ve hesap ayarlarını kişiselleştirebileceği modern bir uygulama geliştirmektir.

Bu proje, backend geliştirme becerilerimi geliştirmek ve gerçek dünya yazılım geliştirme süreçlerinde kullanılan teknolojileri uygulamalı olarak öğrenmek amacıyla hazırlanmıştır.

---

## 📸 Proje Görselleri

### Gelen Kutusu ve Mesaj Yönetimi

<img width="100%" src="https://github.com/user-attachments/assets/2c091e0e-aedc-436d-b7e1-9407834be3dd" alt="Postane gelen kutusu ekranı" />

### Uygulama Arayüzü

<img width="100%" src="https://github.com/user-attachments/assets/bf662348-741d-4b1f-b235-a6664be67a24" alt="Postane uygulama arayüzü" />

<img width="100%" src="https://github.com/user-attachments/assets/043d6d19-3c6d-4a91-b0b1-882ba066554e" alt="Postane mesaj yönetimi ekranı" />

<img width="100%" src="https://github.com/user-attachments/assets/978fba12-881e-406f-ac5f-48ae1f0f193f" alt="Postane uygulama ekranı" />

### Kullanıcı İşlemleri

<img width="100%" src="https://github.com/user-attachments/assets/a5e2c01e-a045-4c99-89d3-038bb3376c18" alt="Postane kullanıcı işlemleri" />

### Diğer Uygulama Ekranları

<img width="100%" src="https://github.com/user-attachments/assets/190f49b7-692b-4326-9fc2-368fad974340" alt="Postane uygulama ekranı" />

---

## ✨ Proje Özellikleri

### 🔐 1. Kullanıcı ve Hesap Yönetimi

- Kullanıcı kayıt ve giriş sistemi
- Güvenli oturum kapatma
- ASP.NET Core Identity entegrasyonu
- Şifre güvenlik politikaları
- Benzersiz e-posta kontrolü
- E-posta doğrulama sistemi
- Süreli doğrulama kodları
- Şifremi unuttum özelliği
- Güvenlik tokenları ile şifre sıfırlama
- Kullanıcı profil yönetimi

### 📥 2. E-posta ve Mesaj Yönetimi

- Gelen kutusu
- Gönderilen mesajlar
- Taslaklar
- Yıldızlı mesajlar
- Çöp kutusu
- Mesaj detaylarını görüntüleme
- Okundu / okunmadı takibi
- Gönderen ve alıcı bilgileri
- Mesaj konusu ve içeriği
- Mesaj tarihinin takibi
- Mesajların yönetilmesi ve düzenlenmesi

### 🗂️ 3. Kategoriler ve Mesaj Organizasyonu

- Mesajları kategorilere ayırma
- Kategori tabanlı mesaj organizasyonu
- Kategoriler üzerinden mesajlara erişim
- Mesajları daha kolay bulma ve yönetme

### 🔔 4. Bildirim Sistemi

- Gönderilen ve alınan e-postalar için bildirimler
- Bildirim başlığı ve açıklaması
- Bildirim oluşturulma tarihi
- Okundu / okunmadı bildirim durumu
- Okunmamış bildirim sayısı
- Tüm bildirimleri okundu olarak işaretleme

### 👥 5. Kişiler ve Profil

- Kişiler bölümü
- Kullanıcı profil ekranı
- Kişisel hesap bilgileri

### ⚙️ 6. Kullanıcı Ayarları

- Açık tema
- Koyu tema
- Kullanıcıya özel tema tercihi
- Bildirim tercihleri
- Kişiselleştirilebilir uygulama ayarları

### 🎨 7. Kullanıcı Arayüzü

- Modern e-posta uygulaması tasarımı
- Yan menü navigasyonu
- Düzenli mesaj ekranları
- Açık ve koyu tema desteği
- Kullanıcı dostu arayüz

---

## 🛠️ Kullanılan Teknolojiler

| Teknoloji | Kullanım Amacı |
|---|---|
| C# | Ana programlama dili |
| .NET 9 | Geliştirme platformu |
| ASP.NET Core MVC | Web uygulaması mimarisi |
| Entity Framework Core | Veritabanı işlemleri ve ORM |
| Microsoft SQL Server | İlişkisel veritabanı |
| ASP.NET Core Identity | Kullanıcı ve kimlik yönetimi |
| MailKit | SMTP üzerinden e-posta iletişimi |
| MimeKit | E-posta mesajlarının oluşturulması |
| Bootstrap | Arayüz bileşenleri |
| HTML5 | Sayfa yapısı |
| CSS3 | Tasarım ve stillendirme |
| JavaScript | İstemci tarafı etkileşimleri |

---

## 🏗️ Proje Mimarisi

Proje, **Model-View-Controller (MVC)** mimari yapısı kullanılarak geliştirilmiştir.

### Temel Bileşenler

- **Controllers:** HTTP isteklerini ve uygulama işlemlerini yönetir.
- **Entities:** Veritabanında kullanılan varlıkları temsil eder.
- **ViewModels:** Controller ve View arasındaki veri aktarımını ve doğrulamayı sağlar.
- **Context:** Entity Framework Core aracılığıyla veritabanı işlemlerini yönetir.
- **Views:** Razor kullanılarak kullanıcı arayüzünü oluşturur.
- **wwwroot:** CSS, JavaScript ve görsel gibi statik dosyaları barındırır.

---

## 🔒 Güvenlik

Projede kullanılan güvenlik mekanizmalarından bazıları:

- ASP.NET Core Identity
- Şifrelerin güvenli şekilde saklanması
- Şifre doğrulama politikaları
- Benzersiz e-posta kontrolü
- E-posta doğrulama
- Süreli doğrulama kodları
- Identity tarafından oluşturulan şifre sıfırlama tokenları
- İlgili POST işlemlerinde CSRF koruması
- Kimlik doğrulama gerektiren alanların korunması

**Güvenlik notu:** SMTP bilgileri ve veritabanı bağlantı bilgileri gibi hassas veriler herkese açık GitHub depolarında paylaşılmamalıdır.

---

## 👨‍💻 Geliştirici

Bu proje, C#, ASP.NET Core MVC, .NET ve backend web geliştirme alanlarında kendimi geliştirmek amacıyla tarafımdan hazırlanmıştır.

