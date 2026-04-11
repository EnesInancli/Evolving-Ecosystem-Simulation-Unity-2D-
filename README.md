# EVOLVING ECOSYSTEM - Dinamik Ekosistem Simülasyonu

## 📝 Genel Bakış
**Evolving Ecosystem**, canlıların hayatta kalma mücadelelerini, beslenme stratejilerini ve birbirleriyle olan karmaşık etkileşimlerini görselleştiren bir ekosistem simülasyonudur. Proje, Unity motoru üzerinde C# diliyle geliştirilmiş olup, yapay zeka davranışları ve evrimsel algoritmalar kullanarak biyolojik bir sistemin dijital bir modelini sunar.

Uygulama temel olarak; karıncaların feromon yoluyla iletişim kurarak besin bulmasını, avcı-av dengesinin (kuş, örümcek, kertenkele) popülasyon üzerindeki etkisini ve canlıların hayatta kalma yeteneklerini (hız gibi) nesiller boyu nasıl geliştirdiğini (evrim) simüle eder.

### ✨ Öne Çıkan Özellikler
* **Akıllı Feromon Sistemi:** Karıncaların kimyasal izler bırakarak koloni halinde organize olması.
* **Evrimsel Algoritma:** Yırtıcılardan kaçabilen canlıların hız genlerini sonraki nesillere aktarması.
* **Dinamik Av-Avcı Zinciri:** Kuşların kertenkeleleri, kertenkelelerin ise böcekleri avladığı yaşayan bir dünya.
* **Yaşam Döngüsü Simülasyonu:** Doğum (larva/koza), yaşlanma, beslenme ve başkalaşım süreçleri.

---

## 👥 Proje Ekibi
* **Güven Harun Yavuz**: Karınca ve kertenkele mekanikleri, evrimsel algoritma tasarımı.
* **Zeynep Yamaç**: Tırtıl davranışları ve başkalaşım süreci.
* **Meryem Betül Dizdar**: Örümcek mekanikleri ve av-avcı etkileşimi.
* **Enes İnançlı**: Arı davranışları, polenleme ve bal yapımı süreçleri.
* **Berra Yörüsün**: Kuş mekanikleri ve kuş-kertenkele ilişkisi.

---

## 🐾 Hayvan Mekanikleri

### 🐜 Karıncalar ve Koloni Yapısı
Karıncalar, feromonlar aracılığıyla haberleşerek besine giden en kısa yolu bulur ve organize olurlar.

![Karınca Simülasyonu](images/ant.png)
*Böcek mekaniği*

* **İşçi Karıncalar:** Sürekli besin arar, feromon izleri bırakır ve buldukları kaynakları yuvaya taşır.
* **Kraliçe Karınca:** Koloninin merkezidir; yuvadaki şeker durumuna göre larva doğurarak koloniyi büyütür.

### 🐝 Arılar
Görüş alanlarındaki çiçekleri algılayıp polen toplarlar. Polen yüklenen arının sprite'ı değişir ve bal üretimi için kovanına geri döner.

![Arı Görseli](images/bee.png)
*Böcek mekaniği*

### 🐛 Tırtıllar
Besin toplayarak enerji biriktirirler. Belirli bir olgunluğa ulaştıklarında koza moduna geçerek başkalaşım (kelebeğe dönüşüm öncesi) sürecini başlatırlar.

![Tırtıl Görseli](images/caterpillar.png)
*Böcek mekaniği*

### 🦅 Kuşlar
Hava avcısıdırlar. Kertenkeleleri görüş alanına girdikleri an yüksek hızla avlar ve beslenmek üzere yuvalarına götürürler.

![Kuş Görseli](images/bird.png)
*Kuş mekaniği*

### 🕷️ Örümcekler
Pusu kuran yer avcılarıdır. Görüş alanlarına giren karınca veya tırtılları takip ederek temas anında avlarlar.

![Örümcek Görseli](images/spider.png)
*Böcek mekaniği*

### 🦎 Kertenkeleler
Hem av hem avcıdırlar. Böceklerle beslenirken, kendilerini avlamaya çalışan kuşlardan kaçmak için simetrik kaçış manevraları yaparlar.

![Kertenkele Görseli](images/lizard.png)
*Sürüngen mekaniği*

---

## 🛠️ Teknik Altyapı
* **Hareket Sistemi:** İvme ve yönlendirme kuvveti (steering force) ile sağlanan doğal canlı hareketleri.
* **Görüş Alanı (FOV):** Canlıların hedeflerini ve engelleri algılamasını sağlayan Raycast tabanlı görüş sistemi.
* **Yaşam Döngüsü:** Canlıların belirli bir yaşam süresi sonunda yaşlanıp ölmesini sağlayan LifeTime sistemi.

---
**Teknoloji:** Unity 2022.3.7f1 & C#  
**Grafikler:** Aseprite (Pixel Art)
