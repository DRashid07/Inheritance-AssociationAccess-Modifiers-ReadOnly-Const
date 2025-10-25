using System;
using System.Globalization;

namespace BookStoreApp
{
    class Product
    {
        public string Name { get; private set; }
        public decimal Price { get; private set; }
        public int Count { get; private set; }

        public Product(string name, decimal price, int count)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name təyin edilməlidir.");
            if (price <= 0)
                throw new ArgumentException("Price sıfırdan böyük olmalıdır.");
            if (count < 0)
                throw new ArgumentException("Count mənfi ola bilməz.");

            Name = name;
            Price = price;
            Count = count;
        }

        public virtual string Detail()
        {
            return $"Ad: {Name} | Qiymət: {Price} | Say: {Count}";
        }

       
        public decimal Discount(int percent)
        {
            if (percent < 0 || percent > 100)
                throw new ArgumentException("Endirim 0-100 arasında olmalıdır.");
            decimal salePrice = Price * (100 - percent) / 100m;
            return Math.Round(salePrice, 2);
        }
    }

    class Book : Product
    {
        public string Genre { get; private set; }

        public Book(string name, decimal price, int count, string genre)
            : base(name, price, count)
        {
            if (string.IsNullOrWhiteSpace(genre))
                throw new ArgumentException("Genre təyin edilməlidir.");
            Genre = genre;
        }

        public override string Detail()
        {
            return $"{base.Detail()} | Janr: {Genre}";
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Neçə kitab daxil etmək istəyirsiniz?");

            int n = ReadIntGreaterThanZero("Sayı daxil edin: ");

            Book[] books = new Book[n];

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n=== {i + 1}. kitab üçün məlumatlar ===");
                string name = ReadNonEmptyString("Ad: ");
                decimal price = ReadDecimalPositive("Qiymət (məs. 12.50): ");
                int count = ReadIntNonNegative("Say (stok): ");
                string genre = ReadNonEmptyString("Janr: ");

                try
                {
                    Book b = new Book(name, price, count, genre);
                    books[i] = b;
                    Console.WriteLine("Kitab əlavə olundu: " + b.Detail());
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine("Xəta: " + ex.Message);
                    i--; 
                }
            }

            
            while (true)
            {
                Console.WriteLine("\n------ MENYU ------");
                Console.WriteLine("1. Kitabları qiymətə görə filterlə");
                Console.WriteLine("2. Bütün kitabları göstər");
                Console.WriteLine("0. Proqramı bağla");
                Console.Write("Seçiminiz: ");

                string choice = Console.ReadLine()?.Trim();

                if (choice == "0")
                {
                    Console.WriteLine("Proqram dayandırıldı. Sağolun!");
                    break;
                }
                else if (choice == "1")
                {
                    Console.WriteLine("Filter üçün qiymət aralığını daxil edin.");
                    decimal min = ReadDecimalNonNegative("Min qiymət: ");
                    decimal max = ReadDecimalNonNegative("Max qiymət: ");

                    if (max < min)
                    {
                        Console.WriteLine("Max min-dən kiçik ola bilməz. Yenidən cəhd edin.");
                        continue;
                    }

                    Book[] filtered = Array.FindAll(books, bk => bk.Price >= min && bk.Price <= max);
                    if (filtered.Length == 0)
                    {
                        Console.WriteLine("Bu aralıqda uyğun kitab tapılmadı.");
                    }
                    else
                    {
                        Console.WriteLine($"\nAralıqda ({min} - {max}) tapılan kitablar:");
                        foreach (var bk in filtered)
                            Console.WriteLine(bk.Detail());
                    }
                }
                else if (choice == "2")
                {
                    Console.WriteLine("\nBütün kitablar:");
                    foreach (var bk in books)
                        Console.WriteLine(bk.Detail());
                }
                else
                {
                    Console.WriteLine("Natamam seçim. Yenidən seçin.");
                }
            }
        }

  
        static int ReadIntGreaterThanZero(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine()?.Trim();
                if (int.TryParse(s, out int val) && val > 0) return val;
                Console.WriteLine("Zəhmət olmasa 0-dan böyük tam ədəd daxil edin.");
            }
        }

        static int ReadIntNonNegative(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine()?.Trim();
                if (int.TryParse(s, out int val) && val >= 0) return val;
                Console.WriteLine("Zəhmət olmasa mənfi olmayan tam ədəd daxil edin.");
            }
        }

        static decimal ReadDecimalPositive(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = (Console.ReadLine() ?? "").Trim();
                s = s.Replace(',', '.');
                if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal val) && val > 0)
                    return val;
                Console.WriteLine("Zəhmət olmasa 0-dan böyük ədədi düzgün formatda daxil edin (məs. 12.50).");
            }
        }

        static decimal ReadDecimalNonNegative(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = (Console.ReadLine() ?? "").Trim();
                s = s.Replace(',', '.');
                if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal val) && val >= 0)
                    return val;
                Console.WriteLine("Zəhmət olmasa mənfi olmayan ədədi düzgün formatda daxil edin.");
            }
        }

        static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
                Console.WriteLine("Boş buraxmaq olmaz. Yenidən daxil edin.");
            }
        }
    }
}





