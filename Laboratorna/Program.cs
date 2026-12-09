using System;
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

            // Головний цикл застосунку: працює доки користувач не обере вихід (0)
            while (running)
            {
                Console.WriteLine("=== Ветеринарна клініка ===");
                Console.WriteLine("1 — довідка про програму");
                Console.WriteLine("2 — табулювання вартості прийому за вагою тварини");
                Console.WriteLine("3 — таблиця прийомів лікарів за днями");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");

                // Читаємо вибір як рядок, щоб програма не падала від літер або порожнього Enter
                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;

                    case "2":
                        Console.WriteLine("Поки не зроблено.");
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

        // Пункт 1: Довідка про тему, сутність, довідник і перелік полів
        // ЗВІР ПОЛЯ ТА ПІДСУМКОВУ ВЕЛИЧИНУ ЗІ СВОЇМ РЯДКОМ У ДОКУМЕНТІ «НАСКРІЗНИЙ ПРОЄКТ З ОПАМ»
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
    }
}