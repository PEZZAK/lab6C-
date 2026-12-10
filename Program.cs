using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab6
{
    /// <summary>
    /// Точка входа в программу, демонстрирующая решения всех заданий лабораторной работы.
    /// </summary>
    public static class Program
    {
        /// <summary>
        /// Главный метод программы.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        public static void Main(string[] args)
        {
            Console.WriteLine("=== Задание 1. Калькулятор ===");
            Task1Demo();

            Console.WriteLine();
            Console.WriteLine("=== Задание 2. Расширяющие методы ===");
            Task2Demo();

            Console.WriteLine();
            Console.WriteLine("=== Задание 3. Анонимные типы ===");
            Task3Demo();

            Console.WriteLine();
            Console.WriteLine("=== Задание 4. Кот ===");
            Task4Demo();

            Console.WriteLine();
            Console.WriteLine("=== Задание 5. Дроби ===");
            Task5Demo();
        }

        /// <summary>
        /// Демонстрация задания 1: базовый делегат и делегат как параметр.
        /// </summary>
        private static void Task1Demo()
        {
            MathOperation add = Calculator.Add;
            MathOperation subtract = Calculator.Subtract;
            MathOperation multiply = Calculator.Multiply;

            Console.Write("Введите первое целое число: ");
            int a = ReadInt();

            Console.Write("Введите второе целое число: ");
            int b = ReadInt();

            Console.WriteLine($"Сложение: {a} + {b} = {Evaluate(() => add(a, b))}");
            Console.WriteLine($"Вычитание: {a} - {b} = {Evaluate(() => subtract(a, b))}");
            Console.WriteLine($"Умножение: {a} * {b} = {Evaluate(() => multiply(a, b))}");

            Console.WriteLine($"Calculate(add): {Evaluate(() => Calculator.Calculate(a, b, add))}");
            Console.WriteLine($"Calculate(subtract): {Evaluate(() => Calculator.Calculate(a, b, subtract))}");
            Console.WriteLine($"Calculate(multiply): {Evaluate(() => Calculator.Calculate(a, b, multiply))}");
        }

        /// <summary>
        /// Демонстрация задания 2: расширяющие методы для строки и коллекции.
        /// </summary>
        private static void Task2Demo()
        {
            Console.Write("Введите строку для проверки на палиндром: ");
            string inputString = Console.ReadLine() ?? string.Empty;

            Console.WriteLine($"\"{inputString}\" — палиндром? {inputString.IsPalindrome()}");

            Console.WriteLine("Введите числа для коллекции (через пробел):");
            string[] numbersStr = (Console.ReadLine() ?? string.Empty).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            List<int> numbers = numbersStr
                .Where(s => int.TryParse(s, out _))
                .Select(s => int.Parse(s))
                .ToList();

            Console.WriteLine($"Сумма чётных чисел в коллекции: {Evaluate(() => numbers.SumEven())}");
        }

        /// <summary>
        /// Демонстрация задания 3: анонимные типы.
        /// </summary>
        private static void Task3Demo()
        {
            Book book = ReadBook();
            var shortInfo = new { book.Title, book.Author };
            Console.WriteLine($"\nАнонимный тип (без года): Title = {shortInfo.Title}, Author = {shortInfo.Author}");

            Console.WriteLine("\nГенерация 5 случайных координат (анонимный тип):");
            Random random = new Random();
            var coordinates = new[]
            {
                new { X = random.Next(0, 100), Y = random.Next(0, 100) },
                new { X = random.Next(0, 100), Y = random.Next(0, 100) },
                new { X = random.Next(0, 100), Y = random.Next(0, 100) },
                new { X = random.Next(0, 100), Y = random.Next(0, 100) },
                new { X = random.Next(0, 100), Y = random.Next(0, 100) }
            };

            int i;
            for (i = 0; i < coordinates.Length; i++)
            {
                Console.WriteLine($"Точка {i + 1}: X = {coordinates[i].X}, Y = {coordinates[i].Y}");
            }
        }

        /// <summary>
        /// Демонстрация задания 4: кот, интерфейс мяуканья и подсчёт мяуканий.
        /// </summary>
        private static void Task4Demo()
        {
            Console.WriteLine("--- 1. Создание кота Барсика и мяуканье 1, а затем 3 раза ---");
            Cat barsik = new Cat("Барсик");
            Console.WriteLine(barsik);
            barsik.Meow();
            barsik.Meow(3);

            Console.WriteLine("\n--- 2. Мяуканье N раз (ввод пользователя) ---");
            Cat secondCat = ReadCat("Введите имя второго кота: ");

            Console.Write($"Сколько раз коту {secondCat.Name} помяукать (N)? Введите N: ");
            int n = ReadInt();
            while (n <= 0)
            {
                Console.Write("N должно быть больше нуля. Введите N заново: ");
                n = ReadInt();
            }

            secondCat.Meow(n);

            Console.WriteLine("\n--- 3. Метод, принимающий мяукающих (массив интерфейсов) ---");
            IMeowable[] meowables = { new Cat("Мурка"), new Cat("Васька"), new Dog("Шарик") };
            MeowHelper.MeowAll(meowables);

            Console.WriteLine("\n--- 4. Подсчёт мяуканий (MeowHelper.MeowsCare) ---");
            Cat countingCat = new Cat("Рыжик");
            MeowCounter counter = new MeowCounter(countingCat);
            MeowHelper.MeowsCare(counter);
            Console.WriteLine($"Кот {countingCat.Name} мяукал {counter.Count} раз (ожидается 5)");
        }

        /// <summary>
        /// Демонстрация задания 5: дроби.
        /// </summary>
        private static void Task5Demo()
        {
            Console.WriteLine("Создание первой дроби:");
            Fraction f1 = ReadFraction();

            Console.WriteLine("Создание второй дроби:");
            Fraction f2 = ReadFraction();

            Console.WriteLine("Создание третьей дроби:");
            Fraction f3 = ReadFraction();

            Console.WriteLine();
            Console.WriteLine($"{f1} + {f2} = {Evaluate(() => f1 + f2)}");
            Console.WriteLine($"{f1} - {f2} = {Evaluate(() => f1 - f2)}");
            Console.WriteLine($"{f1} * {f2} = {Evaluate(() => f1 * f2)}");
            Console.WriteLine($"{f1} / {f2} = {Evaluate(() => f1 / f2)}");

            Console.Write("Введите целое число для операций с первой дробью: ");
            int num = ReadInt();
            Console.WriteLine($"{f1} + {num} = {Evaluate(() => f1 + num)}");
            Console.WriteLine($"{f1} - {num} = {Evaluate(() => f1 - num)}");
            Console.WriteLine($"{f1} * {num} = {Evaluate(() => f1 * num)}");
            Console.WriteLine($"{f1} / {num} = {Evaluate(() => f1 / num)}");
            Console.WriteLine($"{num} + {f1} = {Evaluate(() => num + f1)}");
            Console.WriteLine($"{num} - {f1} = {Evaluate(() => num - f1)}");
            Console.WriteLine($"{num} * {f1} = {Evaluate(() => num * f1)}");
            Console.WriteLine($"{num} / {f1} = {Evaluate(() => num / f1)}");

            Console.WriteLine($"({f1} + {f2}) / {f3} - 5 = {Evaluate(() => (f1 + f2) / f3 - 5)}");

            Console.WriteLine();
            Console.WriteLine($"Сравнение {f1} и {f2}: {f1.Equals(f2)}");
            Fraction clone = (Fraction)f1.Clone();
            Console.WriteLine($"Клон {f1} = {clone}. Равны? {f1.Equals(clone)}");

            Console.WriteLine("\nКэшированная дробь:");
            CachedFraction cached = new CachedFraction(f1.Numerator, f1.Denominator);
            Console.WriteLine($"Дробь {cached}: вещ. значение = {cached.GetDecimalValue()}");
            Console.WriteLine($"Повторное получение из кэша: {cached.GetDecimalValue()}");
            cached.SetNumerator(f2.Numerator);
            Console.WriteLine($"После SetNumerator({f2.Numerator}): дробь {cached}, вещ. значение = {cached.GetDecimalValue()}");
        }

        /// <summary>
        /// Выполняет вычисление и возвращает результат строкой; при переполнении или делении на ноль
        /// возвращает текст ошибки, чтобы программа не завершалась аварийно.
        /// </summary>
        /// <typeparam name="T">Тип результата вычисления.</typeparam>
        /// <param name="operation">Вычисляемое выражение.</param>
        /// <returns>Строковое представление результата или сообщение об ошибке.</returns>
        private static string Evaluate<T>(Func<T> operation)
        {
            try
            {
                return Convert.ToString(operation()) ?? string.Empty;
            }
            catch (Exception ex) when (ex is OverflowException || ex is DivideByZeroException)
            {
                return $"ошибка ({ex.Message})";
            }
        }

        /// <summary>
        /// Вспомогательный метод для безопасного ввода целого числа с консоли.
        /// </summary>
        /// <returns>Введенное целое число.</returns>
        private static int ReadInt()
        {
            int result;
            string input;

            while (true)
            {
                input = Console.ReadLine() ?? string.Empty;
                if (int.TryParse(input, out result))
                {
                    return result;
                }

                Console.Write("Некорректный ввод. Введите целое число: ");
            }
        }

        /// <summary>
        /// Запрашивает у пользователя данные книги, пока они не окажутся корректными.
        /// </summary>
        /// <returns>Созданная книга.</returns>
        private static Book ReadBook()
        {
            Book? book = null;
            string title;
            string author;
            int year;

            while (book == null)
            {
                Console.Write("Введите название книги: ");
                title = Console.ReadLine() ?? string.Empty;

                Console.Write("Введите автора: ");
                author = Console.ReadLine() ?? string.Empty;

                Console.Write("Введите год издания: ");
                year = ReadInt();

                book = TryCreateBook(title, author, year);
            }

            return book;
        }

        /// <summary>
        /// Пытается создать книгу; при некорректных данных выводит сообщение и возвращает <c>null</c>.
        /// </summary>
        /// <param name="title">Название.</param>
        /// <param name="author">Автор.</param>
        /// <param name="year">Год издания.</param>
        /// <returns>Книга или <c>null</c>, если данные некорректны.</returns>
        private static Book? TryCreateBook(string title, string author, int year)
        {
            try
            {
                return new Book(title, author, year);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message} Повторите ввод.");
                return null;
            }
        }

        /// <summary>
        /// Запрашивает у пользователя имя кота, пока оно не окажется корректным.
        /// </summary>
        /// <param name="prompt">Приглашение к вводу.</param>
        /// <returns>Созданный кот.</returns>
        private static Cat ReadCat(string prompt)
        {
            Cat? cat = null;

            while (cat == null)
            {
                Console.Write(prompt);
                cat = TryCreateCat(Console.ReadLine() ?? string.Empty);
            }

            return cat;
        }

        /// <summary>
        /// Пытается создать кота; при некорректном имени выводит сообщение и возвращает <c>null</c>.
        /// </summary>
        /// <param name="name">Имя кота.</param>
        /// <returns>Кот или <c>null</c>, если имя некорректно.</returns>
        private static Cat? TryCreateCat(string name)
        {
            try
            {
                return new Cat(name);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message} Повторите ввод.");
                return null;
            }
        }

        /// <summary>
        /// Запрашивает у пользователя числитель и знаменатель, пока дробь не удастся создать.
        /// </summary>
        /// <returns>Созданная дробь.</returns>
        private static Fraction ReadFraction()
        {
            Fraction? fraction = null;
            int numerator;
            int denominator;

            while (fraction == null)
            {
                Console.Write("Введите числитель: ");
                numerator = ReadInt();

                Console.Write("Введите знаменатель (не 0): ");
                denominator = ReadInt();

                fraction = TryCreateFraction(numerator, denominator);
            }

            return fraction;
        }

        /// <summary>
        /// Пытается создать дробь; при некорректных данных выводит сообщение и возвращает <c>null</c>.
        /// </summary>
        /// <param name="numerator">Числитель.</param>
        /// <param name="denominator">Знаменатель.</param>
        /// <returns>Дробь или <c>null</c>, если данные некорректны.</returns>
        private static Fraction? TryCreateFraction(int numerator, int denominator)
        {
            try
            {
                return new Fraction(numerator, denominator);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is OverflowException)
            {
                Console.WriteLine($"Ошибка: {ex.Message} Повторите ввод.");
                return null;
            }
        }
    }
}