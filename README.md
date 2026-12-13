# 🌿 Doğa Kahramanı (Nature Hero)

**Doğa Kahramanı**, ilkokul ve ortaokul öğrencilerine **besin zinciri, enerji akışı ve ekosistem dengesi** konularını oyunla öğreten, Unity ile geliştirilmiş bir **eğitsel oyundur**. Oyuncu, araştırmacı **Nora** ile birlikte altı farklı biyomu dolaşır, bozulan doğal dengeyi onarır ve her görevin sonunda bir rozet kazanır.

> 🇬🇧 *Nature Hero is an educational Unity game that teaches food chains, energy flow and ecosystem balance through six biome missions. Fully playable in Turkish, English and German.*

<p align="center">
  <img src="Docs/Screenshots/03_forest.jpg" width="49%" alt="Orman etkinliği"/>
  <img src="Docs/Screenshots/10_swamp.jpg" width="49%" alt="Bataklık etkinliği"/>
</p>

## 🎮 Etkinlikler

| # | Biyom | Kazanım | Mekanik |
|---|-------|---------|---------|
| 1 | 🌲 Orman | Üretici, otçul, etçil, hepçil ve ayrıştırıcıları ayırt etme | Canlıları doğru rozete sürükleme, gözlem defteri |
| 2 | 🦁 Savan | Besin zincirindeki basamaklar (1., 2., 3. tüketici) | Zincir kurma oyunu, telsizle bilgi alma |
| 3 | 🌊 Okyanus | Biyolojik birikim (zehirli maddelerin zincirde birikmesi) | Balıkları besleme ve gözlem animasyonları |
| 4 | 🏜️ Çöl | Enerji akışı ve %10 kuralı | Bozuk "Enerji Ölçer" ile hesaplama |
| 5 | 🐸 Bataklık | Besin piramidi | 12 canlıyı ipuçlarıyla piramide yerleştirme |
| 6 | ❄️ Kutup | Basamaklara göre nüfus büyüklüğü | Nüfus sayılarını piramide eşleştirme |

Her etkinlik; Nora'nın yönlendirdiği diyaloglar, anlık doğru/yanlış geri bildirimi ve öğrenileni pekiştiren bir **gözlem defteri** (çoktan seçmeli sorular) ile tamamlanır.

## ✨ Öne Çıkanlar

- **3 dil desteği (TR / EN / DE):** Oyun sırasında sağ üstteki 🌐 butonundan anında dil değişimi. Tüm diyaloglar, sorular, seçenekler ve geri bildirimler JSON tabanlı bir yerelleştirme sistemiyle yönetilir; seçilen dil kaydedilir.
- **Kişiselleştirme:** Oyuncunun adı diyaloglarda kullanılır (`{isim}` etiketi).
- **Erişilebilir arayüz:** Tutarlı renk paleti, Nunito yazı tipi, daktilo efekti (tıklayınca tamamlanır), büyük dokunma alanları, ilerleme çubuğu ve otomatik kapanan geri bildirim kartları.
- **Sağlam sürükle-bırak:** Doğru yerleşen öğeler kilitlenir ve tekrar sayılmaz; yanlış bırakılan öğeler yerine döner; hedef alanlar üzerine gelince vurgulanır.

## 🖼️ Ekran Görüntüleri

| | |
|---|---|
| ![Başlangıç](Docs/Screenshots/01_start.jpg) | ![Dil seçimi](Docs/Screenshots/02_language.jpg) |
| ![Savan](Docs/Screenshots/04_savanna.jpg) | ![Savan (Almanca)](Docs/Screenshots/05_savanna_de.jpg) |
| ![Okyanus](Docs/Screenshots/06_ocean.jpg) | ![Gözlem defteri](Docs/Screenshots/07_ocean_notebook.jpg) |
| ![Çöl](Docs/Screenshots/08_desert.jpg) | ![Çöl (İngilizce)](Docs/Screenshots/09_desert_en.jpg) |
| ![Kutup](Docs/Screenshots/11_polar.jpg) | ![Final](Docs/Screenshots/12_ending.jpg) |

## 🛠️ Teknolojiler

- **Unity 6** (6000.2.7f2) · Universal Render Pipeline (2D)
- **C#** · Unity UI (uGUI) · **TextMeshPro** · Input System
- Python (yerelleştirme dosyalarını üreten küçük araç)

## 📁 Proje Yapısı

```
Assets/
├── Art/
│   ├── Animations/     # Animator Controller ve animasyon klipleri
│   ├── Backgrounds/    # Biyom arka planları
│   ├── Badges/         # Rozetler
│   ├── Characters/     # Nora
│   ├── Creatures/      # Canlı sprite sayfaları
│   ├── Fonts/          # Nunito (OFL) + TMP font varlıkları
│   ├── GameUI/         # Oyun içi görseller (defter, telsiz, enerji ölçer…)
│   └── UI/             # Arayüz kiti (yuvarlak paneller, ikonlar)
├── Resources/Localization/   # tr.json, en.json, de.json
├── Scenes/DogaKahramani.unity
├── Scripts/
│   ├── Core/
│   │   ├── Localization/     # Loc, LocalizedText, LocalizedDropdown
│   │   ├── UI/               # TypewriterText, UIPop, LanguageSwitcher
│   │   ├── ObservationNotebook.cs
│   │   └── PlayerData.cs
│   └── Activities/
│       ├── Start/  Activity1_Forest/  Activity2_Savanna/  Activity3_Ocean/
│       ├── Activity4_Desert/  Activity5_Swamp/  Activity6_Polar/  Ending/
└── Settings/                 # URP ve Input System ayarları
Tools/Localization/           # strings.py → JSON üreticisi
Docs/Screenshots/
```

## 🌍 Yerelleştirme

Metinlerin tek kaynağı `Tools/Localization/strings.py` dosyasıdır. Her satır bir anahtar ve üç dildeki karşılığını içerir:

```python
add("a5.speech2",
    "Besin piramidimizi oluşturduk. Şimdi gözlemlerimizi not alabiliriz.",
    "We've built our food pyramid. Now we can write down our observations.",
    "Wir haben unsere Nahrungspyramide gebaut. Jetzt können wir unsere Beobachtungen notieren.")
```

Düzenledikten sonra JSON dosyalarını yeniden üretmek için:

```bash
python3 Tools/Localization/build_localization.py
```

Kodda `Loc.Text("anahtar")` metni seçili dilde döndürür. Sahnedeki yazılar `LocalizedText`, açılır listeler ise `LocalizedDropdown` bileşeniyle dil değişince kendiliğinden güncellenir.

## ▶️ Çalıştırma

1. Depoyu klonlayın.
2. **Unity Hub** ile projeyi açın (Unity **6000.2.7f2** veya uyumlu bir Unity 6 sürümü).
3. `Assets/Scenes/DogaKahramani.unity` sahnesini açıp **Play**'e basın.
   Oyun 1920×1080 (16:9) çözünürlüğe göre tasarlanmıştır.

## 👩‍💻 Geliştirici

**Şeyma Çavdar** — Boğaziçi Üniversitesi, Bilgisayar ve Öğretim Teknolojileri Eğitimi

## 📄 Lisans ve Kaynaklar

- Kaynak kod: © Şeyma Çavdar. Tüm hakları saklıdır.
- **Nunito** yazı tipi: SIL Open Font License 1.1 (`Assets/Art/Fonts/Nunito-OFL.txt`).
- Görsellerin bir kısmı yapay zekâ araçlarıyla üretilmiş, bir kısmı ise hazır görsel kaynaklarından alınmıştır.
