//using System;
//using System.Collections.Generic;
//
//List<string> dersler = new List<string> { "Matematik", "İngilizce", "Programlama" };
//dersler.Add("Web Tasarımı");
//
//Console.WriteLine("İlk ders: " + dersler[0]);
//Console.WriteLine("Son ders: " + dersler[dersler.Count - 1]);
//Console.WriteLine("Toplam ders sayısı: " + dersler.Count);


//using System;
//using System.Collections.Generic;
//
//List<int> sicakliklar = new List<int> { 18, 23, 23, 20 };
//
//sicakliklar[1] = 21;
//sicakliklar.RemoveAt(sicakliklar.Count - 1);
//
//Console.WriteLine("1. ölçüm: " + sicakliklar[0] + " derece");
//Console.WriteLine("2. ölçüm: " + sicakliklar[1] + " derece");
//Console.WriteLine("3. ölçüm: " + sicakliklar[2] + " derece");
//Console.WriteLine("Geçerli ölçüm sayısı: " + sicakliklar.Count);


using System;
using System.Collections.Generic;

List<string> parcalar = new List<string> { "Masal", "Rüzgâr", "Masal", "Yol" };

parcalar.Remove("Masal");
parcalar.Insert(1, "Deniz");

Console.WriteLine("1. parça: " + parcalar[0]);
Console.WriteLine("2. parça: " + parcalar[1]);
Console.WriteLine("Toplam parça sayısı: " + parcalar.Count);

//Masal parçasının indeksi 2 . Remove metodu ilk bulduğu öğeyi kaldırır, bu yüzden ikinci Masal öğesi listede kalır.