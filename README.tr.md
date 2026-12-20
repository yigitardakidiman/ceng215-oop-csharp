# CENG 215 Ders Kodları ve Ödevleri 🎓💻

[English](README.md) · **Türkçe**

Bu repo, **CENG 215** dersi için hazırlanan ders içi örneklerin, laboratuvar çalışmalarının ve ödevlerin kaynak kodlarını içerir.

---

## 📁 Projeler ve İçerik

### 📝 Ödevler (Homework)
| Klasör / Proje | Açıklama | Teknoloji / Dil | Durum |
| :--- | :--- | :---: | :---: |
| [hw1 (GradeCalculator)](./Homework/hw1/) | Ders notlarını ve ağırlık yüzdelerini kullanarak ağırlıklı ortalamayı ve harf notunu hesaplayan bir Windows Forms uygulaması. | C# / .NET 10.0 (WinForms) | Tamamlandı ✅ |
| [hw2 (Basic C# Programs)](./Homework/hw2/) | Temel C# konsol uygulamaları: yaş hesaplayıcı (`age_calculator.cs`), sayı işlemleri (`number_operations.cs`) ve dikdörtgen hesaplayıcı (`rectangle_calculator.cs`). | C# / .NET | Tamamlandı ✅ |

### 🔬 Laboratuvar (Lab)
| Klasör / Proje | Açıklama | Teknoloji / Dil | Durum |
| :--- | :--- | :---: | :---: |
| [21.10.2026 (Lab 1. Hafta)](./Lab/21.10.2026/) | 5 konsol uygulaması: daire alanı (Q1), not ortalaması (Q2), sıcaklık dönüştürücü (Q3), zaman dönüştürücü (Q4), değer takası (Q5). | C# / .NET 10.0 (Console) | Tamamlandı ✅ |
| [28.10.2026 (Lab 2. Hafta)](./Lab/28.10.2026/) | 7 konsol uygulaması: indirim (Q1), sıcaklık (Q2), hesap makinesi (Q3), çift sayıların toplamı (Q4), sıfıra kadar toplama (Q5), girdi doğrulama (Q6), yıldızlı üçgen (Q7). | C# / .NET 10.0 (Console) | Tamamlandı ✅ |
| [04.11.2026 (Lab 3. Hafta)](./Lab/04.11.2026/) | 4 konsol uygulaması: sınav özeti (Q1), desen tasarımı (Q2), 3 sayıyı sıralama (Q3), içi boş dikdörtgen (Q4). | C# / .NET 10.0 (Console) | Tamamlandı ✅ |
| [11.11.2026 (Lab 4. Hafta)](./Lab/11.11.2026/) | 3 konsol uygulaması: tek ve çift sayıları ayırma (Q1), günlük harcama takibi (Q2), öğrencileri derslerle eşleştirme (Q3). | C# / .NET 10.0 (Console) | Tamamlandı ✅ |
| [25.11.2026 (Lab 5. Hafta)](./Lab/25.11.2026/) | C# metotları üzerine 6 konsol uygulaması: karşılama mesajı (Q1), çift sayıları yazdırma (Q2), geçerli not okuma (Q3), dikdörtgen hesaplayıcı (Q4), basamak sayma (Q5), öğrenci not analizi (Q6). | C# / .NET 10.0 (Console) | Tamamlandı ✅ |

### 📚 Ders (Lesson)
| Klasör / Proje | Açıklama | Teknoloji / Dil | Durum |
| :--- | :--- | :---: | :---: |
| [NumberChecker](./Lesson/NumberChecker/) | Bir tam sayı okuyup koşul ifadeleriyle pozitif, negatif ya da sıfır olduğunu belirleyen konsol uygulaması. | C# / .NET 10.0 (Console) | Tamamlandı ✅ |

---

## 📂 Klasör Yapısı

```text
ceng215-oop-csharp/
│
├── Homework/                        # Ödevler
│   ├── hw1/                         # Ödev 1: GradeCalculator (WinForms)
│   │   ├── GradeCalculator/         # WinForms kaynak kodu (Form1.cs, Program.cs vb.)
│   │   ├── GradeCalculator.slnx     # Solution dosyası
│   │   └── README.md                # Ödev 1 dokümantasyonu
│   └── hw2/                         # Ödev 2: Temel C# konsol uygulamaları
│       ├── age_calculator.cs        # Yaş hesaplama
│       ├── number_operations.cs     # Aritmetik işlemler
│       ├── rectangle_calculator.cs  # Dikdörtgen alanı ve çevresi
│       └── README.md                # Ödev 2 dokümantasyonu
│
├── Lab/                             # Laboratuvar çalışmaları
│   ├── .gitkeep
│   ├── 21.10.2026/                  # Lab 1. Hafta: 5 konsol projesi (Q1-Q5)
│   │   ├── Q1_CircleArea/           # Dairenin alanı ve çevresi
│   │   ├── Q2_GradeCalculator/      # Vize/final ortalaması ve geçti/kaldı
│   │   ├── Q3_TemperatureConverter/ # Celsius -> Fahrenheit
│   │   ├── Q4_TimeConverter/        # Saniye -> saat/dakika/saniye
│   │   ├── Q5_SwapValues/           # Üçüncü değişkenle takas
│   │   ├── Lab_21_10_2026.slnx      # Solution dosyası
│   │   └── README.md                # Lab dokümantasyonu
│   ├── 28.10.2026/                  # Lab 2. Hafta: 7 konsol projesi (Q1-Q7)
│   │   ├── Q1_ShoppingDiscount/     # Alışveriş indirimi hesaplayıcı
│   │   ├── Q2_TemperatureClassification/ # Sıcaklık sınıflandırıcı
│   │   ├── Q3_SimpleCalculator/     # switch ile aritmetik hesap makinesi
│   │   ├── Q4_EvenNumbersAndSum/    # Çift sayılar ve toplamları
│   │   ├── Q5_SumUntilZero/         # 0 girilene kadar toplam ve sayaç
│   │   ├── Q6_NumberValidation/     # do-while ile girdi doğrulama
│   │   ├── Q7_StarTriangle/         # Yıldızlı üçgen deseni
│   │   ├── Outputs.pdf              # Çalıştırma ekran görüntüleri (PDF)
│   │   ├── Lab_28_10_2026.slnx      # Solution dosyası
│   │   └── README.md                # Lab 2. Hafta dokümantasyonu
│   ├── 04.11.2026/                  # Lab 3. Hafta: 4 konsol projesi (Q1-Q4)
│   │   ├── Q1_ExamScoreSummary/     # Sınav puanları özeti
│   │   ├── Q2_PatternDesign/        # Dama tahtası deseni
│   │   ├── Q3_SortThreeNumbers/     # 3 sayıyı küçükten büyüğe sıralama
│   │   ├── Q4_HollowRectangle/      # İçi boş dikdörtgen deseni
│   │   ├── Lab_04_11_2026.slnx      # Solution dosyası
│   │   └── README.md                # Lab 3. Hafta dokümantasyonu
│   ├── 11.11.2026/                  # Lab 4. Hafta: 3 konsol projesi (Q1-Q3)
│   │   ├── Q1.cs                    # Q1 için tek dosyalık çözüm
│   │   ├── Q2.cs                    # Q2 için tek dosyalık çözüm
│   │   ├── Q3.cs                    # Q3 için tek dosyalık çözüm
│   │   ├── Q1_SeparateEvenOdd/      # Tek ve çift sayıları ayırma
│   │   ├── Q2_DailyExpenseTracker/  # Günlük harcama takibi
│   │   ├── Q3_MatchStudentsCourses/ # Öğrencileri derslerle eşleştirme
│   │   ├── Outputs.pdf              # Çalıştırma ekran görüntüleri (PDF, İngilizce)
│   │   ├── Lab_11_11_2026.slnx      # Solution dosyası
│   │   └── README.md                # Lab 4. Hafta dokümantasyonu
│   └── 25.11.2026/                  # Lab 5. Hafta: 6 konsol projesi (Q1-Q6)
│       ├── Q1.cs - Q6.cs            # Q1-Q6 için tek dosyalık çözümler
│       ├── Q1_WelcomeMessage/       # Karşılama mesajı (Tip 1 metot)
│       ├── Q2_PrintEvenNumbers/     # Çift sayıları yazdırma (Tip 2 metot)
│       ├── Q3_ReadValidGrade/       # Geçerli not okuma (Tip 3 metot)
│       ├── Q4_RectangleCalculator/  # Dikdörtgen hesaplayıcı (Tip 4 metotlar)
│       ├── Q5_CountDigits/          # Pozitif tam sayının basamak sayısı
│       ├── Q6_StudentGradeAnalysis/ # Not dizisi için ortalama ve geçen sayısı
│       ├── Outputs.pdf              # Çalıştırma ekran görüntüleri (PDF, İngilizce)
│       ├── Lab_25_11_2026.slnx      # Solution dosyası
│       └── README.md                # Lab 5. Hafta dokümantasyonu
│
├── Lesson/                          # Ders içi örnekler ve alıştırmalar
│   ├── NumberChecker/               # Pozitif, negatif ya da sıfır kontrolü
│   │   ├── NumberChecker.csproj     # Proje dosyası
│   │   ├── Program.cs               # Konsol kaynak kodu
│   │   └── README.md                # Proje dokümantasyonu
│   ├── codes/
│   │   └── example.cs               # Tek dosyalık örnek
│   └── README.md                    # Lesson klasörünün genel açıklaması
│
├── .gitignore                       # Build çıktılarını ve geçici dosyaları hariç tutar
└── README.md                        # Reponun genel açıklaması
```

---

## 🚀 Projeleri Çalıştırma

Her projenin kendi `README.md` dosyasında ayrıntılı derleme ve çalıştırma talimatları bulunur.

### Windows Forms projelerini çalıştırma (ör. `hw1`):
```bash
cd Homework/hw1/GradeCalculator
dotnet run
```

### Lab projelerini çalıştırma (ör. `Lab/21.10.2026`):
```bash
cd Lab/21.10.2026
dotnet run --project Q1_CircleArea
```

### Ders projelerini çalıştırma (ör. `Lesson/NumberChecker`):
```bash
cd Lesson/NumberChecker
dotnet run
```

---

## 👤 Geliştirici

- **Geliştirici:** Yiğit Arda Kıdıman
- **GitHub:** [@yigitardakidiman](https://github.com/yigitardakidiman)
- **Repo:** [ceng215-oop-csharp](https://github.com/yigitardakidiman/ceng215-oop-csharp)
