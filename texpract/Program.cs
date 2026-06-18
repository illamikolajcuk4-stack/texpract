using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace texpract
{
    class Program
    {
        private static BidirectionalList list = new BidirectionalList();
        private static string filePath = "fitness_data.json";

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            SeedInitialData();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== МЕНЮ КЕРУВАННЯ АТД (ВАРІАНТ 17) ===");
                PrintListTable(list, "ПОТОЧНИЙ СТАН СПИСКУ");

                Console.WriteLine("1. Додати елемент в кінець списку");
                Console.WriteLine("2. Видалити елемент за індексом");
                Console.WriteLine("3. Змінити значення за індексом");
                Console.WriteLine("4. Пошук (В приміщенні > 300 калорій)");
                Console.WriteLine("5. Циклічний зсув трійок (0->1->2->0)");
                Console.WriteLine("6. Серіалізація списку у файл JSON");
                Console.WriteLine("7. Десеріалізація списку з файлу JSON");
                Console.WriteLine("0. Вихід");
                Console.Write("\nОберіть дію: ");

                string choice = Console.ReadLine();
                try
                {
                    switch (choice)
                    {
                        case "1": AddElementMenu(); break;
                        case "2": RemoveElementMenu(); break;
                        case "3": EditElementMenu(); break;
                        case "4": ExecuteSearch(); break;
                        case "5": ExecuteRotation(); break;
                        case "6": SerializeList(); break;
                        case "7": DeserializeList(); break;
                        case "0": return;
                        default:
                            Console.WriteLine("Невірний вибір. Натисніть клавішу...");
                            Console.ReadKey();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\nОБРОБКА ВИКЛЯТКУ: {ex.Message}");
                    Console.ResetColor();
                    Console.WriteLine("Натисніть будь-яку клавішу...");
                    Console.ReadKey();
                }
            }
        }

        private static void SeedInitialData()
        {
            list.AddLast(new FitnessActivity(ActivityType.Yoga, 150, false));
            list.AddLast(new FitnessActivity(ActivityType.Running, 450, true));
            list.AddLast(new FitnessActivity(ActivityType.GymWorkout, 520, false));
            list.AddLast(new FitnessActivity(ActivityType.Swimming, 400, false));
            list.AddLast(new FitnessActivity(ActivityType.Pilates, 280, false));
            list.AddLast(new FitnessActivity(ActivityType.Cycling, 600, true));
        }

        private static void PrintListTable(BidirectionalList targetList, string title)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n--- {title} (Кількість: {targetList.Count}) ---");
            Console.ResetColor();
            Console.WriteLine(new string('-', 60));
            Console.WriteLine($"| {"Індекс",-6} | {"Тип активності",-16} | {"Калорії",-8} | {"На повітрі",-10} |");
            Console.WriteLine(new string('-', 60));

            targetList.ResetIterator();
            FitnessActivity item;
            int idx = 0;
            while ((item = targetList.GetNext()) != null)
            {
                Console.WriteLine($"| {idx,-6} | {item.Type,-16} | {item.CaloriesBurned,-8} | {(item.IsOutdoor ? "Так" : "Ні"),-10} |");
                idx++;
            }
            Console.WriteLine(new string('-', 60));
        }

        private static int ReadInteger(string prompt, int min, int max)
        {
            int val;
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out val) && val >= min && val <= max)
                    return val;
                Console.WriteLine($"Помилка введення! Потрібно число від {min} до {max}.");
            }
        }

        private static void AddElementMenu()
        {
            Console.WriteLine("\nВведіть дані нової активності:");
            Console.WriteLine("0-Running, 1-Cycling, 2-Swimming, 3-Yoga, 4-GymWorkout, 5-Pilates");
            int typeIdx = ReadInteger("Оберіть тип (номер): ", 0, 5);
            int calories = ReadInteger("Введіть спалені калорії: ", 0, 5000);

            Console.Write("На свіжому повітрі? (1 - Так, 0 - Ні): ");
            bool outdoor = Console.ReadLine() == "1";

            list.AddLast(new FitnessActivity((ActivityType)typeIdx, calories, outdoor));
            Console.WriteLine("\nЕлемент додано.");
            Console.ReadKey();
        }

        private static void RemoveElementMenu()
        {
            if (list.Count == 0)
            {
                Console.WriteLine("\nСписок порожній.");
                Console.ReadKey();
                return;
            }

            int index = ReadInteger($"Введіть індекс для видалення (0..{list.Count - 1}): ", 0, list.Count - 1);
            list.RemoveAt(index);
            Console.WriteLine("\nЕлемент видалено.");
            Console.ReadKey();
        }

        private static void EditElementMenu()
        {
            if (list.Count == 0)
            {
                Console.WriteLine("\nСписок порожній.");
                Console.ReadKey();
                return;
            }

            int index = ReadInteger($"Введіть індекс (0..{list.Count - 1}): ", 0, list.Count - 1);

            Console.WriteLine("\nВведіть нові дані:");
            int typeIdx = ReadInteger("Оберіть тип (0..5): ", 0, 5);
            int calories = ReadInteger("Введіть спалені калорії: ", 0, 5000);
            Console.Write("На свіжому повітрі? (1 - Так, 0 - Ні): ");
            bool outdoor = Console.ReadLine() == "1";

            list[index] = new FitnessActivity((ActivityType)typeIdx, calories, outdoor);
            Console.WriteLine("\nЗначення змінено.");
            Console.ReadKey();
        }

        private static void ExecuteSearch()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nРезультати пошуку (В приміщенні та калорії > 300):");
            Console.ResetColor();

            List<FitnessActivity> results = list.SearchIndoorHighCalorie();

            if (results.Count == 0)
            {
                Console.WriteLine("Збігів не знайдено.");
            }
            else
            {
                Console.WriteLine(new string('=', 45));
                foreach (var item in results)
                {
                    Console.WriteLine($"| {item.Type,-16} | {item.CaloriesBurned,-8} | {(item.IsOutdoor ? "Так" : "Ні"),-8} |");
                }
                Console.WriteLine(new string('=', 45));
            }
            Console.ReadKey();
        }

        private static void ExecuteRotation()
        {
            if (list.Count < 3)
            {
                Console.WriteLine("\nДля операції потрібно мінімум 3 елементи.");
                Console.ReadKey();
                return;
            }

            BidirectionalList rotatedList = list.GetRotatedTripletsList();
            PrintListTable(rotatedList, "НОВИЙ СПИСОК ПІСЛЯ ЗСУВУ ТРІЙОК");
            Console.ReadKey();
        }

        private static void SerializeList()
        {
            List<FitnessActivity> rawData = new List<FitnessActivity>();
            list.ResetIterator();
            FitnessActivity item;
            while ((item = list.GetNext()) != null) rawData.Add(item);

            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(rawData, options);
            File.WriteAllText(filePath, jsonString);

            Console.WriteLine($"\nЗбережено у файл: {Path.GetFullPath(filePath)}");
            Console.ReadKey();
        }

        private static void DeserializeList()
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"\nФайл не знайдено.");
                Console.ReadKey();
                return;
            }

            string jsonString = File.ReadAllText(filePath);
            List<FitnessActivity> rawData = JsonSerializer.Deserialize<List<FitnessActivity>>(jsonString);

            list.Clear();
            foreach (var item in rawData) list.AddLast(item);

            Console.WriteLine("\nДані відновлено.");
            Console.ReadKey();
        }
    }
}