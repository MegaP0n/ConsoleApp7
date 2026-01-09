using System;

class Program
{
    // Событие для уведомления о завершении генерации чисел
    private static ManualResetEventSlim generationCompleted = new ManualResetEventSlim(false);

    // Файлы для записи
    private const string NumbersFile = "numbers.txt";
    private const string SumFile = "sums.txt";
    private const string ProductFile = "products.txt";

    static void Main(string[] args)
    {
        Console.WriteLine("=== Генерация и обработка пар чисел ===\n");

        // Запуск потоков
        Thread generatorThread = new Thread(GenerateNumberPairs);
        Thread sumThread = new Thread(CalculateSums);
        Thread productThread = new Thread(CalculateProducts);

        generatorThread.Start();
        sumThread.Start();
        productThread.Start();

        // Ожидание завершения всех потоков
        generatorThread.Join();
        sumThread.Join();
        productThread.Join();

        Console.WriteLine("\nВсе операции завершены!");
        Console.WriteLine($"Числа сохранены в: {NumbersFile}");
        Console.WriteLine($"Суммы сохранены в: {SumFile}");
        Console.WriteLine($"Произведения сохранены в: {ProductFile}");

        // Показываем содержимое файлов
        ShowFileContents(NumbersFile, "Сгенерированные пары чисел:");
        ShowFileContents(SumFile, "Суммы пар:");
        ShowFileContents(ProductFile, "Произведения пар:");
    }

    static void GenerateNumberPairs()
    {
        Console.WriteLine("Поток 1: Начало генерации чисел...");

        Random random = new Random();
        List<string> pairs = new List<string>();

        for (int i = 0; i < 10; i++)
        {
            int a = random.Next(1, 100);
            int b = random.Next(1, 100);
            pairs.Add($"{a} {b}");

            Console.WriteLine($"Поток 1: Сгенерирована пара {i + 1}: {a}, {b}");
            Thread.Sleep(200); 
        }

        File.WriteAllLines(NumbersFile, pairs);

        Console.WriteLine("Поток 1: Генерация завершена. Сигнализируем другим потокам...");

        generationCompleted.Set();
    }

    static void CalculateSums()
    {
        Console.WriteLine("Поток 2: Ожидание завершения генерации...");

        generationCompleted.Wait();

        Console.WriteLine("Поток 2: Начало вычисления сумм...");

        Random random = new Random();
        List<string> sums = new List<string>();

        for (int i = 0; i < 10; i++)
        {
            int a = random.Next(1, 100);
            int b = random.Next(1, 100);
            int sum = a + b;
            sums.Add($"{a} + {b} = {sum}");

            Console.WriteLine($"Поток 2: Вычислена сумма: {a} + {b} = {sum}");
            Thread.Sleep(150);

        }

        File.WriteAllLines(SumFile, sums);
        Console.WriteLine("Поток 2: Вычисление сумм завершено.");
    }

    static void CalculateProducts()
    {
        Console.WriteLine("Поток 3: Ожидание завершения генерации...");

        generationCompleted.Wait();

        Console.WriteLine("Поток 3: Начало вычисления произведений...");

        Random random = new Random();
        List<string> products = new List<string>();

        for (int i = 0; i < 10; i++)
        {
            int a = random.Next(1, 100);
            int b = random.Next(1, 100);
            int sum = a + b;
            products.Add($"{a} + {b} = {sum}");

            Console.WriteLine($"Поток 2: Вычислено произведение: {a} + {b} = {sum}");
            Thread.Sleep(150);

        }

        File.WriteAllLines(ProductFile, products);
        Console.WriteLine("Поток 3: Вычисление произведений завершено.");
    }

    // Вспомогательный метод для отображения содержимого файлов
    static void ShowFileContents(string filename, string title)
    {
        Console.WriteLine($"\n{title}");
        if (File.Exists(filename))
        {
            string[] lines = File.ReadAllLines(filename);
            foreach (string line in lines)
            {
                Console.WriteLine($"  {line}");
            }
        }
        else
        {
            Console.WriteLine("  Файл не найден!");
        }
    }
}
