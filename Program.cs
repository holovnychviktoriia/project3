// Головнич Вікторія КН21
// Тема лабораторної роботи №3 - "Магазин побутової техніки"

using System;

namespace HomeAppliancesStore
{
    struct Product
    {
        public string Name;
        public double Price;
        public int Quantity;
        public string Category;
    }

    class Program
    {
        static Product[] products = new Product[5];
        static bool dataEntered = false;

        static void Main(string[] args)
        {
            Console.Title = "Магазин побутової техніки";
            
            string password = "admin";
            string inputPass;
            int attempts = 3;
            bool accessGranted = false;

            do
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("--- Система авторизації ---");
                Console.ResetColor();
                Console.Write($"Введіть пароль (спроб {attempts}): ");
                inputPass = Console.ReadLine();

                if (inputPass == password)
                {
                    accessGranted = true;
                    break;
                }
                else
                {
                    attempts--;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Невірний пароль!");
                    Console.ResetColor();
                    Console.ReadKey();
                }
            } while (attempts > 0);

            if (!accessGranted)
            {
                Console.WriteLine("\nСпроби вичерпано. Доступ заборонено.");
                return;
            }

            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n--- ГОЛОВНЕ МЕНЮ ---");
                Console.ResetColor();
                Console.WriteLine("1. Перегляд каталогу (базовий)");
                Console.WriteLine("2. Калькулятор покупки (Lab 1-2)");
                Console.WriteLine("3. Введення даних про товари (Масив)");
                Console.WriteLine("4. Статистика складу");
                Console.WriteLine("5. Інформація про магазин");
                Console.WriteLine("6. Налаштування");
                Console.WriteLine("0. Вихід");
                Console.Write("Ваш вибір: ");

                int choice;
                try
                {
                    choice = Convert.ToInt32(Console.ReadLine());
                }
                catch (FormatException)
                {
                    choice = -1;
                }

                switch (choice)
                {
                    case 1:
                        ShowProducts();
                        Console.ReadKey();
                        break;
                    case 2:
                        CalculatePurchase();
                        Console.ReadKey();
                        break;
                    case 3:
                        InputProductData();
                        Console.ReadKey();
                        break;
                    case 4:
                        ShowStatistics();
                        Console.ReadKey();
                        break;
                    case 5:
                        ShowShopInfo();
                        Console.ReadKey();
                        break;
                    case 6:
                        OpenSettings();
                        Console.ReadKey();
                        break;
                    case 0:
                        exit = true;
                        Console.WriteLine("Вихід з програми...");
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                        Console.ResetColor();
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void InputProductData()
        {
            Console.WriteLine("\n--- Введення даних про товари ---");
            for (int i = 0; i < products.Length; i++)
            {
                Console.WriteLine($"\nТовар №{i + 1}:");
                try
                {
                    Console.Write("Назва: ");
                    products[i].Name = Console.ReadLine();

                    Console.Write("Категорія: ");
                    products[i].Category = Console.ReadLine();

                    Console.Write("Ціна (грн): ");
                    products[i].Price = Convert.ToDouble(Console.ReadLine());
                    
                    if (products[i].Price < 0)
                    {
                        Console.WriteLine("Ціна не може бути від'ємною. Встановлено 0.");
                        products[i].Price = 0;
                    }

                    Console.Write("Кількість на складі: ");
                    products[i].Quantity = Convert.ToInt32(Console.ReadLine());
                }
                catch (FormatException)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Помилка формату даних! Запис пропущено.");
                    Console.ResetColor();
                    products[i].Name = "Невідомо";
                    products[i].Price = 0;
                }
            }
            dataEntered = true;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nДані успішно збережено!");
            Console.ResetColor();
        }

        static void ShowStatistics()
        {
            if (!dataEntered)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nДані відсутні! Спочатку виконайте пункт 3.");
                Console.ResetColor();
                return;
            }

            Console.WriteLine("\n--- Статистика складу ---");

            double totalValue = 0;
            double maxPrice = double.MinValue;
            double minPrice = double.MaxValue;
            int expensiveCount = 0;
            string mostExpensive = "";
            string cheapest = "";
            int countValid = 0;

            for (int i = 0; i < products.Length; i++)
            {
                if (products[i].Price <= 0)
                    continue;

                totalValue += products[i].Price * products[i].Quantity;
                countValid++;

                if (products[i].Price > maxPrice)
                {
                    maxPrice = products[i].Price;
                    mostExpensive = products[i].Name;
                }

                if (products[i].Price < minPrice)
                {
                    minPrice = products[i].Price;
                    cheapest = products[i].Name;
                }

                if (products[i].Price > 10000)
                {
                    expensiveCount++;
                }
            }

            Console.WriteLine($"Загальна вартість складу: {totalValue} грн");
            
            if (countValid > 0)
            {
                Console.WriteLine($"Середня вартість одиниці товару: {Math.Round(totalValue / countValid, 2)} грн");
                Console.WriteLine($"Найдорожчий товар: {mostExpensive} ({maxPrice} грн)");
                Console.WriteLine($"Найдешевший товар: {cheapest} ({minPrice} грн)");
                Console.WriteLine($"Кількість товарів дорожче 10000 грн: {expensiveCount}");
            }
            else
            {
                Console.WriteLine("Коректні товари відсутні.");
            }
        }

        static void ShowProducts()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n--- Каталог (Базовий) ---");
            Console.ResetColor();
            Console.WriteLine("1. Телевізор Samsung (15000 грн)");
            Console.WriteLine("2. Холодильник Bosch (22000 грн)");
            Console.WriteLine("3. Пральна машина LG (18500 грн)");
        }

        static void CalculatePurchase()
        {
            Console.WriteLine("\n--- Розрахунок покупки ---");
            
            double priceTv = 15000.00;
            double priceFridge = 22000.00;
            double priceWasher = 18500.00;

            try
            {
                Console.WriteLine("Введіть кількість телевізорів:");
                int countTv = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Введіть кількість холодильників:");
                int countFridge = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Введіть кількість пральних машин:");
                int countWasher = Convert.ToInt32(Console.ReadLine());

                double widthTv = 90; 
                double heightTv = 50; 
                double diagonal = Math.Sqrt(Math.Pow(widthTv, 2) + Math.Pow(heightTv, 2));

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Довідка: діагональ телевізорів = " + Math.Round(diagonal, 1) + " см");
                Console.ResetColor();

                double totalSum = (priceTv * countTv) + (priceFridge * countFridge) + (priceWasher * countWasher);

                Random rnd = new Random();
                int discountPercent = rnd.Next(1, 15);
                double discountAmount = totalSum * discountPercent / 100;
                double finalPrice = totalSum - discountAmount;

                Console.WriteLine("------------------------------");
                Console.WriteLine("Сума без знижки: " + totalSum + " грн");
                
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Знижка (" + discountPercent + "%): " + Math.Round(discountAmount, 2) + " грн");
                Console.WriteLine("ДО СПЛАТИ: " + Math.Round(finalPrice, 2) + " грн");
                Console.ResetColor();
            }
            catch (FormatException)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Помилка: введено некоректне значення кількості!");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Сталася помилка: " + ex.Message);
            }
        }

        static void ShowShopInfo()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\nФункція 'Інформація про магазин' знаходиться в розробці...");
            Console.ResetColor();
        }

        static void OpenSettings()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\nФункція 'Налаштування' знаходиться в розробці...");
            Console.ResetColor();
        }
    }
}