// See https://aka.ms/new-console-template for more information
BankAccount newAccount = new BankAccount();

newAccount.Saldo = 150000;

System.Console.WriteLine($"saldo saat ini: {newAccount.Saldo}");

public class BankAccount
{
    private double _saldo;

    public BankAccount()
    {
        _saldo = 100000;
    }

    public double Saldo
    {
        get {return _saldo; }
        set
        {
            if (value < 0)
            {
                System.Console.WriteLine("tidak boleh negatif");
            }
            else
            {
                _saldo = value
            }
        }
    }
}

