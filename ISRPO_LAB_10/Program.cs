using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;
namespace ISRPO_LAB_10
{
    internal class Program
    {
        delegate void MessageHandler(string message);

        delegate void Test(int message); // Сначала нужно синициализировать деленат, тип данных что будут передоваться в методе должны совподать с параметрами деленгата!!!
        static async Task Main(string[] args)
        {
            //var test = new { a = "50", b = 50, c = false};
            //Console.WriteLine($"{test.a},{test.b},{test.c}");

            // Создание списка анонимных объектов (товаров)
            //var products = new[]
            //{
            //    new { Name = "Молоко", Price = 59.99, Category = "Продукты" },
            //    new { Name = "Ноутбук", Price = 49990.00, Category = "Электроника" },
            //    new { Name = "Щётка для зубов", Price = 120.50, Category = "Гигиена" }
            //};
            //// Вывод данных
            //Console.WriteLine("Список товаров:");
            //foreach (var product in products)
            //{
            //    Console.WriteLine($"{product.Name} ({product.Category}) - {product.Price} P");
            //}

            //MessageHandler handler = delegate (string mes)
            //{
            //    Console.WriteLine(mes);
            //};
            //handler("hello world!");

            //Test test = delegate (int test) // Создать экзепляр делегата и указать в параметрах что будут получать метод, и в скобках написать тело метода!!!
            //{
            //    Console.WriteLine(test*test);
            //};
            //test(2);

            //ShowMessage("hello!", delegate (string mes)
            //{
            //    Console.WriteLine(mes);
            //});
            //static void ShowMessage(string message, MessageHandler handler)
            //{
            //    handler(message);
            //}

            //static void Main(string[] args)
            //{
            //    // 1. Через метод
            //    int Square(int x)
            //    {
            //        return x * x;
            //    }
            //    Console.WriteLine(Square(5));
            //    // 2. То же самое через лямбду
            //    Func<int, int> square = x => x * x;
            //    Console.WriteLine(square(5)); // 25
            //}

            //Func<int, string> numberToWord = num =>
            //{
            //    switch (num)
            //    {
            //        case 1: return "один";
            //        case 2: return "два";
            //        default: return "много";
            //    }

            //};
            //Console.WriteLine(numberToWord(2)); // "два"

            //List<ISoundMaker> soundMakers = new List<ISoundMaker> { new Cat(), new Phone() };
            //foreach (var item in soundMakers)
            //{
            //    item.MakeSound(); // Вызовется своя реализация для каждого объект
            //}

            //Duck duck = new Duck();
            //((IFlier)duck).Fly(); // Утка летит!
            //((ISwimmer)duck).Swim(); // Утка плывёт!

            //Arena arena = new();
            //arena.AddUnit(new Warrior("ParHap"));
            //arena.AddUnit(new Mage("Гендальф"));
            //arena.AddUnit(new Archer("Легопас"));
            //arena.StartBattle();

            //Console.WriteLine("1. Включили чайник...");
            //// Запускаем оба действия параллельно
            //Task boilTask = BoilWaterAsync();
            //Task sliceTask = SliceLemonAsync();

            //// Идём, пока обе задачи завершатся
            //await Task.WhenAll(boilTask, sliceTask);

            //Console.WriteLine("4. Завариваем чай с лимоном!");

            //Console.WriteLine("Начинаем готовить ужин...");
            //// Вызываем асинхронный метод и ждём его завершения
            //await CookDinnerAsync();
            //Console.WriteLine("Ужин готов!");

            //foreach (int number in GenerateNumbers())
            //{
            //    Console.WriteLine($"Получено число: {number}");
            //}

            //foreach (var step in WaitCoroutine())
            //{
            //    Console.WriteLine(step);
            //    Thread.Sleep(1000); // имитируем "ожидание" как в Unity
            //}
            //Console.WriteLine("Готово (корутина)!");

            //List<int> numbers = new List<int> { 5, 2, 9, 4, 7, 3, 8, 23, 45, 12, 34, 13, 98, 67, 56, 99 };
            //List<int> evenNumbers = new List<int>();
            //foreach (var num in numbers)
            //{
            //    if (num % 2 == 0)
            //        evenNumbers.Add(num);
            //}
            //List<int> multiplied = new List<int>();
            //foreach (var num in evenNumbers)
            //{
            //    multiplied.Add(num * 10);
            //}
            //multiplied.Sort((a, b) => b.CompareTo(a));

            //Console.WriteLine("Результат (без LINQ):");
            //foreach (var num in multiplied)
            //{
            //    Console.WriteLine(num);
            //}

            //var result = numbers
            //    .Where(n => n % 2 == 0) // 1. Фильтрация чётных
            //    .Select(n => n * 10) // 2. Умножение на 10
            //    .OrderByDescending(n => n); // 3. Сортировка по убыванию

            //// 4. Вывод
            //Console.WriteLine("Результат (с LINQ):");
            //foreach (var num in result)
            //{
            //    Console.WriteLine(num);
            //}

            //var student = new[]
            //{
            //    new { Name = "Nikita", Age = 18, Group = "ISP" },
            //    new { Name = "Nikita", Age = 18, Group = "ISP" },
            //    new { Name = "Nikita", Age = 18, Group = "ISP" },
            //    new { Name = "Nikita", Age = 18, Group = "ISP" },
            //    new { Name = "Nikita", Age = 18, Group = "ISP" }
            //};

            //foreach (var item in student)
            //{
            //    Console.WriteLine($"{item.Name},{item.Age},{item.Group}");
            //}

            //List<int> num = new List<int> { 1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20};
            //List<int> chet = num.FindAll(n => n%2 == 0);
            //List<int> tri = num.FindAll(n => n % 3 == 0);
            //foreach (int i in chet)
            //{
            //    Console.WriteLine(i);
            //}
            //Console.WriteLine();
            //foreach (int i in tri)
            //{
            //    Console.WriteLine(i);
            //}

            ////Manager test = new();
            //test.AddUnit(new Book());
            //test.AddUnit(new Magazne());
            //test.AddUnit(new Book());
            //test.AddUnit(new Book());
            //test.AddUnit(new Magazne());
            //test.Priint();

            //List<string> test = new List<string> { "Москва","Волгоград","Калинград","Казань","Ставрополь","Уфа","Нижний Новгород"};
            //var res1 = test.Where(test => test.StartsWith("K"));

            //foreach (var i in res1)
            //{
            //    Console.WriteLine(i);
            //}
            //Console.WriteLine();
            //var res2 = test.OrderByDescending(n => n);
            //foreach (var i in res2)
            //{
            //    Console.WriteLine(i);
            //}
            //Console.WriteLine();
            //var res3 = test.Where(test => test.Length > 6);
            //foreach (var i in res3)
            //{
            //    Console.WriteLine(i);
            //}
            //Console.WriteLine("Ждём данные…");
            //Console.WriteLine(await GetDataAsing());
            //Console.WriteLine("Данные получены!");

            var university = new University();

            university.AddPers(new Teacher("Петров И.С.", "Информатика", 15));
            university.AddPers(new Teacher("Сидорова М.В.", "Математика", 10));
            university.AddPers(new Teacher("Иванов А.А.", "Физика", 20));
            university.AddPers(new Teacher("Козлова Е.П.", "Информатика", 8));

            Console.WriteLine("Загрузка студентов...");
            var students = await University.LoadStudentAsync();
            university.Linq_Stubents();

            university.Linq_Teachers("Информатика");
            university.Linq_Teachers("Математика");

            university.SortOnName();

        }
        public static async Task<int> GetDataAsing()
        {
            await Task.Delay(2000);
            return 2;
        }
        //static IEnumerable<string> WaitCoroutine()
        //{
        //    yield return "Ждём... 1 секунда";
        //    yield return "Ждём... 2 секунда";
        //}
        //static IEnumerable<int> GenerateNumbers()
        //{
        //    Console.WriteLine("Начинаем генерацию...");
        //    yield return 1;

