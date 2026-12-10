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

            // 8 паралельних масивів головної сутності «Прийом» (розвиток масиву з ЛР №9)
            const int Capacity = 100;
            int[] ids = new int[Capacity];
            string[] petNames = new string[Capacity];
            int[] speciesIds = new int[Capacity];
            string[] owners = new string[Capacity];
            string[] doctors = new string[Capacity];
            DateTime[] dates = new DateTime[Capacity];
            double[] costs = new double[Capacity];
            bool[] vaccinated = new bool[Capacity];

            int count = 0;
            int nextId = 1;

            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        PrintAllVisits(ids, petNames, speciesIds, owners, doctors, dates, costs, vaccinated, count);
                        Pause();
                        break;
                    case "2":
                        AddVisit(
                            ids, petNames, speciesIds, owners, doctors, dates, costs, vaccinated,
                            ref count, ref nextId, Capacity);
                        Pause();
                        break;
                    case "3":
                        SeedDemoData(
                            ids, petNames, speciesIds, owners, doctors, dates, costs, vaccinated,
                            ref count, ref nextId, Capacity);
                        Pause();
                        break;
                    case "4":
                        PrintAllVisits(ids, petNames, speciesIds, owners, doctors, dates, costs, vaccinated, count);
                        int numberToRemove = ReadInt($"Введіть номер рядка для видалення (1..{Capacity}): ", 1, Capacity);
                        RemoveAt(
                            ids, petNames, speciesIds, owners, doctors, dates, costs, vaccinated,
                            ref count, numberToRemove - 1);
                        Console.WriteLine($"Кількість записів у Main після видалення: {count}");
                        Pause();
                        break;
                    case "5":
                        PrintAllVisits(ids, petNames, speciesIds, owners, doctors, dates, costs, vaccinated, count);
                        if (FindMaxVisitCost(costs, count, out double maxCost, out int maxIndex))
                        {
                            CalculateStatistics(costs, count, out double totalSum, out double avgCost);
                            Console.WriteLine();
                            Console.WriteLine($"Кількість прийомів:       {count}");
                            Console.WriteLine($"Загальна виручка:         {totalSum:F2} грн");
                            Console.WriteLine($"Середня вартість прийому: {avgCost:F2} грн");
                            Console.WriteLine($"Найдорожчий прийом:       №{ids[maxIndex]} — {petNames[maxIndex]} ({maxCost:F2} грн)");
                        }
                        else
                        {
                            Console.WriteLine("Статистика недоступна: сховище порожнє.");
                        }
                        Pause();
                        break;
                    case "6": ShowCostTable(); Pause(); break;
                    case "7": ShowVisitsTable(); Pause(); break;
                    case "8": ShowAbout(); Pause(); break;
                    case "9": DemonstrateValueVsReference(); Pause(); break;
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
            Console.WriteLine("1 — показати всі записи");
            Console.WriteLine("2 — додати запис");
            Console.WriteLine("3 — заповнити тестовими даними (6 записів)");
            Console.WriteLine("4 — видалити запис за номером рядка");
            Console.WriteLine("5 — показати статистику прийомів");
            Console.WriteLine("6 — табулювання вартості прийому за вагою тварини");
            Console.WriteLine("7 — таблиця прийомів лікарів за днями");
            Console.WriteLine("8 — довідка про програму");
            Console.WriteLine("9 — дослід: значимий і посилальний типи");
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

        // Безпечне читання непорожнього рядка
        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();

                if (input.Length > 0)
                {
                    return input;
                }

                Console.WriteLine("Помилка: поле не може бути порожнім. Спробуйте ще раз.");
            }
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

        // Безпечне читання дати у форматі дд.мм.рррр
        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();

                if (DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out DateTime date)
                    && date.Year >= 2000 && date.Year <= 2100)
                {
                    return date;
                }

                Console.WriteLine("Помилка: введіть коректну дату у форматі дд.мм.рррр (наприклад, 15.04.2026).");
            }
        }

        // Безпечне читання логічного значення (так / ні)
        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim().ToLower();

                if (input == "так") return true;
                if (input == "ні") return false;

                Console.WriteLine("Помилка: введіть «так» або «ні». Спробуйте ще раз.");
            }
        }

        // Обчислення загальної виручки клініки (лише рахує й повертає число)
        static double CalculateTotalRevenue(double[] costs, int count)
        {
            double total = 0.0;
            for (int i = 0; i < count; i++)
            {
                total += costs[i];
            }

            return total;
        }

        // Обчислення частки щеплених тварин у відсотках із захистом від ділення на нуль
        static double CalculateVaccinatedPercent(bool[] vaccinated, int count)
        {
            if (count <= 0)
            {
                return 0.0;
            }

            int vaccinatedCount = 0;
            for (int i = 0; i < count; i++)
            {
                if (vaccinated[i])
                {
                    vaccinatedCount++;
                }
            }

            return (double)vaccinatedCount / count * 100.0;
        }

        // Виведення всіх записів таблицею та підсумкової величини під нею (перебір лише до count)
        static void PrintAllVisits(
            int[] ids, string[] petNames, int[] speciesIds, string[] owners,
            string[] doctors, DateTime[] dates, double[] costs, bool[] vaccinated, int count)
        {
            Console.WriteLine("=== Усі прийоми ветеринарної клініки ===\n");

            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine(
                $"{"№",4}  {"Кличка",-12} {"Вид",4}  {"Власник",-18} {"Лікар",-16} {"Дата",10}  {"Вартість",10}  {"Щепл.",6}");
            Console.WriteLine(new string('-', 91));

            for (int i = 0; i < count; i++)
            {
                string mark = vaccinated[i] ? "так" : "ні";
                string dateText = dates[i].ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
                Console.WriteLine(
                    $"{ids[i],4}  {petNames[i],-12} {speciesIds[i],4}  {owners[i],-18} {doctors[i],-16} {dateText,10}  {costs[i],10:F2}  {mark,6}");
            }

            Console.WriteLine(new string('-', 91));
            Console.WriteLine($"Записів: {count}.");

            double totalRevenue = CalculateTotalRevenue(costs, count);
            double vaccinatedPercent = CalculateVaccinatedPercent(vaccinated, count);
            Console.WriteLine($"Загальна виручка:  {totalRevenue:F2} грн");
            Console.WriteLine($"Частка щеплених:   {vaccinatedPercent:F1}%");
        }

        // Додавання повного запису прийому в 8 паралельних масивів
        static void AddVisit(
            int[] ids, string[] petNames, int[] speciesIds, string[] owners,
            string[] doctors, DateTime[] dates, double[] costs, bool[] vaccinated,
            ref int count, ref int nextId, int capacity)
        {
            if (count == capacity)
            {
                Console.WriteLine("Сховище заповнене (досягнуто місткості 100 записів). Видаліть зайві записи.");
                return;
            }

            Console.WriteLine("=== Додавання нового прийому ===\n");

            // Спершу збираємо всі поля в локальні змінні, щоб не залишити напівзаповнений запис
            string petName = ReadText("Кличка тварини: ");
            int speciesId = ReadInt("Код виду тварини (1 — собака, 2 — кіт, 3 — гризун, 4 — птах, 5 — інше): ", 1, 5);
            string owner = ReadText("Прізвище та ім'я власника: ");
            string doctor = ReadText("Прізвище та ім'я лікаря: ");
            DateTime date = ReadDate("Дата прийому (дд.мм.рррр): ");
            double cost = ReadDouble("Вартість прийому, грн (0..100000): ", 0.0, 100000.0);
            bool isVaccinated = ReadBool("Тварина щеплена? (так/ні): ");

            // Синхронний запис усіх 8 полів під індексом count; номер призначає програма
            ids[count] = nextId;
            petNames[count] = petName;
            speciesIds[count] = speciesId;
            owners[count] = owner;
            doctors[count] = doctor;
            dates[count] = date;
            costs[count] = cost;
            vaccinated[count] = isVaccinated;

            count++;
            nextId++;

            Console.WriteLine($"\nДодано прийом №{ids[count - 1]} ({petName}).");
        }

        // Заповнення сховища 6 готовими записами без запитань користувачу
        static void SeedDemoData(
            int[] ids, string[] petNames, int[] speciesIds, string[] owners,
            string[] doctors, DateTime[] dates, double[] costs, bool[] vaccinated,
            ref int count, ref int nextId, int capacity)
        {
            string[] demoPets = { "Рекс", "Мурка", "Сніжок", "Кеша", "Луна", "Бобік" };
            int[] demoSpecies = { 1, 2, 3, 4, 2, 1 };
            string[] demoOwners =
            {
                "Коваленко Іван", "Шевченко Олена", "Мельник Тарас",
                "Бондар Марія", "Ткаченко Олег", "Савченко Анна"
            };
            string[] demoDoctors =
            {
                "Петренко О.В.", "Іваненко С.М.", "Сидоренко К.П.",
                "Петренко О.В.", "Іваненко С.М.", "Сидоренко К.П."
            };
            DateTime[] demoDates =
            {
                new DateTime(2026, 3, 12), new DateTime(2026, 3, 14), new DateTime(2026, 3, 15),
                new DateTime(2026, 3, 18), new DateTime(2026, 3, 20), new DateTime(2026, 3, 22)
            };
            double[] demoCosts = { 650.0, 480.0, 350.0, 420.0, 920.0, 1180.0 };
            bool[] demoVaccinated = { true, true, false, false, true, true };

            int added = 0;

            for (int i = 0; i < demoPets.Length; i++)
            {
                if (count == capacity)
                {
                    Console.WriteLine("Сховище заповнене — частину тестових записів не додано.");
                    break;
                }

                ids[count] = nextId;
                petNames[count] = demoPets[i];
                speciesIds[count] = demoSpecies[i];
                owners[count] = demoOwners[i];
                doctors[count] = demoDoctors[i];
                dates[count] = demoDates[i];
                costs[count] = demoCosts[i];
                vaccinated[count] = demoVaccinated[i];

                count++;
                nextId++;
                added++;
            }

            Console.WriteLine($"Додано тестових записів: {added}. Усього у сховищі: {count}.");
        }

        // Видалення запису за індексом зі зсувом усіх 8 паралельних масивів вліво
        static void RemoveAt(
            int[] ids, string[] petNames, int[] speciesIds, string[] owners,
            string[] doctors, DateTime[] dates, double[] costs, bool[] vaccinated,
            ref int count, int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Помилка: неправильний номер запису. Масив залишився без змін.");
                return;
            }

            int removedId = ids[index];
            string removedPet = petNames[index];

            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                petNames[i] = petNames[i + 1];
                speciesIds[i] = speciesIds[i + 1];
                owners[i] = owners[i + 1];
                doctors[i] = doctors[i + 1];
                dates[i] = dates[i + 1];
                costs[i] = costs[i + 1];
                vaccinated[i] = vaccinated[i + 1];
            }

            ids[count - 1] = 0;
            petNames[count - 1] = "";
            speciesIds[count - 1] = 0;
            owners[count - 1] = "";
            doctors[count - 1] = "";
            dates[count - 1] = default;
            costs[count - 1] = 0;
            vaccinated[count - 1] = false;

            count--;
            Console.WriteLine($"Запис №{removedId} ({removedPet}) успішно видалено.");
        }

        // Пошук найбільшої вартості та її індексу через два out-параметри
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

        // Довідка про тему, сутність, довідник і перелік полів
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

        // Обчислення вартості прийому за вагою тварини
        static double CalculateVisitCost(double baseFee, double weight, double drugPerKg)
        {
            return baseFee + weight * drugPerKg;
        }

        // Обчислення модельної кількості прийомів лікаря за день
        static int CalculateDailyVisits(int doctorNumber, int dayNumber)
        {
            return 4 + (doctorNumber * 2 + dayNumber) % 7;
        }

        // Запит параметрів через ReadDouble і виклик табулювання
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

        // Запит розмірів через ReadInt і виклик побудови таблиці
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

        // Спроба змінити int-параметр без ref
        static void TryIncreaseInt(int value)
        {
            value += 100;
            Console.WriteLine($"  Усередині TryIncreaseInt: value = {value}");
        }

        // Зміна елемента масиву
        static void IncreaseFirstElement(int[] values)
        {
            if (values.Length > 0)
            {
                values[0] += 100;
                Console.WriteLine($"  Усередині IncreaseFirstElement: values[0] = {values[0]}");
            }
        }

        // Демонстрація різниці між значимим і посилальним типом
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