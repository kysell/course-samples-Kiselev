namespace BankSystem.Domain.Models;

public struct Currency
{
    public string Name { get; set; }
    public string Symbol { get; set; }
    public decimal ExchangeRate { get; set; }

    public Currency(string name, string symbol, decimal exchangeRate)
    {
        Name = name;
        Symbol = symbol;
        ExchangeRate = exchangeRate;
    }
}