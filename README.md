# Makale atıf grafiği

Bu C# ve Windows Forms uygulaması, bir makale koleksiyonundaki atıfları etkileşimli bir ağda gösterir. Bir makaleyi seçerek ona atıf yapan yayınları inceleyebilir, ağın farklı bölümlerini birbirine bağlayan çalışmaları bulabilirsiniz.

Her düğüm bir makaledir. Siyah ok, atıf yapan makaleden kaynak gösterdiği makaleye gider. Yeşil çizgiler kimlik sırasına göre komşu makaleleri bağlar.

## Hangi analiz neyi gösterir?

| Yöntem | Nasıl çalışır? |
| --- | --- |
| **h-indeksi ve h-çekirdeği** | Seçilen makaleye atıf yapan yayınları kendi atıf sayılarına göre sıralar. Atıf sayısının sıralamadaki yerini karşıladığı son sıra h-indeksini verir. Bu sıraya kadar olan yayınlar h-çekirdeğini oluşturur. |
| **Arasındalık merkeziliği** | Brandes algoritması her düğümden genişlik öncelikli arama (BFS) yapar. En kısa yolların hangi düğümlerden geçtiğini hesaplayarak ağda köprü görevi gören makaleleri bulur. |
| **k-core** | k’dan az komşusu olan düğümleri tekrar tekrar çıkarır. Kalan alt ağda her makalenin en az k komşusu vardır. |

[Graf modeli](GraphModel.cs) h-indeksinde yalnızca atıfları kullanır. Merkezilik ve k-core hesaplarında ise siyah ve yeşil bağlantıların ikisini de yönsüz kabul eder. Dolayısıyla makale kimliklerinin sırası bu iki analizi etkileyebilir.

## Örnek analiz

[Sekiz makalelik örnekte](examples/articles.json) `P001` makalesine beş yayın atıf yapar. Bu yayınların kendi atıf sayıları **3, 3, 2, 1, 0** şeklindedir. İlk iki yayın en az ikişer atıf almıştır. Üçüncü yayın yalnızca iki atıf aldığı için `P001` makalesinin h-indeksi **2** olur.

## Çalıştırma

1. Windows’ta Visual Studio ile `ArticleGraphAnalysisApp.sln` dosyasını açın. .NET masaüstü geliştirme araçları ve .NET Framework 4.7.2 hedefleme paketi gerekir.
2. **F5** ile uygulamayı başlatın ve `examples/articles.json` dosyasını seçin.
3. Arama kutusuna `P001` yazın. **Ctrl + fare tekerleği** ile yakınlaştırabilirsiniz.

Kendi verinizde her makaleye benzersiz bir `id` verin ve kaynak gösterdiği makalelerin kimliklerini `referenced_works` dizisine yazın. Uygulama yalnızca dosyada bulunan makaleler arasında bağlantı kurar.
