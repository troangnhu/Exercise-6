using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise6._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ===== Ex01 =====
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Bài 1:
            int lines = ReadInt("Nhập số dòng (n): ");
            int[][] pattern = CreateDigitRepeatJagged(lines);
            PrintDigitLines(pattern);

            // Bài 2:
            int[][] matrix = CreateJagged();
            PrintJagged("\nJagged vừa tạo:", matrix);

            // LƯU BẢN SAO MẢNG GỐC trước khi sắp xếp
            int[][] original = CloneJagged(matrix);

            // 1) Max mỗi hàng & toàn mảng
            PrintRowMaxAndGlobalMax(matrix);

            // 2) Sắp xếp tăng dần từng hàng (bubble sort)
            SortEachRowAscending(matrix);
            PrintJagged("\nSau khi sắp xếp tăng dần từng hàng:", matrix);

            // 3) In các số nguyên tố
            PrintPrimes(matrix);

            // 4) TÌM vị trí của một số trong CẢ mảng gốc & mảng đã sắp xếp
            SearchAllPositionsBoth(original, matrix);

        }

        // ===== Common input helpers =====
        static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                int v;
                if (int.TryParse(s, out v) && v >= 0) return v;
                Console.WriteLine("Giá trị không hợp lệ, hãy nhập số nguyên không âm.");
            }
        }

        static int ReadAnyInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                int v;
                if (int.TryParse(s, out v)) return v;
                Console.WriteLine("Không hợp lệ. Nhập lại số nguyên.");
            }
        }

        static int ReadIntAllowBlank(string prompt, int defaultValue)
        {
            Console.Write(prompt);
            string s = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(s)) return defaultValue;
            int v;
            if (int.TryParse(s, out v)) return v;
            Console.WriteLine("Không hợp lệ. Dùng giá trị mặc định.");
            return defaultValue;
        }

        // ===== Bài 1 =====
        static int[][] CreateDigitRepeatJagged(int lines)
        {
            int[][] a = new int[lines][];
            for (int r = 0; r < lines; r++)
            {
                int repeat = ReadInt($"Số lần lặp cho dòng {r + 1} (chữ số {r + 1}): ");
                a[r] = new int[repeat];
                for (int c = 0; c < repeat; c++)
                    a[r][c] = r + 1;
            }
            return a;
        }

        static void PrintDigitLines(int[][] a)
        {
            Console.WriteLine("\nKết quả Bài 1:");
            for (int r = 0; r < a.Length; r++)
            {
                for (int c = 0; c < a[r].Length; c++) Console.Write(a[r][c]);
                Console.WriteLine();
            }
        }

        // ===== Bài 2 =====
        static int[][] CreateJagged()
        {
            while (true)
            {
                Console.Write("\nTạo jagged bằng (1) nhập tay hoặc (2) random? Nhập 1/2: ");
                string choice = Console.ReadLine();
                if (choice == "1") return CreateJaggedByUser();
                if (choice == "2") return CreateJaggedRandom();
                Console.WriteLine("Không hợp lệ. Thử lại.");
            }
        }

        static int[][] CreateJaggedByUser()
        {
            int rows = ReadInt("Nhập số hàng: ");
            int[][] a = new int[rows][];
            for (int r = 0; r < rows; r++)
            {
                int cols = ReadInt($"Hàng {r} - số cột: ");
                a[r] = new int[cols];
                for (int c = 0; c < cols; c++)
                    a[r][c] = ReadAnyInt($"  a[{r}][{c}] = ");
            }
            return a;
        }

        static int[][] CreateJaggedRandom()
        {
            Random rnd = new Random();
            int rows = ReadIntAllowBlank("Nhập số hàng (trống = random 2..5): ", -1);
            if (rows <= 0) rows = rnd.Next(2, 6);

            int[][] a = new int[rows][];
            for (int r = 0; r < rows; r++)
            {
                int cols = ReadIntAllowBlank($"Hàng {r} - số cột (trống = random 1..6): ", -1);
                if (cols <= 0) cols = rnd.Next(1, 7);

                a[r] = new int[cols];
                for (int c = 0; c < cols; c++)
                    a[r][c] = rnd.Next(0, 101);
            }
            return a;
        }

        static void PrintJagged(string title, int[][] a)
        {
            Console.WriteLine(title);
            for (int r = 0; r < a.Length; r++)
            {
                for (int c = 0; c < a[r].Length; c++)
                    Console.Write(a[r][c] + " ");
                Console.WriteLine();
            }
        }

        static void PrintRowMaxAndGlobalMax(int[][] a)
        {
            Console.WriteLine("\nMax mỗi hàng và toàn mảng:");
            int globalMax = int.MinValue;
            for (int r = 0; r < a.Length; r++)
            {
                if (a[r].Length == 0) { Console.WriteLine($"Row {r}: empty"); continue; }
                int rowMax = a[r][0];
                for (int c = 1; c < a[r].Length; c++)
                    if (a[r][c] > rowMax) rowMax = a[r][c];
                Console.WriteLine($"Row {r}: max = {rowMax}");
                if (rowMax > globalMax) globalMax = rowMax;
            }
            Console.WriteLine($"Global max = {globalMax}");
        }

        static void SortEachRowAscending(int[][] a)
        {
            for (int r = 0; r < a.Length; r++)
            {
                int n = a[r].Length;
                for (int pass = 0; pass < n - 1; pass++)
                {
                    bool swapped = false;
                    for (int c = 0; c < n - 1 - pass; c++)
                    {
                        if (a[r][c] > a[r][c + 1])
                        {
                            int tmp = a[r][c];
                            a[r][c] = a[r][c + 1];
                            a[r][c + 1] = tmp;
                            swapped = true;
                        }
                    }
                    if (!swapped) break;
                }
            }
        }

        static void PrintPrimes(int[][] a)
        {
            Console.WriteLine("\nCác số nguyên tố:");
            for (int r = 0; r < a.Length; r++)
                for (int c = 0; c < a[r].Length; c++)
                    if (IsPrime(a[r][c]))
                        Console.WriteLine($"a[{r}][{c}] = {a[r][c]}");
        }

        static bool IsPrime(int x)
        {
            if (x < 2) return false;
            if (x == 2) return true;
            if (x % 2 == 0) return false;
            for (int d = 3; d * d <= x; d += 2)
                if (x % d == 0) return false;
            return true;
        }

        // === NEW: clone mảng gốc để giữ trước khi sort
        static int[][] CloneJagged(int[][] src)
        {
            if (src == null) return null;
            int[][] copy = new int[src.Length][];
            for (int r = 0; r < src.Length; r++)
            {
                int len = (src[r] == null) ? 0 : src[r].Length;
                copy[r] = new int[len];
                for (int c = 0; c < len; c++)
                    copy[r][c] = src[r][c];
            }
            return copy;
        }

        // === NEW: tìm vị trí trong CẢ mảng gốc & đã sort
        static void SearchAllPositionsBoth(int[][] original, int[][] sorted)
        {
            int target = ReadAnyInt("\nNhập số cần tìm: ");
            // Vị trí trong mảng gốc
            Console.WriteLine("\nVị trí trong MẢNG GỐC (row, col):");
            PrintPositionsInJagged(original, target);

            // Vị trí trong mảng đã sắp xếp
            Console.WriteLine("\nVị trí trong MẢNG ĐÃ SẮP XẾP (row, col):");
            PrintPositionsInJagged(sorted, target);
        }

        static void PrintPositionsInJagged(int[][] a, int target)
        {
            bool any = false;
            for (int r = 0; r < a.Length; r++)
            {
                if (a[r] == null) continue;
                for (int c = 0; c < a[r].Length; c++)
                {
                    if (a[r][c] == target)
                    {
                        Console.WriteLine($"({r}, {c})");
                        any = true;
                    }
                }
            }
            if (!any) Console.WriteLine("(none)");
        }

    }
}

