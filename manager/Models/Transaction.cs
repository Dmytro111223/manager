using System;

namespace manager.Models;

public class Transaction
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Category { get; set; } = "Inne";
    public DateTime Date { get; set; } = DateTime.Now;

    // Вот это поле обязательно должно быть добавлено:
    public bool IsExpense { get; set; }

    public string FormattedAmount => $"{(IsExpense ? "-" : "+")} {Amount:C}";
    public string Color => IsExpense ? "#FF5252" : "#4CAF50";
}