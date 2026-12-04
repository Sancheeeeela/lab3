using System;
using System.Diagnostics;
using System.IO;
using System.Drawing;
using System.Runtime.InteropServices;

class Program
{
    static Random random = new Random();

    [DllImport("winmm.dll", SetLastError = true)]
    static extern bool PlaySound(string pszSound, IntPtr hmod, uint fdwSound);

    const uint SND_ASYNC = 0x0001;
    const uint SND_FILENAME = 0x00020000;
    const uint SND_NODEFAULT = 0x0002;

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        bool exit = false;

        while (!exit)
        {
            int menuChoice = 1;
            bool menuSelected = false;

            while (!menuSelected)
            {
                Console.Clear();

                Console.WriteLine("===== МЕНЮ =====");
                Console.WriteLine();

                Console.WriteLine(menuChoice == 1
                    ? "> 1. Отгадай ответ"
                    : "  1. Отгадай ответ");

                Console.WriteLine(menuChoice == 2
                    ? "> 2. Об авторе"
                    : "  2. Об авторе");

                Console.WriteLine(menuChoice == 3
                    ? "> 3. Сортировка массива"
                    : "  3. Сортировка массива");

                Console.WriteLine(menuChoice == 4
                    ? "> 4. Выход"
                    : "  4. Выход");

                Console.WriteLine();
                Console.WriteLine("Используйте стрелки вверх/вниз и Enter.");

                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.UpArrow)
                {
                    menuChoice--;

                    if (menuChoice < 1)
                        menuChoice = 4;
                }
                else if (key.Key == ConsoleKey.DownArrow)
                {
                    menuChoice++;

                    if (menuChoice > 4)
                        menuChoice = 1;
                }
                else if (key.Key == ConsoleKey.Enter)
                {
                    menuSelected = true;
                }
            }

