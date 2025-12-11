using System;

namespace InterfacesPracticalWork
{
    interface IWorkable
    {
        void Work();
    }

    interface IChargeable
    {
        void Charge();
    }

    class Robot : IWorkable, IChargeable
    {
        public string Name { get; set; }
        public int Energy { get; private set; } = 100;

        public Robot(string name)
        {
            Name = name;
        }

        public void Work()
        {
            if (Energy >= 20)
            {
                Energy -= 20;
                Console.WriteLine($"{Name} работает. Энергия: {Energy}%");
            }
            else
            {
                Console.WriteLine($"{Name} не может работать! Энергия: {Energy}%");
            }
        }

        public void Charge()
        {
            Energy = Math.Min(100, Energy + 50);
            Console.WriteLine($"{Name} заряжается. Энергия: {Energy}%");
        }
    }

    interface ISwitchable
    {
        void TurnOn();
        void TurnOff();
    }

    interface ILevelable
    {
        void SetLevel(int level);
    }

    class Lamp : ISwitchable, ILevelable
    {
        private int level = 0;

        public void TurnOn()
        {
            level = 100;
            Console.WriteLine($"Лампа включена. Уровень: {level}%");
        }

        public void TurnOff()
        {
            level = 0;
            Console.WriteLine("Лампа выключена");
        }

        public void SetLevel(int newLevel)
        {
            if (newLevel < 0) newLevel = 0;
            if (newLevel > 100) newLevel = 100;

            level = newLevel;
            Console.WriteLine($"Уровень лампы: {level}%");
        }
    }

    class Fan : ISwitchable
    {
        public void TurnOn()
        {
            Console.WriteLine("Вентилятор включён");
        }

        public void TurnOff()
        {
            Console.WriteLine("Вентилятор выключен");
        }
    }

    interface IPriced
    {
        decimal GetPrice();
    }

    interface IWarrantied
    {
        int GetWarrantyMonths();
    }

    class Phone : IPriced, IWarrantied
    {
        public decimal Price { get; set; }
        public int WarrantyMonths { get; set; }

        public Phone(decimal price, int warranty)
        {
            Price = price;
            WarrantyMonths = warranty;
        }

        public decimal GetPrice() => Price;
        public int GetWarrantyMonths() => WarrantyMonths;
    }

    class Laptop : IPriced
    {
        public decimal Price { get; set; }

        public Laptop(decimal price)
        {
            Price = price;
        }

        public decimal GetPrice() => Price;
    }

    interface IAttacker
    {
        void Attack();
    }

    interface IHealer
    {
        void Heal();
    }

    class Warrior : IAttacker
    {
        public void Attack()
        {
            Console.WriteLine("Воин атакует мечом!");
        }
    }

    class Mage : IAttacker, IHealer
    {
        public void Attack()
        {
            Console.WriteLine("Маг бросает огненный шар!");
        }

        public void Heal()
        {
            Console.WriteLine("Маг исцеляет раны!");
        }
    }

    interface IBankAccount
    {
        void Deposit(decimal amount);
        void Withdraw(decimal amount);
    }

    interface ITransferable
    {
        void TransferTo(IBankAccount target, decimal amount);
    }

    class BankAccount : IBankAccount, ITransferable
    {
        public string Owner { get; set; }
        public decimal Balance { get; private set; }

        public BankAccount(string owner, decimal initialBalance)
        {
            Owner = owner;
            Balance = initialBalance;
        }

        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                Console.WriteLine($"{Owner}: +{amount}. Баланс: {Balance}");
            }
        }

        public void Withdraw(decimal amount)
        {
            if (amount > 0 && amount <= Balance)
            {
                Balance -= amount; Console.WriteLine($"{Owner}: -{amount}. Баланс: {Balance}");
            }
        }

        public void TransferTo(IBankAccount target, decimal amount)
        {
            if (amount > 0 && amount <= Balance)
            {
                Withdraw(amount);
                target.Deposit(amount);
                Console.WriteLine($"{Owner} → {((BankAccount)target).Owner}: {amount}");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Robot robot = new Robot("R2-D2");
            robot.Work();
            robot.Work();
            robot.Charge();
            robot.Work();

            ISwitchable[] devices = new ISwitchable[2] { new Lamp(), new Fan() };
            foreach (var device in devices)
            {
                device.TurnOn();
                device.TurnOff();
            }

            IPriced[] products = new IPriced[3]
            {
                new Phone(50000, 24),
                new Laptop(80000),
                new Phone(30000, 12)
            };

            decimal totalPrice = 0;
            foreach (var product in products)
            {
                totalPrice += product.GetPrice();
                if (product is IWarrantied warrantied)
                {
                    Console.WriteLine($"Гарантия: {warrantied.GetWarrantyMonths()} мес");
                }
            }
            Console.WriteLine($"Общая стоимость: {totalPrice}");

            IAttacker[] attackers = new IAttacker[2] { new Warrior(), new Mage() };
            foreach (var attacker in attackers)
            {
                attacker.Attack();
            }

            BankAccount account1 = new BankAccount("Иван", 1000);
            BankAccount account2 = new BankAccount("Мария", 500);
            account1.TransferTo(account2, 300);

            Console.ReadLine();
        }
    }
}