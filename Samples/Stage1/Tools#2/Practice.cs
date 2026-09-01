using BankSystem.Domain.Models;
using System;

// 1. Работа со ссылочным типом (Employee)
Employee employee = new Employee("Jack", 38, "5 years");
Console.WriteLine($"До обновления: {employee.Contract}");

// Вызываем метод, который меняет контракт
employee.UpdateContractBasedOnData();
Console.WriteLine($"После обновления: {employee.Contract}");

// 2. Работа с типом значения (Currency)
Currency currency = new Currency("Dollar", "$", 1.0m);
Console.WriteLine($"До изменения: {currency.Name} ({currency.Symbol})");

// Пытаемся изменить валюту (но это НЕ сработает, так как структура копируется)
UpdateCurrency(currency);
Console.WriteLine($"После изменения: {currency.Name} ({currency.Symbol})");

// 3. Метод для демонстрации работы с типом значения
static void UpdateCurrency(Currency cur)
{
    cur.Name = "Euro";
    cur.Symbol = "€";
    cur.ExchangeRate = 1.18m;
}