            switch (menuChoice)
            {
                case 1:
                    GuessAnswer();
                    break;

                case 2:
                    AboutAuthor();
                    break;

                case 3:
                    SortArrayMenu();
                    break;

                case 4:
                    exit = ExitProgram();
                    break;
            }
        }

        Console.WriteLine("Программа завершена.");
    }

    static int ReadInt(string message, int min, int max)
    {
        int number;

        while (true)
        {
            Console.Write(message);

            if (int.TryParse(Console.ReadLine(), out number) && number >= min && number <= max)
            {
                return number;
            }

            Console.Beep(500, 300);
            Console.WriteLine($"Ошибка! Введите целое число от {min} до {max}.");
        }
    }

    static double ReadDouble(string message)
    {
        double number;

        while (true)
        {
            Console.Write(message);

            if (double.TryParse(Console.ReadLine(), out number) && !double.IsNaN(number) && !double.IsInfinity(number))
            {
                return number;
            }

            Console.Beep(500, 300);
            Console.WriteLine("Ошибка! Введите корректное число.");
        }
    }

    static double CalculateFunction(double a, double b)
    {
        const double p = Math.PI;

        double a3 = Math.Pow(a, 3);
        double b5 = Math.Pow(b, 5);

        double ssin = Math.Sin((a3 + b5) / (2 * p));
        double ccos = Math.Cbrt(Math.Cos(a + b));

        return ssin + ccos;
    }

    static void GuessAnswer()
    {
        Console.Clear();

        Console.WriteLine("===== ОТГАДАЙ ОТВЕТ =====");
        Console.WriteLine();

        double a, b;

        Console.Write("Введите значение переменной a: ");
        while (!double.TryParse(Console.ReadLine(), out a) || double.IsInfinity(a))
        {
            Console.Write("Ошибка! Введите корректное число для a: ");
        }

        Console.Write("Введите значение переменной b: ");
        while (!double.TryParse(Console.ReadLine(), out b) || double.IsInfinity(b))
        {
            Console.Write("Ошибка! Введите корректное число для b: ");
        }
        
        double result = CalculateFunction(a, b);

        if (double.IsNaN(result) || double.IsInfinity(result))
        {
            Console.WriteLine("Не удалось вычислить результат.");
            WaitForEnter();
            return;
        }

        result = Math.Round(result, 2);

        PlayGuessingGame(result);
    }

    static void PlayGuessingGame(double result)
    {
        int attempts = 3;
        bool win = false;

        while (attempts > 0 && !win)
        {
            double userAnswer = ReadDouble("Введите предполагаемый ответ: ");

            userAnswer = Math.Round(userAnswer, 2);
            attempts--;

            if (userAnswer == result)
            {
                Console.WriteLine();
                Console.WriteLine("Ответ верный!");
                Console.WriteLine("Вы выиграли!");

                PlayFileSound("67.wav");

                win = true;
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Ответ неверный!");

                Console.Beep(500, 300);

                if (attempts > 0)
                {
                    Console.WriteLine("Осталось попыток: " + attempts);
                }
                else
                {
                    Console.WriteLine("Попыток больше не осталось.");
                    Console.WriteLine("Вы проиграли!");
                    Console.WriteLine("Правильный ответ: " + result.ToString("F2"));
                }
            }
        }

        WaitForEnter();
    }

    static void PlayFileSound(string fileName)
    {
        try
        {
            string soundPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);

            if (File.Exists(soundPath))
            {
                PlaySound(soundPath, IntPtr.Zero, SND_ASYNC | SND_FILENAME | SND_NODEFAULT);
            }
            else
            {
                Console.Beep(800, 300);
                Console.WriteLine("Звуковой файл не найден: " + fileName);
            }
        }
        catch
        {
            Console.Beep(800, 300);
            Console.WriteLine("Не удалось воспроизвести звук.");
        }
    }

    static void DisplayPhotoInConsole(string fileName)
    {
        try
        {
            string photoPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                fileName
            );

            if (!File.Exists(photoPath))
            {
                Console.WriteLine("Фотография не найдена!");
                return;
            }

            int width = 120;
            int height = 60;

            using (Bitmap original = new Bitmap(photoPath))
            {
                double ratio = (double)original.Width / original.Height;

                width = Math.Min(width, Console.WindowWidth - 1);
                height = (int)(width / ratio / 2);

                using (Bitmap image = new Bitmap(original, width, height * 2))
                {
                    for (int y = 0; y < height * 2; y += 2)
                    {
                        for (int x = 0; x < width; x++)
                        {
                            Color top = image.GetPixel(x, y);
                            Color bottom = image.GetPixel(x, y + 1);

                            Console.Write($"\x1b[38;2;{top.R};{top.G};{top.B}m" + $"\x1b[48;2;{bottom.R};{bottom.G};{bottom.B}m▀");
                        }

                        Console.Write("\x1b[0m");
                        Console.WriteLine();
                    }
                }
            }

            Console.Write("\x1b[0m");
        }
        catch (Exception ex)
        {
            Console.Write("\x1b[0m");
            Console.WriteLine("Ошибка: " + ex.Message);
        }
    }

    static void AboutAuthor()
    {
        Console.Clear();

        Console.WriteLine("===== ОБ АВТОРЕ =====");
        Console.WriteLine();

        Console.WriteLine("ФИО: Юшковец Александр Андреевич");
        Console.WriteLine("Группа: 6101-090301D");
        Console.WriteLine("Лабораторная работа № 3");
        Console.WriteLine("Вариант 6");

        Console.WriteLine();
        Console.WriteLine("===== ФОТОГРАФИЯ АВТОРА =====");
        Console.WriteLine();

        DisplayPhotoInConsole("Foto.jpg");

        WaitForEnter();
    }

    static void SortArrayMenu()
    {
        Console.Clear();

        Console.WriteLine("===== СОРТИРОВКА МАССИВА =====");
        Console.WriteLine("Вариант 6: гномья сортировка и сортировка Шелла");
        Console.WriteLine();

        int n = ReadArrayLength();

        int[] original = CreateArray(n);

        Console.WriteLine("\nИсходный массив:");
        PrintArray(original);

        int[] gnomeArray = CopyArray(original);
        int[] shellArray = CopyArray(original);

        Stopwatch stopwatch = new Stopwatch();

        stopwatch.Start();
        GnomeSort(gnomeArray);
        stopwatch.Stop();

        double gnomeTime = stopwatch.Elapsed.TotalMilliseconds;

        stopwatch.Restart();
        ShellSort(shellArray);
        stopwatch.Stop();

        double shellTime = stopwatch.Elapsed.TotalMilliseconds;

        Console.WriteLine("\n===== РЕЗУЛЬТАТЫ =====");

        Console.WriteLine("\nПосле гномьей сортировки:");
        PrintArray(gnomeArray);

        Console.WriteLine("\nПосле сортировки Шелла:");
        PrintArray(shellArray);

        Console.WriteLine("\n===== ВРЕМЯ ВЫПОЛНЕНИЯ =====");

        Console.WriteLine($"Гномья сортировка: {gnomeTime:F6} мс");

        Console.WriteLine($"Сортировка Шелла: {shellTime:F6} мс");

        if (gnomeTime < shellTime)
        {
            Console.WriteLine("В этом запуске быстрее гномья сортировка.");
        }
        else if (shellTime < gnomeTime)
        {
            Console.WriteLine("В этом запуске быстрее сортировка Шелла.");
        }
        else
        {
            Console.WriteLine("Измеренное время сортировок одинаковое.");
        }

        Console.WriteLine();
        Console.WriteLine("Для небольших массивов время может быть слишком малым для точного сравнения.");

        WaitForEnter();
    }

    static int ReadArrayLength()
    {
        return ReadInt("Введите размер массива n: ", 1, 100000);
    }

    static int[] CreateArray(int n)
    {
        int[] array = new int[n];

        for (int i = 0; i < array.Length; i++)
        {
            array[i] = random.Next(-100, 101);
        }

        return array;
    }

    static int[] CopyArray(int[] source)
    {
        return (int[])source.Clone();
    }

    static void PrintArray(int[] array)
    {
        if (array.Length > 10)
        {
            Console.Beep(500, 300);

            Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");

            return;
        }

        for (int i = 0; i < array.Length; i++)
        {
            Console.Write(array[i] + " ");
        }

        Console.WriteLine();
    }

    static int[] GnomeSort(int[] array)
    {
        int i = 1;

        while (i < array.Length)
        {
            if (i == 0 || array[i] >= array[i - 1])
            {
                i++;
            }
            else
            {
                int temp = array[i];
                array[i] = array[i - 1];
                array[i - 1] = temp;

                i--;
            }
        }

        return array;
    }

    static int[] ShellSort(int[] array)
    {
        int n = array.Length;

        for (int gap = n / 2; gap > 0; gap /= 2)
        {
            for (int i = gap; i < n; i++)
            {
                int temp = array[i];
                int j = i;

                while (j >= gap && array[j - gap] > temp)
                {
                    array[j] = array[j - gap];
                    j -= gap;
                }

                array[j] = temp;
            }
        }

        return array;
    }

    static bool ExitProgram()
    {
        while (true)
        {
            Console.Write("Вы действительно хотите выйти? (д/н): ");

            string answer = (Console.ReadLine() ?? "").Trim().ToLower();

            if (answer == "д")
            {
                return true;
            }

            if (answer == "н")
            {
                return false;
            }

            Console.Beep(500, 300);

            Console.WriteLine("Ошибка! Введите только «д» или «н».");
        }
    }

    static void WaitForEnter()
    {
        Console.WriteLine();
        Console.WriteLine("Нажмите Enter, чтобы вернуться в меню.");
        Console.ReadLine();
    }
}