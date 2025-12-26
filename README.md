# 🚗 Araç Bakım ve Yedek Parça Stok Takip Otomasyonu

Bu proje, oto tamir servislerinin ve araç bakım istasyonlarının iş süreçlerini dijitalleştirmek, müşteri takibini kolaylaştırmak ve yedek parça stok yönetimini hatasız yapabilmek amacıyla geliştirilmiş kapsamlı bir masaüstü uygulamasıdır.

## 🎯 Projenin Amacı
Araç bakım ve oto tamir servislerinde yöneticilerin (admin) ve müşterilerin kolay arayüzle işlem yapabilmesini, servis durumunun ve maliyetlerin şeffaf bir şekilde takip edilmesini sağlamaktır.

## 🛠 Kullanılan Teknolojiler
* **Dil:** C# (.NET Framework / Windows Forms)
* **Veritabanı:** MS SQL Server
* **IDE:** Visual Studio

## 🚀 Temel Özellikler

### 1. Müşteri ve Araç Yönetimi
* **Müşteri Kaydı:** Ad, soyad, telefon, e-mail ve adres bilgileri ile detaylı kayıt.
* **Araç Sorgulama:** Plaka girilerek araç ve müşteri bilgilerinin otomatik getirilmesi.
* **Durum Takibi:** Müşteriler araçlarının servis durumunu (İşlemde, Parça Bekleniyor, Tamamlandı) ve tahmini çıkış tarihini görebilir.

### 2. Servis ve Bakım İşlemleri
* **Servis Kaydı:** Araç şikayeti, yapılan işlemler ve işlem durumu girişi.
* **Otomatik Hesaplama:** Kullanılan parçalar seçildiğinde işçilik ve parça dahil toplam tutarın anlık hesaplanması.
* **Servis Güncelleme:** Mevcut servis kayıtlarının düzenlenmesi.

### 3. Gelişmiş Stok Yönetimi
* **Parça Tanımlama:** Stok kodu, parça adı, birim fiyat ve stok adedi girişi.
* **Kritik Stok Uyarısı:** Parça stoğu belirlenen minimum seviyenin altına düştüğünde sistemin otomatik uyarı vermesi.
* **Eksik Parça Yönetimi:** "Eksik Parçayı Sepete Ekle" özelliği ile stoğu biten ürünlerin otomatik sipariş listesine (sepete) atılması.
* **Akıllı Kontrol:** Aynı parça koduna sahip ürün eklenmek istendiğinde sistemin mükerrer kaydı engellemesi.

## 💾 Kurulum ve Veritabanı
Projenin çalışması için SQL Server veritabanının kurulması gerekmektedir.

1.  Repodaki `AracTakip_Full.sql` (veya senin verdiğin isim) dosyasını indirin.
2.  SQL Server Management Studio'yu (SSMS) açın.
3.  Dosyayı sürükleyip bırakın ve **Execute (F5)** tuşuna basın.
4.  Tüm tablolar ve örnek veriler otomatik olarak oluşacaktır.

## 👥 Proje Ekibi
* **Volkan Ekici**


---
*Bu proje Eğitim/Ödev amaçlı geliştirilmiştir.*