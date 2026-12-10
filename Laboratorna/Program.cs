using System;
using System.Globalization;
using System.Text;

namespace VetClinic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            // Масив вартостей прийомів і лічильник оголошені локально в Main (без static-полів класу)
            const int Capacity = 100;
            double[] visitCosts = new double[Capacity];
            int visitCount = 0;

            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2": ShowCostTable(); Pause(); break;
                    case "3": ShowVisitsTable(); Pause(); break;
                    case "4":
                        double newCost = ReadDouble("Введіть вартість прийому, грн (0..50000): ", 0.0, 50000.0);
                        AddVisitCost(visitCosts, ref visitCount, newCost, Capacity);
                        Console.WriteLine($"Кількість записів у Main після додавання: {visitCount}");
                        Pause();
                        break;
                    case "5":
                        PrintVisitCosts(visitCosts, visitCount);
                        Pause();
                        break;
                    case "6":
                        PrintVisitCosts(visitCosts, visitCount);
                        if (FindMaxVisitCost(visitCosts, visitCount, out double maxCost, out int maxIndex))
                        {
                            CalculateStatistics(visitCosts, visitCount, out double totalSum, out double avgCost);
                            Console.WriteLine();
                            Console.WriteLine($"Кількість прийомів:       {visitCount}");
                            Console.WriteLine($"Загальна виручка:         {totalSum:F2} грн");
                            Console.WriteLine($"Середня вартість прийому: {avgCost:F2} грн");
                            Console.WriteLine($"Найдорожчий прийом:       #{maxIndex + 1} ({maxCost:F2} грн)");
                        }
                        else
                        {
                            Console.WriteLine("Статистика недоступна: масив порожній.");
                        }
                        Pause();
                        break;
                    case "7":
                        DemonstrateValueVsReference();
                        Pause();
                        break;
                    case "8":
                        PrintVisitCosts(visitCosts, visitCount);
                        int numberToRemove = ReadInt($"Введіть номер запису для видалення (1..{Capacity}): ", 1, Capacity);
                        RemoveAt(visitCosts, ref visitCount, numberToRemove - 1);
                        Console.WriteLine($"Кількість записів у Main після видалення: {visitCount}");
                        Pause();
                        break;
                    case "0": running = false; Console.WriteLine("До побачення."); break;
                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        // Виведення головного меню застосунку
        static void ShowMenu()
        {
            Console.WriteLine("=== Ветеринарна клініка ===");
            Console.WriteLine("1 — довідка про програму");
            Console.WriteLine("2 — табулювання вартості прийому за вагою тварини");
            Console.WriteLine("3 — таблиця прийомів лікарів за днями");
            Console.WriteLine("4 — додати вартість прийому");
            Console.WriteLine("5 — показати всі вартості прийомів");
            Console.WriteLine("6 — показати статистику прийомів");
            Console.WriteLine("7 — дослід: значимий і посилальний типи");
            Console.WriteLine("8 — видалити вартість прийому за номером");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        // Пауза перед поверненням до меню та очищення екрана
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }

        // Безпечне читання дробового числа в межах [min; max] із повтором при помилці
        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim().Replace(',', '.');

                if (!double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                {
                    Console.WriteLine("Помилка: введено не число. Спробуйте ще раз.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min:F2} до {max:F2}. Спробуйте ще раз.");
                    continue;
                }

                return value;
            }
        }

        // Безпечне читання цілого числа в межах [min; max] із повтором при помилці
        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();

                if (!int.TryParse(input, out int value))
                {
                    Console.WriteLine("Помилка: введено не ціле число. Спробуйте ще раз.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}. Спробуйте ще раз.");
                    continue;
                }

                return value;
            }
        }

        // Пункт 1: Довідка про тему, сутність, довідник і перелік полів
        static void ShowAbout()
        {
            Console.WriteLine("=== Довідка про програму ===");
            Console.WriteLine("Тема №6: Ветеринарна клініка");
            Console.WriteLine("Головна сутність: Прийом (місткість сховища — 100 записів)");
            Console.WriteLine("Довідник: вид тварини (int код, string назва, bool чи_активний)");
            Console.WriteLine();
            Console.WriteLine("Поля головної сутності (8 полів):");
            Console.WriteLine("  1. int номер       — унікальний номер запису (призначає програма)");
            Console.WriteLine("  2. string кличка   — кличка тварини");
            Console.WriteLine("  3. int код_виду    — код виду тварини з довідника");
            Console.WriteLine("  4. string власник  — прізвище та ім'я власника");
            Console.WriteLine("  5. string лікар    — прізвище та ім'я лікаря");
            Console.WriteLine("  6. DateTime дата   — дата прийому");
            Console.WriteLine("  7. double вартість — вартість прийому у гривнях");
            Console.WriteLine("  8. bool щеплений   — чи щеплена тварина (так/ні)");
            Console.WriteLine();
            Console.WriteLine("Підсумкова величина: загальна виручка і частка щеплених.");
        }

        // Обчислення вартості прийому за вагою тварини (лише рахує й повертає значення)
        static double CalculateVisitCost(double baseFee, double weight, double drugPerKg)
        {
            return baseFee + weight * drugPerKg;
        }

        // Обчислення модельної кількості прийомів лікаря за день (лише рахує й повертає значення)
        static int CalculateDailyVisits(int doctorNumber, int dayNumber)
        {
            return 4 + (doctorNumber * 2 + dayNumber) % 7;
        }

        // Пункт 2: Запит параметрів через ReadDouble і виклик табулювання
        static void ShowCostTable()
        {
            Console.WriteLine("=== Табулювання вартості прийому за вагою тварини ===\n");

            double from = ReadDouble("Початкова вага тварини, кг (0,5..100): ", 0.5, 100.0);
            double to = ReadDouble($"Кінцева вага тварини, кг ({from + 0.5:F1}..150): ", from + 0.5, 150.0);
            double step = ReadDouble($"Крок табулювання, кг (0,1..{to - from:F2}): ", 0.1, to - from);

            PrintCostTable(from, to, step);
        }

        // Табулювання вартості прийому як окремий метод із трьома параметрами
        static void PrintCostTable(double from, double to, double step)
        {
            if (from <= 0 || to <= from || step <= 0)
            {
                Console.WriteLine("Некоректні межі або крок табулювання.");
                return;
            }

            const double baseVisit = 350.0;
            const double extendedVisit = 600.0;
            const double drugPerKg = 45.0;

            Console.WriteLine();
            Console.WriteLine($"Базовий огляд: {baseVisit:F2} грн, розширений: {extendedVisit:F2} грн, препарат: {drugPerKg:F2} грн/кг");
            Console.WriteLine($"{"Вага (кг)",12}{"Базовий (грн)",16}{"Розширений (грн)",19}");
            Console.WriteLine(new string('-', 47));

            for (double weight = from; weight <= to + 1e-9; weight += step)
            {
                double baseCost = CalculateVisitCost(baseVisit, weight, drugPerKg);
                double extCost = CalculateVisitCost(extendedVisit, weight, drugPerKg);
                Console.WriteLine($"{weight,12:F2}{baseCost,16:F2}{extCost,19:F2}");
            }
        }

        // Пункт 3: Запит розмірів через ReadInt і виклик побудови таблиці
        static void ShowVisitsTable()
        {
            Console.WriteLine("=== Таблиця кількості прийомів лікарів за днями ===\n");

            int rows = ReadInt("Введіть кількість лікарів (1..20): ", 1, 20);
            int cols = ReadInt("Введіть кількість днів (1..14): ", 1, 14);

            PrintVisitsTable(rows, cols);
        }

        // Побудова двовимірної таблиці прийомів із підсумками по рядках і стовпцях
        static void PrintVisitsTable(int rows, int cols)
        {
            if (rows <= 0 || cols <= 0)
            {
                Console.WriteLine("Нема чого виводити.");
                return;
            }

            int[] colTotals = new int[cols];
            int grandTotal = 0;

            Console.WriteLine();
            Console.Write($"{"Лікар",-12}");
            for (int col = 1; col <= cols; col++)
            {
                Console.Write($"{$"День {col}",9}");
            }
            Console.WriteLine($"{"Разом",10}");

            string separator = new string('-', 12 + cols * 9 + 10);
            Console.WriteLine(separator);

            for (int row = 1; row <= rows; row++)
            {
                int rowTotal = 0;
                Console.Write($"{$"Лікар #{row}",-12}");

                for (int col = 1; col <= cols; col++)
                {
                    int visits = CalculateDailyVisits(row, col);
                    Console.Write($"{visits,9}");
                    rowTotal += visits;
                    colTotals[col - 1] += visits;
                }

                grandTotal += rowTotal;
                Console.WriteLine($"{rowTotal,10}");
            }

            Console.WriteLine(separator);
            Console.Write($"{"Разом",-12}");
            for (int col = 0; col < cols; col++)
            {
                Console.Write($"{colTotals[col],9}");
            }
            Console.WriteLine($"{grandTotal,10}");
        }

        // Додавання нової вартості прийому в масив із передачею лічильника через ref
        static void AddVisitCost(double[] values, ref int count, double newValue, int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Місця в масиві більше немає (досягнуто місткості 100 записів).");
                return;
            }

            values[count] = newValue;
            count++;
            Console.WriteLine($"Вартість прийому {newValue:F2} грн додано під номером #{count}.");
        }

        // Видалення елемента за індексом зі зсувом решти елементів вліво та зменшенням ref-лічильника (Рівень Б)
        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Помилка: неправильний номер запису. Масив залишився без змін.");
                return;
            }

            double removedValue = values[index];

            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }

            values[count - 1] = 0;
            count--;
            Console.WriteLine($"Запис #{index + 1} ({removedValue:F2} грн) успішно видалено.");
        }

        // Виведення вмісту масиву до count у вигляді пронумерованої таблиці (без читання з клавіатури)
        static void PrintVisitCosts(double[] values, int count)
        {
            Console.WriteLine("=== Вартості прийомів у клініці ===");

            if (count == 0)
            {
                Console.WriteLine("Список прийомів порожній.");
                return;
            }

            Console.WriteLine($"{"№",4} | {"Вартість (грн)",16}");
            Console.WriteLine(new string('-', 23));

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,4} | {values[i],16:F2}");
            }
        }

        // Пошук найбільшої вартості та її індексу через два out-параметри (порожній набір оброблено окремо)
        static bool FindMaxVisitCost(double[] values, int count, out double maxValue, out int maxIndex)
        {
            if (count <= 0)
            {
                maxValue = 0;
                maxIndex = -1;
                return false;
            }

            maxValue = values[0];
            maxIndex = 0;

            for (int i = 1; i < count; i++)
            {
                if (values[i] > maxValue)
                {
                    maxValue = values[i];
                    maxIndex = i;
                }
            }

            return true;
        }

        // Обчислення суми та середньої вартості через два out-параметри із захистом від ділення на нуль
        static void CalculateStatistics(double[] values, int count, out double sum, out double average)
        {
            sum = 0;
            for (int i = 0; i < count; i++)
            {
                sum += values[i];
            }

            average = count > 0 ? sum / count : 0;
        }

        // Спроба змінити int-параметр без ref (змінюється лише копія всередині методу)
        static void TryIncreaseInt(int value)
        {
            value += 100;
            Console.WriteLine($"  Усередині TryIncreaseInt: value = {value}");
        }

        // Зміна елемента масиву (масив передається за посиланням, зміна залишається назовні)
        static void IncreaseFirstElement(int[] values)
        {
            if (values.Length > 0)
            {
                values[0] += 100;
                Console.WriteLine($"  Усередині IncreaseFirstElement: values[0] = {values[0]}");
            }
        }

        // Пункт 7: Демонстрація різниці між значимим і посилальним типом (Рівень А, п. 4)
        static void DemonstrateValueVsReference()
        {
            Console.WriteLine("=== Дослід: значимий тип (int) і посилальний тип (масив) ===\n");

            int singlePrice = 350;
            Console.WriteLine("1. Значимий тип int (без ref):");
            Console.WriteLine($"  До виклику:    singlePrice = {singlePrice}");
            TryIncreaseInt(singlePrice);
            Console.WriteLine($"  Після виклику: singlePrice = {singlePrice} (оригінал не змінився)\n");

            int[] prices = { 350, 500, 650 };
            Console.WriteLine("2. Посилальний тип int[] (масив):");
            Console.WriteLine($"  До виклику:    prices[0] = {prices[0]}");
            IncreaseFirstElement(prices);
            Console.WriteLine($"  Після виклику: prices[0] = {prices[0]} (елемент змінився назовні)");
        }
    }
}