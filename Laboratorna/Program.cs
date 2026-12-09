using System;
using System.Globalization;
using System.Text;

namespace VetClinic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Налаштування кодування для коректного виведення українських символів
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool running = true;

            // Головний цикл застосунку працює доки користувач не обере вихід (0)
            while (running)
            {
                Console.WriteLine("=== Ветеринарна клініка ===");
                Console.WriteLine("1 — довідка про програму");
                Console.WriteLine("2 — табулювання вартості прийому за вагою тварини");
                Console.WriteLine("3 — таблиця прийомів лікарів за днями");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");

                // Читаємо вибір як рядок щоб програма не падала від літер або порожнього Enter
                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;

                    case "2":
                        ShowCostTable();
                        Pause();
                        break;

                    case "3":
                        Console.WriteLine("Поки не зроблено.");
                        Pause();
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("До побачення.");
                        break;

                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        // Пауза перед поверненням до головного меню та очищення екрана
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }

        // Безпечне читання дробового числа (підтримує і крапку, і кому)
        static bool TryReadDouble(string prompt, out double value)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
            return double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        //Довідка про тему, сутність, довідник і перелік полів
        static void ShowAbout()
        {
            Console.WriteLine("=== Довідка про програму ===");
            Console.WriteLine("Тема №6: Ветеринарна клініка");
            Console.WriteLine("Головна сутність: прийом (місткість сховища — 100 записів)");
            Console.WriteLine("Довідник: вид тварини (int код, string назва, bool чи_активний)");
            Console.WriteLine();
            Console.WriteLine("Поля головної сутності (8 полів):");
            Console.WriteLine("  1. int номер           — унікальний номер запису (призначає програма)");
            Console.WriteLine("  2. string кличка       — кличка тварини");
            Console.WriteLine("  3. int код_виду        — код виду тварини з довідника");
            Console.WriteLine("  4. string власник      — прізвище та ім'я власника");
            Console.WriteLine("  5. DateTime дата       — дата прийому");
            Console.WriteLine("  6. string діагноз      — причина звернення / діагноз");
            Console.WriteLine("  7. double вартість     — вартість прийому у гривнях");
            Console.WriteLine("  8. bool вакциновано    — чи зроблено вакцинацію (так/ні)");
            Console.WriteLine();
            Console.WriteLine("Підсумкова величина: загальна вартість прийомів за період.");
        }

        // Пункт 2: Табулювання вартості лікування залежно від ваги тварини
        static void ShowCostTable()
        {
            const double baseVisit = 350.0;     // Базовий огляд, грн
            const double extendedVisit = 600.0; // Розширений прийом (з аналізами), грн
            const double drugPerKg = 45.0;      // Вартість препарату за 1 кг ваги, грн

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

            // Додаємо 1e-9 
            for (double weight = from; weight <= to + 1e-9; weight += step)
            {
                double baseCost = baseVisit + weight * drugPerKg;
                double extCost = extendedVisit + weight * drugPerKg;
                Console.WriteLine($"{weight,12:F2}{baseCost,16:F2}{extCost,19:F2}");
            }
        }
    }
}