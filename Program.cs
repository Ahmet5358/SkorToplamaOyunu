using System;
using System.IO;
using System.Threading;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Değişkenler
        int playerX = 20, playerY = 18;
        int score = 0;
        int targetScore = 5; // 5 puanda oyun biter
        bool running = true;
        Random rnd = new Random();

        // Düşen objeleri tutan liste (X ve Y koordinatları)
        List<int[]> items = new List<int[]>();

        // Log dosyasını temizle ve başlat
        File.WriteAllText("game_log.txt", "--- OYUN BASLADI ---\n");

        Console.CursorVisible = false;

        while (running)
        {
            // 1. INPUT (Hareket)
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true).Key;
                File.AppendAllText("game_log.txt", $"INPUT → key={key} playerX={playerX} playerY={playerY}\n");

                if (key == ConsoleKey.LeftArrow && playerX > 0) playerX--;
                if (key == ConsoleKey.RightArrow && playerX < Console.WindowWidth - 1) playerX++;
                
                File.AppendAllText("game_log.txt", $"UPDATE → playerMoved newX={playerX}\n");
            }

            // 2. OBJE OLUŞTURMA (Rastgele yıldız düşür)
            if (rnd.Next(0, 10) < 2) // %20 ihtimalle yeni yıldız oluşur
            {
                int startX = rnd.Next(0, Console.WindowWidth - 1);
                items.Add(new int[] { startX, 0 });
                File.AppendAllText("game_log.txt", $"UPDATE → itemSpawned x={startX} y=0\n");
            }

            // 3. OBJELERİ HAREKET ETTİR VE ÇARPIŞMA KONTROLÜ
            for (int i = items.Count - 1; i >= 0; i--)
            {
                items[i][1]++; // Y koordinatını artır (aşağı düşür)
                File.AppendAllText("game_log.txt", $"UPDATE → itemMoved x={items[i][0]} y={items[i][1]}\n");

                // Çarpışma Kontrolü (Oyuncuyla aynı yerdeyse)
                if (items[i][0] == playerX && items[i][1] == playerY)
                {
                    score++;
                    items.RemoveAt(i);
                    File.AppendAllText("game_log.txt", $"COLLISION → score={score}\n");
                    continue;
                }

                // Ekrandan çıkanları sil
                if (items[i][1] >= Console.WindowHeight)
                {
                    items.RemoveAt(i);
                }
            }

            // 4. EKRANA ÇİZİM
            Console.Clear();
            Console.SetCursorPosition(playerX, playerY);
            Console.Write("#"); // Oyuncu

            foreach (var item in items)
            {
                if (item[1] < Console.WindowHeight)
                {
                    Console.SetCursorPosition(item[0], item[1]);
                    Console.Write("*"); // Düşen nesne
                }
            }

            Console.SetCursorPosition(0, 0);
            Console.Write($"Skor: {score} / Hedef: {targetScore}");

            // 5. BİTİŞ KONTROLÜ
            if (score >= targetScore)
            {
                running = false;
                File.AppendAllText("game_log.txt", $"FINISH → Game Over! Final Score={score}\n");
            }

            Thread.Sleep(100); // Oyun hızı
        }

        Console.Clear();
        Console.WriteLine("TEBRİKLER! Hedef skora ulaştınız.");
        Console.WriteLine("Log dosyası (game_log.txt) oluşturuldu.");
    }
}