# EVOLVING ECOSYSTEM - Dinamik Ekosistem Simülasyonu

## 📝 Genel Bakış
**Evolving Ecosystem**, canlıların hayatta kalma mücadelelerini, beslenme stratejilerini ve birbirleriyle olan karmaşık etkileşimlerini görselleştiren bir ekosistem simülasyonudur. Proje, Unity motoru üzerinde C# diliyle geliştirilmiş olup, yapay zeka davranışları ve evrimsel algoritmalar kullanarak biyolojik bir sistemin dijital bir modelini sunar.

Uygulama temel olarak; karıncaların feromon yoluyla iletişim kurarak besin bulmasını, avcı-av dengesinin (kuş, örümcek, kertenkele) popülasyon üzerindeki etkisini ve canlıların hayatta kalma yeteneklerini (hız gibi) nesiller boyu nasıl geliştirdiğini simüle eder.

### ✨ Öne Çıkan Özellikler
* **Akıllı Feromon Sistemi**: Karıncaların kimyasal izler bırakarak koloni halinde organize olması ve en kısa yolu bulması.
* **Evrimsel Algoritma**: Yırtıcılardan kaçabilen canlıların hız genlerini sonraki nesillere aktararak koloninin ortalama hızını artırması.
* **Dinamik Av-Avcı Zinciri**: Kuşların kertenkeleleri, kertenkelelerin ise böcekleri avladığı yaşayan bir dünya modellemesi.
* **Yaşam Döngüsü Simülasyonu**: Doğum (larva), beslenme, yaşlanma ve başkalaşım (tırtıldan kozaya) süreçlerinin takibi.

---

## 👥 Proje Ekibi
* **Güven Harun Yavuz**
* **Zeynep Yamaç**
* **Meryem Betül Dizdar**
* **Enes İnançlı**
* **Berra Yörüsün**

---

## 🐾 Hayvan Mekanikleri

### 🐜 Karıncalar ve Koloni Yapısı
Karıncalar, feromonlar aracılığıyla haberleşerek besine giden en kısa yolu bulur ve organize olurlar.

<img src="images/ant.png" width="450" alt="Karınca Simülasyonu">
<br><em>Böcek mekaniği</em>

* **İşçi Karıncalar**: Sürekli besin arar, feromon izleri bırakır ve buldukları kaynakları yuvaya taşır.
* **Kraliçe Karınca**: Koloninin merkezidir; yuvadaki şeker durumuna göre beslenir veya larva doğurarak koloniyi büyütür.

---

### 🐝 Arılar, 🐛 Tırtıllar ve 🦅 Kuşlar

| Arı (Böcek Mekaniği) | Tırtıl (Böcek Mekaniği) | Kuş (Kuş Mekaniği) |
| :---: | :---: | :---: |
| <img src="images/bee.png" width="250"> | <img src="images/caterpillar.png" width="250"> | <img src="images/bird.png" width="250"> |
| Görüş alanındaki çiçekleri algılayıp polen toplar ve kovana taşır. | Şeker toplayarak enerji biriktirir ve yeterli olgunlukta kozaya girer. | Kertenkeleleri hedef alır, avladığında hızlanarak yuvasına götürür. |

---

### 🕷️ Örümcekler ve 🦎 Kertenkeleler

| Örümcek (Böcek Mekaniği) | Kertenkele (Sürüngen Mekaniği) |
| :---: | :---: |
| <img src="images/spider.png" width="300"> | <img src="images/lizard.png" width="300"> |
| Pusu kuran yer avcısıdır; alanına giren karınca veya tırtılları tüketir. | Böceklerle beslenirken, kuşlardan kaçmak için manevralar yapar. |

---

## 🛠️ Teknik Altyapı
* **Hareket Sistemi**: İvme ve yönlendirme kuvveti (steering force) ile sağlanan doğal canlı hareketleri.
* **Görüş Alanı (FOV)**: Canlıların hedefleri ve engelleri algılamasını sağlayan Raycast tabanlı görüş sistemi.
* **Yaşam Döngüsü**: Canlıların belirli bir yaşam süresi sonunda yaşlanıp ölmesini sağlayan LifeTime sistemi.

---
**Teknoloji**: Unity 2022.3.7f1 & C#  
**Grafikler**: Aseprite (Pixel Art)
