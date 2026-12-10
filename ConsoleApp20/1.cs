using System;
namespace ConsoleApp20
{
    class CreditCard
    {
        public string CardNumber { get; set; }
        public string Owner { get; set; }
        public string ExpiryDate { get; set; }
        public string PIN { get; private set; }
        public decimal CreditLimit { get; set; }
        public decimal MoneyAmount { get; private set; }
        public decimal TargetAmount { get; set; }

        private bool creditStarted = false;
        private bool targetReached = false;

        public event Action<string> OnEvent;

        public CreditCard(string number, string owner, string expiry, string pin, decimal limit)
        {
            CardNumber = number;
            Owner = owner;
            ExpiryDate = expiry;
            PIN = pin;
            CreditLimit = limit;
            MoneyAmount = 0;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                return;

            MoneyAmount += amount;

            OnEvent?.Invoke("Рахунок поповнено на " + amount);

            if (MoneyAmount >= TargetAmount && TargetAmount > 0 && !targetReached)
            {
                targetReached = true;
                OnEvent?.Invoke("Досягнуто заданої суми грошей!");
            }
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
                return;

            if (amount <= MoneyAmount)
            {
                MoneyAmount -= amount;
                OnEvent?.Invoke("З рахунку знято " + amount);
            }
            else if (amount - MoneyAmount <= CreditLimit)
            {
                decimal credit = amount - MoneyAmount;
                MoneyAmount = 0;
                CreditLimit -= credit;

                if (!creditStarted)
                {
                    creditStarted = true;
                    OnEvent?.Invoke("Почалося використання кредитних грошей!");
                }

                OnEvent?.Invoke("Використано кредитних грошей: " + credit);
            }
            else
            {
                OnEvent?.Invoke("Недостатньо грошей!");
            }

            if (MoneyAmount < TargetAmount)
                targetReached = false;
        }

        public void ChangePIN(string oldPin, string newPin)
        {
            if (PIN == oldPin && newPin.Length == 4)
            {
                PIN = newPin;
                OnEvent?.Invoke("PIN успішно змінено!");
            }
            else
            {
                OnEvent?.Invoke("Помилка зміни PIN!");
            }
        }

        public void ShowInfo()
        {
            Console.WriteLine("Номер картки: " + CardNumber);
            Console.WriteLine("Власник: " + Owner);
            Console.WriteLine("Термін дії: " + ExpiryDate);
            Console.WriteLine("Кредитний ліміт: " + CreditLimit);
            Console.WriteLine("Сума грошей: " + MoneyAmount);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            CreditCard card = new CreditCard(
                "1234567890123456",
                "Sas Myroslav",
                "12/28",
                "1234",
                5000
            );

            card.TargetAmount = 3000;

            card.OnEvent += message => Console.WriteLine(message);

            card.ShowInfo();

            Console.WriteLine();

            card.Deposit(4000);

            Console.WriteLine();

            card.Withdraw(1000);

            Console.WriteLine();

            card.Withdraw(5000);

            Console.WriteLine();

            card.ChangePIN("1234", "5678");

            Console.WriteLine();

            card.ShowInfo();
        }
    }
}
