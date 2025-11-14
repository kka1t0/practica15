using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica15
{
    interface IDepositableWithdrawable
    {
        void Deposit(decimal amount);
        void Withdraw(decimal amount);
    }

    interface ITransferable
    {
        void TransferTo(decimal amount, IDepositableWithdrawable otherAccount);
    }

    class BankAccount : IDepositableWithdrawable, ITransferable
    {
        public string Owner { get; }
        public decimal Balance { get; private set; }

        public BankAccount(string owner, decimal initialBalance = 0)
        {
            Owner = owner;

            if (initialBalance < 0)
            {
                Balance = 0;
            }
            else
            {
                Balance = initialBalance;
            }
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Ошибка: Сумма должна быть положительной");
                return;
            }
            Balance += amount;
            Console.WriteLine($"{Owner}: пополнение на {amount}. Баланс: {Balance}");
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Ошибка: Сумма должна быть положительной");
                return;
            }
            if (amount > Balance)
            {
                Console.WriteLine("Ошибка: Недостаточно средств");
                return;
            }
            Balance -= amount;
            Console.WriteLine($"{Owner}: снятие {amount}. Баланс: {Balance}");
        }

        public void TransferTo(decimal amount, IDepositableWithdrawable otherAccount)
        {
            if (otherAccount == null)
            {
                Console.WriteLine("Ошибка: Счёт не существует");
                return;
            }
            if (amount > Balance)
            {
                Console.WriteLine("Ошибка: Недостаточно средств для перевода");
                return;
            }
            Withdraw(amount);
            otherAccount.Deposit(amount);
            Console.WriteLine($"Перевод {amount} завершён");
        }
    }
}
