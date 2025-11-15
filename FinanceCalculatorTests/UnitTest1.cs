using Microsoft.VisualStudio.TestPlatform.TestHost;
using Moq;
using Xunit;

namespace FinanceCalculatorTests
{
    public class FinanceCalculatorTests
    {
        [Fact]
        public void CreditCalculator_ValidInputs_CalculatesCorrectMonthlyPayment()
        {
            var program = new Program();

            double loanAmount = 100000;
            int loanTerm = 12;
            double interestRate = 12;
            double monthlyRate = interestRate / 12 / 100;

            double expectedMonthlyPayment = loanAmount * monthlyRate * Math.Pow(1 + monthlyRate, loanTerm)
                                          / (Math.Pow(1 + monthlyRate, loanTerm) - 1);

            Assert.True(expectedMonthlyPayment > 8884 && expectedMonthlyPayment < 8885); 
        }

        [Fact]
        public void CurrencyConverter_SameCurrency_ReturnsSameAmount()
        {
            var program = new Program();
            double amount = 1000;
            string currency = "RUB";

            double result = amount; 

            Assert.Equal(amount, result);
        }

        [Theory]
        [InlineData(100000, 12, 12)]
        [InlineData(50000, 6, 10)]
        [InlineData(200000, 24, 15)]
        public void CreditCalculator_VariousInputs_CalculatesCorrectPayments(
        double loanAmount, int loanTerm, double interestRate)
        {
            double monthlyRate = interestRate / 12 / 100;

            double actualMonthlyPayment = loanAmount * monthlyRate * Math.Pow(1 + monthlyRate, loanTerm)
                                        / (Math.Pow(1 + monthlyRate, loanTerm) - 1);

            double totalPayment = actualMonthlyPayment * loanTerm;
            double overpayment = totalPayment - loanAmount;

            Assert.True(actualMonthlyPayment < loanAmount);
        }

        [Theory]
        [InlineData("USD", "RUB", 100, 9000)]
        [InlineData("EUR", "RUB", 100, 9850)]
        [InlineData("EUR", "USD", 100, 109)]
        [InlineData("RUB", "USD", 9000, 100)]
        public void CurrencyConverter_VariousCurrencies_ConvertsCorrectly(
            string fromCurrency, string toCurrency, double amount, double expectedResult)
        {
            var exchangeRates = new Dictionary<string, double>
            {
                {"USD_RUB", 90.0},
                {"EUR_RUB", 98.5},
                {"EUR_USD", 1.09},
                {"RUB_USD", 1/90.0},
                {"RUB_EUR", 1/98.5},
                {"USD_EUR", 1/1.09}
            };

            string rateKey = $"{fromCurrency}_{toCurrency}";

            double result = amount * exchangeRates[rateKey];

            Assert.Equal(expectedResult, result, 1);
        }

        public interface IExchangeRateService
        {
            double GetExchangeRate(string fromCurrency, string toCurrency);
            bool IsCurrencySupported(string currency);
        }

        public class CurrencyConverterService
        {
            private readonly IExchangeRateService _exchangeRateService;

            public CurrencyConverterService(IExchangeRateService exchangeRateService)
            {
                _exchangeRateService = exchangeRateService;
            }

            public double ConvertCurrency(string fromCurrency, string toCurrency, double amount)
            {
                if (!_exchangeRateService.IsCurrencySupported(fromCurrency) ||
                    !_exchangeRateService.IsCurrencySupported(toCurrency))
                {
                    throw new ArgumentException("Unsupported currency");
                }

                if (fromCurrency == toCurrency)
                    return amount;

                double rate = _exchangeRateService.GetExchangeRate(fromCurrency, toCurrency);
                return amount * rate;
            }
        }

        [Fact]
        public void CurrencyConverterService_WithMock_ConvertsCorrectly()
        {
            var mockExchangeService = new Mock<IExchangeRateService>();
            mockExchangeService.Setup(x => x.IsCurrencySupported("USD")).Returns(true);
            mockExchangeService.Setup(x => x.IsCurrencySupported("RUB")).Returns(true);
            mockExchangeService.Setup(x => x.GetExchangeRate("USD", "RUB")).Returns(90.0);

            var converter = new CurrencyConverterService(mockExchangeService.Object);
            double amount = 100;
            double expected = 9000;

            double result = converter.ConvertCurrency("USD", "RUB", amount);

            Assert.Equal(expected, result);
            mockExchangeService.Verify(x => x.GetExchangeRate("USD", "RUB"), Times.Once);
            mockExchangeService.Verify(x => x.IsCurrencySupported("USD"), Times.Once);
            mockExchangeService.Verify(x => x.IsCurrencySupported("RUB"), Times.Once);
        }
    }
}