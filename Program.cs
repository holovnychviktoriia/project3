// Головнич Вікторія КН-21

using System;
using System.Globalization;

namespace FarmerMarketApp
{
    struct Product
    {
        public int Id;
        public string Name;
        public double Price;
        public int Quantity;

        public Product(int id, string name, double price, int quantity)
        {
            this.Id = id;
            this.Name = name;
            this.Price = price;
            this.Quantity = quantity;
        }

        public void Display()
        {
            Console.WriteLine($"| {Id,-4} | {Name,-15} | {Price,10:F2} | {Quantity,10} |");
        }
    }

    class Program
    {
        private static Product[] products = new Product[5]; 
        private static bool isDataLoaded = false;
        
        private const string CORRECT_LOGIN = "user";
        private const string CORRECT_PASSWORD = "123";

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            if (LoginSystem())
            {
                ShowMainMenu();
            }
            else
            {
                Console.WriteLine("\nСпроби вичерпано. Програму завершено.");
            }
        }
        
        static bool LoginSystem()
        {
            Console.Clear();
            Console.WriteLine("--- СИСТЕМА ВХОДУ ---");

            for (int attempts = 1; attempts <= 3; attempts++)
            {
                Console.WriteLine($"\nСпроба {attempts} з 3.");
                Console.Write("Введіть логін: ");
                string login = Console.ReadLine();
                Console.Write("Введіть пароль: ");
                string password = Console.ReadLine();

                if (login == CORRECT_LOGIN && password == CORRECT_PASSWORD)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\nВхід успішний! Доступ надано.");
                    Console.ResetColor();
                    Pause();
                    return true;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n❌ Неправильний логін або пароль!");
                    Console.ResetColor();
                    
                    if (attempts == 3) 
                    {
                        Console.WriteLine("Остання спроба невдала.");
                        break; 
                    }
                }
            }
            return false;
        }

        static void ShowMainMenu()
        {
            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("================================================");
                Console.WriteLine(" ГОЛОВНЕ МЕНЮ 'Фермерського магазину' ");
                Console.WriteLine("================================================");
                Console.WriteLine("1. Ввести дані про 5 товарів");
                Console.WriteLine("2. Переглянути список товарів");
                Console.WriteLine("3. Обчислити статистику");
                Console.WriteLine("0. Вихід з програми");
                Console.Write("Ваш вибір: ");

                string input = Console.ReadLine();
                if (!int.TryParse(input, out int choice))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Помилка! Введіть число.");
                    Console.ResetColor();
                    Pause();
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        InputProducts();
                        break;
                    case 2:
                        ShowProducts();
                        break;
                    case 3:
                        CalculateStatistics();
                        break;
                    case 0:
                        Console.WriteLine("\nПрограма завершена.");
                        exit = true;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Невірний вибір!");
                        Console.ResetColor();
                        break;
                }

                if (!exit)
                {
                    Pause();
                }
            }
        }

        static void InputProducts()
        {
            Console.Clear();
            Console.WriteLine("--- Введення даних про 5 товарів ---");
            
            for (int i = 0; i < products.Length; i++)
            {
                Console.WriteLine($"\n>> Введіть дані для товару №{i + 1}:");
                int id = 0;
                double price = 0.0;
                int quantity = 0;
                
                do 
                {
                    Console.Write("ID (ціле число): ");
                    string idInput = Console.ReadLine();
                    if (!int.TryParse(idInput, out id) || id <= 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Помилка вводу. ID має бути додатним цілим числом.");
                        Console.ResetColor();
                    }
                } while (id <= 0);
                
                Console.Write("Назва: ");
                string name = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(name))
                {
                    name = $"Товар_{i + 1}";
                }

                do 
                {
                    Console.Write("Ціна (грн): ");
                    string priceInput = Console.ReadLine();
                    if (!double.TryParse(priceInput, NumberStyles.Any, CultureInfo.InvariantCulture, out price) || price < 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Помилка вводу. Ціна має бути додатним числом.");
                        Console.ResetColor();
                    }
                } while (price < 0);

                do 
                {
                    Console.Write("Кількість (ціле число): ");
                    string qtyInput = Console.ReadLine();
                    if (!int.TryParse(qtyInput, out quantity) || quantity < 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Помилка вводу. Кількість має бути цілим числом >= 0.");
                        Console.ResetColor();
                    }
                } while (quantity < 0);

                products[i] = new Product(id, name, price, quantity);
            }

            isDataLoaded = true;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nДані про 5 товарів успішно збережено!");
            Console.ResetColor();
        }

        static void ShowProducts()
        {
            Console.Clear();
            Console.WriteLine("--- СПИСОК ТОВАРІВ ---");

            if (!isDataLoaded)
            {
                Console.WriteLine("Спочатку завантажте дані (Опція 1).");
                return;
            }

            Console.WriteLine("-----------------------------------------------------------------");
            Console.WriteLine("| ID   | Назва           | Ціна (грн) | Кількість |");
            Console.WriteLine("-----------------------------------------------------------------");
            
            foreach (var product in products)
            {
                product.Display();
            }
            Console.WriteLine("-----------------------------------------------------------------");
        }

        static void CalculateStatistics()
        {
            Console.Clear();
            Console.WriteLine("--- ОБЧИСЛЕННЯ СТАТИСТИКИ ---");

            if (!isDataLoaded)
            {
                Console.WriteLine("Дані не завантажені. Обчислення неможливе.");
                return;
            }

            double totalSum = 0;
            double sumOfPrices = 0;
            int countValidProducts = 0;
            int countExpensive = 0;
            double minPrice = double.MaxValue;
            double maxPrice = double.MinValue;
            string cheapestProduct = "N/A";

            for (int i = 0; i < products.Length; i++)
            {
                Product p = products[i];

                if (p.Price <= 0 || p.Quantity <= 0)
                {
                    Console.WriteLine($"\nПропущено товар '{p.Name}' через нульову/від'ємну ціну чи кількість.");
                    continue;
                }

                totalSum += p.Price * p.Quantity;
                sumOfPrices += p.Price;
                countValidProducts++;

                if (p.Price > 50.00)
                {
                    countExpensive++;
                }

                if (p.Price < minPrice)
                {
                    minPrice = p.Price;
                    cheapestProduct = p.Name;
                }
                if (p.Price > maxPrice)
                {
                    maxPrice = p.Price;
                }
            }
            
            double averagePrice = countValidProducts > 0 ? sumOfPrices / countValidProducts : 0;
            
            Console.WriteLine("\n-------------------------------------------------");
            Console.WriteLine("РЕЗУЛЬТАТИ ОБЧИСЛЕНЬ:");
            Console.WriteLine("-------------------------------------------------");
            Console.WriteLine($"Загальна вартість усіх товарів: **{totalSum:F2} грн**");
            Console.WriteLine($"Середня ціна товару (враховано {countValidProducts} шт.): **{averagePrice:F2} грн**");
            Console.WriteLine($"Товарів дорожче 50 грн: **{countExpensive} шт.**");
            Console.WriteLine($"Найдешевший товар: **{cheapestProduct} ({minPrice:F2} грн)**");
            Console.WriteLine($"Найдорожча ціна: **{maxPrice:F2} грн**");

            Console.WriteLine("\n--- Використання Math (додатково) ---");
            Console.WriteLine($"Корінь квадратний із Загальної суми: **{Math.Sqrt(totalSum):F2}**");
            Console.WriteLine($"Середня ціна в 3-й степені (Math.Pow): **{Math.Pow(averagePrice, 3):F2}**");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутися до меню...");
            Console.ReadKey();
        }
    }
}