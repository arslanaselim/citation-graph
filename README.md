# Makale atıf grafiği

Makaleler arasındaki atıfları etkileşimli bir grafikte gösterir. Seçilen makalenin h-indeksini ve h-çekirdeğini hesaplar. Ağ üzerinde k-core ve arasındalık merkeziliği analizleri yapar.

## Çalıştırma

1. Windows’ta Visual Studio ile `ArticleGraphAnalysisApp.sln` dosyasını açın. .NET masaüstü geliştirme araçları ve .NET Framework 4.7.2 hedefleme paketi gerekir.
2. **F5** ile uygulamayı başlatın ve [örnek JSON dosyasını](examples/articles.json) seçin.
3. Arama kutusuna `P001` yazın. Örnekte bu makale beş atıf alır ve h-indeksi 2’dir. **Ctrl + fare tekerleği** ile yakınlaştırabilirsiniz.

Siyah oklar atıfları, yeşil bağlantılar kimlik sırasına göre komşu makaleleri gösterir. [Graf modeli](GraphModel.cs) yönsüz ağ analizinde her iki bağlantı türünü kullanır.

## Veri biçimi

Örnek veri sekiz kurgusal makaleden oluşur. Kendi verinizde her makaleye benzersiz bir `id` verin ve atıf yapılan makalelerin kimliklerini `referenced_works` dizisine yazın. Yalnızca dosyada bulunan makaleler arasında bağlantı kurulur.
