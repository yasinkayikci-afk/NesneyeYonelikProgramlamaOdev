## Hafta 2 Güncellemeleri
Hafta1 in Kodları odev.cs isimli dosyanın içinde ayrı olarak mevcuttur 

Hafta 1'deki `Cihaz` sınıfı Hafta 2'de nasıl değişti?**
  Hafta 1'de doğrudan nesne üretilebilen standart bir sınıf olan `Cihaz`, ortak özellikleri (`Kimlik`, `Ad`, `AcikMi`) ve temel davranışları
  (`Ac()`, `Kapat()`) barındıran soyut (`abstract`) bir temel sınıfa dönüştürüldü. Ayrıca cihaz türünü tutan `enum` yapısı kaldırılarak çok biçimlilik (polymorphism) sağlandı.

Neden `Lamba`, `Klima` ve `GuvenlikSistemi` ayrı sınıflara ayrıldı?**
  Her cihaz türünün kendine özgü durum bilgileri ve iş kuralları (kapsülleme/encapsulation) bulunduğu için ayrı sınıflara bölündü.
  Örneğin; `Lamba` sınıfı 1–100 arası `Parlaklik` değerini, `Klima` sınıfı 16–30 °C arası `HedefSicaklik` değerini kontrol ederken `GuvenlikSistemi` yalnızca aç/kapa işlevine sahiptir.

`IAyarlanabilir` neden yalnızca lamba ve klimada kullanıldı?**
  Lamba (parlaklık) ve klima (sıcaklık) çalışma değerleri değiştirilebilen cihazlardır. Güvenlik sisteminin ayarlanabilir bir parametresi olmadığı için 
  bu arayüzü (interface) uygulaması mantıksal olarak doğru değildir; `IAyarlanabilir` yalnızca bu yeteneğe sahip sınıflara kazandırılmıştır.

## Hafta 3 Güncellemeleri

1. CihazYoneticisi neden oluşturuldu?
Kullanıcı menü yönetimi ile cihazların listelenmesi, eklenmesi, açılıp kapatılması ve ayarlanması gibi iş mantığını birbirinden ayırmak için oluşturuldu. Böylece Program sınıfı yalnızca menüyü yönetirken, tüm cihaz operasyonları tek bir merkezden yürütülür hale geldi.

2. CihazYoneticisi neden doğrudan KonsolBildirimServisi'ne bağlı değildir?
Sistemin gelecekte SMS veya farklı bir bildirim yöntemine geçiş yapabilmesi için somut bir sınıf olan KonsolBildirimServisi yerine IBildirimServisi arayüzüne (soyutlamaya) bağlıdır. Bu sayede bildirim yöntemi değiştiğinde CihazYoneticisi sınıfında herhangi bir değişiklik yapılmasına gerek kalmaz.

3. Bildirim servisi neden constructor üzerinden verilmektedir?
Bağımlılık Enjeksiyonu (Dependency Injection) uygulamak için kullanılmıştır. CihazYoneticisi kendi bildirim nesnesini içeride (new KonsolBildirimServisi()) oluşturmadığı için belirli bir sınıfa sıkı sıkıya bağımlı olmaz; dışarıdan hangi IBildirimServisi implementasyonu gönderilirse onunla çalışabilir.

Kullanılan SOLID Prensipleri ve Kullanım Amaçları:
Single Responsibility Principle (Tek Sorumluluk Prensibi): Program sınıfı yalnızca menüden, cihaz sınıfları yalnızca kendi durumlarından, KonsolBildirimServisi yalnızca bildirim yazdırmaktan ve CihazYoneticisi yalnızca cihaz işlemlerini yönetmekten sorumludur.

Open/Closed Principle (Açık/Kapalı Prensibi): Sisteme yeni bir bildirim türü (örneğin SmsBildirimServisi) veya yeni bir cihaz eklendiğinde mevcut CihazYoneticisi kodunu değiştirmeden sistemi genişletmeye olanak tanır.

Interface Segregation Principle (Arayüz Ayrımı Prensibi): Ayarlanabilme özelliği IAyarlanabilir arayüzü ile ayrıldığı için GuvenlikSistemi gibi ayarlanamayan cihazlar gereksiz metotları implemente etmek zorunda kalmaz.Dependency Inversion Principle (Bağımlılıkların Tersine Çevrilmesi Prensibi): Üst seviye modül olan CihazYoneticisi, alt seviye somut modül olan KonsolBildirimServisi yerine IBildirimServisi soyutlamasına bağımlıdır.   








