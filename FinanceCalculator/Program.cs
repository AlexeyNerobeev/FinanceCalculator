namespace FinanceCalculator
{
    class Program
    {
        private static readonly Dictionary<string, double> exchangeRates = new Dictionary<string, double>
        {
            {"USD_RUB", 90.0},
            {"EUR_RUB", 98.5},
            {"EUR_USD", 1.09},
            {"RUB_USD", 1/90.0},
            {"RUB_EUR", 1/98.5},
            {"USD_EUR", 1/1.09}
        };

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                DisplayMainMenu();

                var choice = GetUserChoice();

                switch (choice)
                {
                    case 1:
                        CreditCalculator();
                        break;
                    case 2:
                        CurrencyConverter();
                        break;
                    case 3:
                        DepositCalculator();
                        break;
                    case 4:
                        Console.WriteLine("Выход из программы...");
                        return;
                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }

                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }

        static void DisplayMainMenu()
        {
            Console.WriteLine("====================================");
            Console.WriteLine("       ФИНАНСОВЫЙ КАЛЬКУЛЯТОР      ");
            Console.WriteLine("====================================");
            Console.WriteLine("1. Расчет кредита");
            Console.WriteLine("2. Конвертер валют");
            Console.WriteLine("3. Калькулятор вкладов");
            Console.WriteLine("4. Выход");
            Console.WriteLine("====================================");
            Console.Write("Выберите опцию: ");
        }

        static int GetUserChoice()
        {
            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                return choice;
            }
            return -1;
        }

        static void CreditCalculator()
        {
            Console.WriteLine("\n--- РАСЧЕТ КРЕДИТА ---");

            try
            {
                Console.Write("Введите сумму кредита (руб): ");
                if (!double.TryParse(Console.ReadLine(), out double loanAmount) || loanAmount <= 0)
                {
                    Console.WriteLine("Ошибка: Введите корректную сумму кредита!");
                    return;
                }

                Console.Write("Введите срок кредита (месяцев): ");
                if (!int.TryParse(Console.ReadLine(), out int loanTerm) || loanTerm <= 0)
                {
                    Console.WriteLine("Ошибка: Введите корректный срок кредита!");
                    return;
                }

                Console.Write("Введите процентную ставку (% годовых): ");
                if (!double.TryParse(Console.ReadLine(), out double interestRate) || interestRate <= 0)
                {
                    Console.WriteLine("Ошибка: Введите корректную процентную ставку!");
                    return;
                }

                // Расчет аннуитетного платежа
                double monthlyRate = interestRate / 12 / 100;
                double monthlyPayment = loanAmount * monthlyRate * Math.Pow(1 + monthlyRate, loanTerm)
                                      / (Math.Pow(1 + monthlyRate, loanTerm) - 1);

                double totalPayment = monthlyPayment * loanTerm;
                double overpayment = totalPayment - loanAmount;

                Console.WriteLine("\n--- РЕЗУЛЬТАТЫ РАСЧЕТА ---");
                Console.WriteLine($"Ежемесячный платеж: {monthlyPayment:F2} руб");
                Console.WriteLine($"Общая сумма выплат: {totalPayment:F2} руб");
                Console.WriteLine($"Переплата по кредиту: {overpayment:F2} руб");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла ошибка при расчете: {ex.Message}");
            }
        }

        static void CurrencyConverter()
        {
            Console.WriteLine("\n--- КОНВЕРТЕР ВАЛЮТ ---");

            try
            {
                Console.WriteLine("Доступные валюты: RUB, USD, EUR");

                Console.Write("Введите исходную валюту: ");
                string fromCurrency = Console.ReadLine()?.ToUpper().Trim();

                Console.Write("Введите целевую валюту: ");
                string toCurrency = Console.ReadLine()?.ToUpper().Trim();

                Console.Write("Введите сумму для конвертации: ");
                if (!double.TryParse(Console.ReadLine(), out double amount) || amount <= 0)
                {
                    Console.WriteLine("Ошибка: Введите корректную сумму!");
                    return;
                }

                string rateKey = $"{fromCurrency}_{toCurrency}";

                if (exchangeRates.ContainsKey(rateKey))
                {
                    double result = amount * exchangeRates[rateKey];
                    Console.WriteLine($"\nРезультат конвертации: {result:F2} {toCurrency}");
                }
                else if (fromCurrency == toCurrency)
                {
                    Console.WriteLine($"\nРезультат конвертации: {amount:F2} {toCurrency}");
                }
                else
                {
                    Console.WriteLine("Ошибка: Конвертация между указанными валютами не поддерживается!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла ошибка при конвертации: {ex.Message}");
            }
        }

        static void DepositCalculator()
        {
            Console.WriteLine("\n--- КАЛЬКУЛЯТОР ВКЛАДОВ ---");

            try
            {
                Console.Write("Введите сумму вклада (руб): ");
                if (!double.TryParse(Console.ReadLine(), out double depositAmount) || depositAmount <= 0)
                {
                    Console.WriteLine("Ошибка: Введите корректную сумму вклада!");
                    return;
                }

                Console.Write("Введите срок вклада (месяцев): ");
                if (!int.TryParse(Console.ReadLine(), out int depositTerm) || depositTerm <= 0)
                {
                    Console.WriteLine("Ошибка: Введите корректный срок вклада!");
                    return;
                }

                Console.Write("Введите процентную ставку (% годовых): ");
                if (!double.TryParse(Console.ReadLine(), out double interestRate) || interestRate <= 0)
                {
                    Console.WriteLine("Ошибка: Введите корректную процентную ставку!");
                    return;
                }

                Console.Write("Тип вклада (1 - с капитализацией, 2 - без капитализации): ");
                if (!int.TryParse(Console.ReadLine(), out int depositType) || (depositType != 1 && depositType != 2))
                {
                    Console.WriteLine("Ошибка: Выберите корректный тип вклада!");
                    return;
                }

                double income = 0;
                double totalAmount = 0;

                if (depositType == 2) 
                {
                    income = depositAmount * interestRate * depositTerm / 12 / 100;
                    totalAmount = depositAmount + income;
                }
                else 
                {
                    totalAmount = depositAmount * Math.Pow(1 + interestRate / 100 / 12, depositTerm);
                    income = totalAmount - depositAmount;
                }

                Console.WriteLine("\n--- РЕЗУЛЬТАТЫ РАСЧЕТА ---");
                Console.WriteLine($"Доход по вкладу: {income:F2} руб");
                Console.WriteLine($"Итоговая сумма: {totalAmount:F2} руб");
                Console.WriteLine($"Тип вклада: {(depositType == 1 ? "с капитализацией" : "без капитализации")}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла ошибка при расчете: {ex.Message}");
            }
        }
    }
}
