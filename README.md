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