        //    Console.WriteLine("Пауза...");
        //    yield return 2;

        //    Console.WriteLine("И ещё раз...");
        //    yield return 3;

        //    Console.WriteLine("Готово!");
        //}
        //public static async Task CookDinnerAsync()
        //{
        //    // Запускаем задачи параллельно
        //    Task<string> soupTask = MakeSoupAsync();
        //    Task<string> saladTask = MakeSaladAsync();
        //    // Ожидаем завершения всех задач
        //    string soup = await soupTask;
        //    string salad = await saladTask;

        //    Console.WriteLine($"Готово: {soup} и {salad}");
        //}
        //public static async Task<string> MakeSoupAsync()
        //{
        //    Console.WriteLine("Havanw варить суп...");
        //    await Task.Delay(3000);
        //    return "Суп";
        //}
        //public static async Task<string> MakeSaladAsync()
        //{
        //    Console.WriteLine("Havanw резать салат...");
        //    await Task.Delay(1000);
        //    return "Салат";
        //}
        //static async Task BoilWaterAsync()
        //{
        //    Console.WriteLine("2. Кипятим воду (ждём 3 секунды)...");
        //    await Task.Delay(3000); // Асинхронная пауза
        //    Console.WriteLine("....вода закипела!");
        //}
        //static async Task SliceLemonAsync()
        //{
        //    Console.WriteLine("3. Ремем лимон (ждём 2 секунды)...");
        //    await Task.Delay(2000);
        //    Console.WriteLine("....лимон порезан!");
        //}

    }
}
//public interface ISoundMaker
//{
//    void MakeSound(); // Метод без реализации
//}
//public class Cat : ISoundMaker
//{
//    public void MakeSound()
//    {
//        Console.WriteLine("Mяy!");
//    }
//}
//public class Phone : ISoundMaker
//{
//    public void MakeSound()
//    {
//        Console.WriteLine("Дзынь-Дзынь!");
//    }
//}
//public interface INamed
//{
//    string Name { get; set; } // Свойство
//}

//public class Book : INamed
//{
//    public string Name { get; set; }
//}
//public interface IFlier
//{
//    void Fly();
//}
//public interface ISwimmer
//{
//    void Swim();
//}
//public class Duck : IFlier, ISwimmer
//{
//    public void Fly() => Console.WriteLine("Утка летит!");
//    public void Swim() => Console.WriteLine("Утка плывёт!");
//}
