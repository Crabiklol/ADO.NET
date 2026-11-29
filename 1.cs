using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp1
{
    //  МОДЕЛИ 

    public enum CargoCategory
    {
        Standard,      
        Perishable,    
        Hazardous,    
        Fragile        
    }

    public class Cargo
    {
        public int Id { get; private set; }
        public string Article { get; private set; }
        public string Name { get; private set; }
        public double Weight { get; private set; }
        public double Volume { get; private set; }
        public CargoCategory Category { get; private set; }
        public DateTime ArrivalDate { get; private set; }

        public Cargo(int id, string article, string name, double weight,
                     double volume, CargoCategory category, DateTime? arrivalDate = null)
        {
            if (weight < 0)
                throw new ArgumentException("Вес не может быть отрицательным.");
            if (volume < 0)
                throw new ArgumentException("Объём не может быть отрицательным.");
            if (string.IsNullOrWhiteSpace(article))
                throw new ArgumentException("Артикул не может быть пустым.");
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Наименование не может быть пустым.");

            Id = id;
            Article = article.Trim();
            Name = name.Trim();
            Weight = weight;
            Volume = volume;
            Category = category;
            ArrivalDate = arrivalDate ?? DateTime.Now;
        }

        public override string ToString() =>
            $"[{Id}] {Article} | {Name} | {Weight:F2} кг | {Volume:F2} м³ | " +
            $"{Category} | {ArrivalDate:yyyy-MM-dd HH:mm}";
    }

    // ХРАНИЛИЩЕ

    public class LocalStorage
    {
        private readonly List<Cargo> _cargoes = new List<Cargo>();
        private int _nextId = 1;

        public Cargo Add(string article, string name, double weight,
                         double volume, CargoCategory category)
        {
            var cargo = new Cargo(_nextId++, article, name, weight, volume, category);
            _cargoes.Add(cargo);
            return cargo;
        }

        public bool Remove(int id)
        {
            var cargo = _cargoes.FirstOrDefault(c => c.Id == id);
            if (cargo == null) return false;
            return _cargoes.Remove(cargo);
        }

        public IReadOnlyList<Cargo> GetAll() => _cargoes.AsReadOnly();

        public Cargo GetById(int id) =>
            _cargoes.FirstOrDefault(c => c.Id == id);

        public IReadOnlyList<Cargo> GetByCategory(CargoCategory category) =>
            _cargoes.Where(c => c.Category == category).ToList().AsReadOnly();

        public IReadOnlyList<Cargo> GetByArticle(string article)
        {
            if (string.IsNullOrWhiteSpace(article))
                return new List<Cargo>().AsReadOnly();

            return _cargoes
                .Where(c => c.Article.Equals(article.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                .ToList()
                .AsReadOnly();
        }
    }

    // ТОЧКА ВХОДА

    class Program
    {
        private static readonly LocalStorage Storage = new LocalStorage();

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("╔══════════════════════════════════════════╗");
                Console.WriteLine("║   СКЛАД — Система управления грузами     ║");
                Console.WriteLine("╠══════════════════════════════════════════╣");
                Console.WriteLine("║  1. Приём груза                          ║");
                Console.WriteLine("║  2. Выдача груза                         ║");
                Console.WriteLine("║  3. Инвентаризация (все грузы)           ║");
                Console.WriteLine("║  4. Поиск по артикулу                    ║");
                Console.WriteLine("║  5. Фильтр по категории                  ║");
                Console.WriteLine("║  6. Выход                                ║");
                Console.WriteLine("╚══════════════════════════════════════════╝");
                Console.Write("\nВаш выбор: ");

                var key = Console.ReadKey();
                Console.WriteLine();

                try
                {
                    switch (key.KeyChar)
                    {
                        case '1': ReceiveCargo(); break;
                        case '2': IssueCargo(); break;
                        case '3': Inventory(); break;
                        case '4': SearchByArticle(); break;
                        case '5': FilterByCategory(); break;
                        case '6': running = false; break;
                        default:
                            Console.WriteLine(" Неверный пункт меню.");
                            Pause();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n Ошибка: {ex.Message}");
                    Pause();
                }
            }
        }

        private static void ReceiveCargo()
        {
            Console.WriteLine("\n── Приём нового груза ──");
            Console.Write("Артикул: ");
            var article = Console.ReadLine() ?? "";

            Console.Write("Наименование: ");
            var name = Console.ReadLine() ?? "";

            Console.Write("Вес (кг): ");
            var weight = double.Parse(Console.ReadLine() ?? "0");

            Console.Write("Объём (м³): ");
            var volume = double.Parse(Console.ReadLine() ?? "0");

            Console.WriteLine("Категория:");
            Console.WriteLine("  1. Стандартный");
            Console.WriteLine("  2. Скоропортящийся");
            Console.WriteLine("  3. Опасный");
            Console.WriteLine("  4. Хрупкий");
            Console.Write("Выбор: ");
            var catChoice = int.Parse(Console.ReadLine() ?? "1");

            var category = catChoice switch
            {
                1 => CargoCategory.Standard,
                2 => CargoCategory.Perishable,
                3 => CargoCategory.Hazardous,
                4 => CargoCategory.Fragile,
                _ => throw new ArgumentException("Неверная категория")
            };

            var cargo = Storage.Add(article, name, weight, volume, category);
            Console.WriteLine($"\n Груз принят: {cargo}");
            Pause();
        }

        private static void IssueCargo()
        {
            Console.WriteLine("\n── Выдача груза ──");
            Console.Write("Введите ID груза: ");
            var id = int.Parse(Console.ReadLine() ?? "0");

            if (Storage.Remove(id))
                Console.WriteLine("\n Груз успешно выдан со склада.");
            else
                Console.WriteLine("\n Груз с таким ID не найден.");

            Pause();
        }

        private static void Inventory()
        {
            Console.WriteLine("\n── Инвентаризация склада ──\n");
            var list = Storage.GetAll();

            if (list.Count == 0)
            {
                Console.WriteLine("Склад пуст.");
                Pause();
                return;
            }

            PrintCargoTable(list);
            Pause();
        }

        private static void SearchByArticle()
        {
            Console.WriteLine("\n── Поиск по артикулу ──");
            Console.Write("Артикул: ");
            var article = Console.ReadLine() ?? "";

            var found = Storage.GetByArticle(article);
            if (found.Count == 0)
            {
                Console.WriteLine(" Грузы с таким артикулом не найдены.");
            }
            else
            {
                Console.WriteLine();
                PrintCargoTable(found);
            }
            Pause();
        }

        private static void FilterByCategory()
        {
            Console.WriteLine("\n── Фильтр по категории ──");
            Console.WriteLine("  1. Стандартный");
            Console.WriteLine("  2. Скоропортящийся");
            Console.WriteLine("  3. Опасный");
            Console.WriteLine("  4. Хрупкий");
            Console.Write("Выбор: ");
            var catChoice = int.Parse(Console.ReadLine() ?? "1");

            var category = catChoice switch
            {
                1 => CargoCategory.Standard,
                2 => CargoCategory.Perishable,
                3 => CargoCategory.Hazardous,
                4 => CargoCategory.Fragile,
                _ => throw new ArgumentException("Неверная категория")
            };

            var found = Storage.GetByCategory(category);
            if (found.Count == 0)
            {
                Console.WriteLine("❗ Грузов данной категории на складе нет.");
            }
            else
            {
                Console.WriteLine();
                PrintCargoTable(found);
            }
            Pause();
        }

        private static void PrintCargoTable(IReadOnlyList<Cargo> list)
        {
            Console.WriteLine($"{"ID",-5} {"Артикул",-12} {"Наименование",-20} " +
                              $"{"Вес,кг",-9} {"Объём,м³",-10} {"Категория",-16} " +
                              $"{"Дата поступления",-19}");
            Console.WriteLine(new string('-', 105));

            foreach (var c in list)
            {
                Console.WriteLine($"{c.Id,-5} {c.Article,-12} {c.Name,-20} " +
                                  $"{c.Weight,-9:F2} {c.Volume,-10:F2} {c.Category,-16} " +
                                  $"{c.ArrivalDate:yyyy-MM-dd HH:mm}");
            }

            Console.WriteLine(new string('-', 105));
            Console.WriteLine($"Всего позиций: {list.Count}");
        }

        private static void Pause()
        {
            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }
}
