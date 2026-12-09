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

        // Допоміжний метод для читання дробового числа
        static bool TryReadDouble(string prompt, out double value)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
            return double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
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

        // Пункт 2: Табулювання вартості лікування залежно від ваги тварини
        static void ShowCostTable()
        {
            const double baseVisit = 350.0;
            const double extendedVisit = 600.0;
            const double drugPerKg = 45.0;

            Console.WriteLine("=== Табулювання вартості прийому за вагою тварини ===");
            Console.WriteLine($"Базовий огляд: {baseVisit:F2} грн, розширений: {extendedVisit:F2} грн, препарат: {drugPerKg:F2} грн/кг\n");

            if (!TryReadDouble("Початкова вага тварини, кг (наприклад, 2): ", out double from) || from <= 0)
            {
                Console.WriteLine("Помилка: початкова вага має бути додатним числом.");
                return;
            }

            if (!TryReadDouble("Кінцева вага тварини, кг (наприклад, 20): ", out double to) || to <= from)
            {
                Console.WriteLine("Помилка: кінцева вага має бути більшою за початкову.");
                return;
            }

            if (!TryReadDouble("Крок табулювання, кг (наприклад, 2.25): ", out double step) || step <= 0)
            {
                Console.WriteLine("Помилка: крок має бути додатним числом (більшим за 0).");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"{"Вага (кг)",12}{"Базовий (грн)",16}{"Розширений (грн)",19}");
            Console.WriteLine(new string('-', 47));

            for (double weight = from; weight <= to + 1e-9; weight += step)
            {
                double baseCost = baseVisit + weight * drugPerKg;
                double extCost = extendedVisit + weight * drugPerKg;
                Console.WriteLine($"{weight,12:F2}{baseCost,16:F2}{extCost,19:F2}");
            }
        }

        // Пункт 3: Таблиця з двома входами (лікарі × дні) + підсумки
        static void ShowVisitsTable()
        {
            Console.WriteLine("=== Таблиця кількості прийомів лікарів за днями ===\n");

            Console.Write("Введіть кількість лікарів (рядків, наприклад, 4): ");
            if (!int.TryParse(Console.ReadLine(), out int rows) || rows <= 0)
            {
                Console.WriteLine("Помилка: кількість лікарів має бути цілим числом, більшим за 0.");
                return;
            }

            Console.Write("Введіть кількість днів (стовпців, наприклад, 5): ");
            if (!int.TryParse(Console.ReadLine(), out int cols) || cols <= 0)
            {
                Console.WriteLine("Помилка: кількість днів має бути цілим числом, більшим за 0.");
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
                    int visits = 4 + (row * 2 + col) % 7;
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
    }
}