# Kişisel Takip Modülü

## Proje Hakkında

Kişisel Takip Modülü, staj sürecinde bir şirket ortamında geliştirilen masaüstü tabanlı bir takip uygulamasıdır. Uygulama; kişisel bilgilerin, harcamaların ve görevlerin tek bir sistem üzerinden yönetilmesini ve takip edilmesini amaçlamaktadır.

Proje **C#** programlama dili ve **Microsoft SQL Server (MSSQL)** kullanılarak geliştirilmiştir. Kullanıcı, giriş ekranı üzerinden sisteme giriş yaptıktan sonra ana menü üzerinden uygulamanın farklı modüllerine erişebilmektedir.

> **KVKK Notu:** Proje staj sürecinde çalışılan şirket ortamında geliştirilmiştir. KVKK ve veri gizliliği gereklilikleri nedeniyle GitHub üzerinde paylaşılan sürümde bazı kişi ve veriler kişisel/örnek veriler kullanılarak uyarlanmıştır.

## Kullanılan Teknolojiler

* C#
* .NET
* Windows Forms
* Microsoft SQL Server (MSSQL)

## Uygulama Yapısı

Uygulama giriş ekranı ile başlamaktadır. Başarılı giriş sonrasında kullanıcı ana menüye yönlendirilir.

Ana menüde dört temel modül bulunmaktadır:

1. Kişisel Bilgi Modülü
2. Harcama Takip Modülü
3. Görev Takip Modülü
4. Raporlama

Her modül, ilgili işlemlerin gerçekleştirilebilmesi için ayrı ekranlar üzerinden tasarlanmıştır.

---

## 1. Kişisel Bilgi Modülü

Bu modül, kişilere ait temel iletişim bilgilerinin yönetilmesini sağlar.

Kişiler için aşağıdaki bilgiler tutulmaktadır:

* Ad
* Soyad
* Telefon
* E-posta

Modül içerisinde temel **CRUD (Create, Read, Update, Delete)** işlemleri uygulanmıştır.

### Yapılabilen İşlemler

* Yeni kişi ekleme
* Kişileri listeleme
* Kişi bilgilerini güncelleme
* Kişi silme

Bu sayede kişisel bilgiler veritabanı üzerinden yönetilebilir ve güncel kayıtlar uygulama içerisinde görüntülenebilir.

---

## 2. Harcama Takip Modülü

Harcama Takip Modülü, yapılan harcamaların kayıt altına alınması ve takip edilmesi amacıyla geliştirilmiştir.

Her harcama kaydı için:

* Tutar
* Kategori
* Açıklama
* Tarih

bilgileri tutulmaktadır.

Bu modülde de temel CRUD işlemleri uygulanmıştır.

### Yapılabilen İşlemler

* Harcama ekleme
* Harcamaları listeleme
* Harcama bilgilerini güncelleme
* Harcama silme

### Harcama Grafikleri

Harcama verilerinin daha anlaşılır şekilde incelenebilmesi için grafiksel gösterim de bulunmaktadır.

Harcama kayıtları ayrı bir grafik ekranında:

* Sütun grafik
* Pasta grafik

kullanılarak görselleştirilmektedir.

Bu yapı, harcama verilerinin yalnızca tablo şeklinde değil, görsel olarak da incelenmesine olanak sağlamaktadır.

---

## 3. Görev Takip Modülü

Görev Takip Modülü, oluşturulan görevlerin kayıt altına alınması ve takip edilmesi amacıyla geliştirilmiştir.

Görev kayıtlarında aşağıdaki bilgiler kullanılmaktadır:

* Görev adı
* Atanan kişi
* Açıklama
* Son tarih
* Görev durumu

### Yapılabilen İşlemler

* Yeni görev ekleme
* Görevleri listeleme
* Görev silme
* Görev durumunu güncelleme

Görev durumu üzerinden görevlerin güncel durumları takip edilebilmektedir.

### Tarih Aralığına Göre Görev Listeleme

Görevlerin belirli dönemlere göre takip edilebilmesi için başlangıç ve bitiş tarihleri belirlenerek tarih aralığına göre listeleme yapılabilmektedir.

Bu özellik sayesinde belirli bir zaman aralığında oluşturulan görevler ayrı olarak görüntülenebilmektedir.

### Görev Grafikleri

Görev verilerinin görsel olarak incelenebilmesi için ayrı bir grafik ekranı bulunmaktadır.

Görev verileri:

* Sütun grafik
* Pasta grafik

şeklinde gösterilmektedir.

---

## 4. Raporlama

Raporlama modülü, uygulamadaki **harcama ve görev verilerinin grafiksel olarak incelenmesini** sağlamaktadır.

Verilerin daha anlaşılır şekilde sunulabilmesi için:

* Pasta grafik
* Sütun grafik

kullanılmıştır.

Bu bölüm sayesinde kayıtların genel durumu görsel olarak incelenebilmekte ve veriler arasındaki dağılımlar daha kolay görülebilmektedir.

---

## Veritabanı ve Veri Yönetimi

Uygulamanın veri yönetimi için **Microsoft SQL Server (MSSQL)** kullanılmıştır.

Kişisel bilgiler, harcama kayıtları ve görev bilgileri veritabanında saklanmakta ve uygulama üzerinden yönetilmektedir.

Projede özellikle veri ekleme, listeleme, güncelleme ve silme işlemleri üzerinde çalışılmıştır.

### CRUD

Projede kullanılan temel veri işlemleri:

* **Create:** Yeni kayıt oluşturma
* **Read:** Kayıtları görüntüleme ve listeleme
* **Update:** Mevcut kayıtları güncelleme
* **Delete:** Kayıtları silme

şeklindedir.

---

## Projenin Amacı

Projenin temel amacı; kişisel bilgiler, harcamalar ve görevler gibi farklı takip işlemlerinin tek bir masaüstü uygulaması üzerinden yönetilebilmesini sağlamaktır.

Staj sürecinde geliştirilen bu proje ile birlikte C# ve Windows Forms kullanarak masaüstü uygulaması geliştirme, MSSQL ile veritabanı işlemleri gerçekleştirme, CRUD işlemlerini uygulama, kullanıcı giriş sistemi oluşturma, veri listeleme ve grafiklerle verileri görselleştirme konularında deneyim kazanılmıştır.

## Kurulum

Projeyi çalıştırmak için:

1. Repository'yi bilgisayarınıza indirin.
2. `Staj Projesi.sln` dosyasını Visual Studio ile açın.
3. MSSQL üzerinde gerekli veritabanını oluşturun.
4. Projedeki veritabanı bağlantı ayarlarını kendi SQL Server ortamınıza göre düzenleyin.
5. Gerekli bağımlılıkların yüklenmesini bekleyin.
6. Projeyi Visual Studio üzerinden çalıştırın.
