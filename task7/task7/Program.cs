using System;

class BankCard
{
    private decimal balance;

    public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            balance += amount;
        }
    }

    public void Withdraw(decimal amount)
    {
        if (amount > 0 && amount <= balance)
        {
            balance -= amount;
        }
    }

    public decimal GetBalance()
    {
        return balance;
    }
}

class Program
{
    static void Main()
    {
        BankCard card = new BankCard();

        card.Deposit(1000);
        card.Withdraw(300);
        card.Withdraw(800);

        Console.WriteLine("Баланс: " + card.GetBalance());
    }
}
