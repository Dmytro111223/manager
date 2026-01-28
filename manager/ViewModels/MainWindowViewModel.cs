using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using manager.Models;
using manager.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace manager.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private List<Transaction> _allTransactions = new();
    public ObservableCollection<Transaction> FilteredTransactions { get; } = new();

    public SolidColorPaint LegendTextPaint { get; set; } =
        new SolidColorPaint
        {
            Color = SKColors.White,
            SKTypeface = SKTypeface.FromFamilyName("Arial")
        };

    [ObservableProperty] private string _newTitle = string.Empty;
    [ObservableProperty] private decimal? _newAmount;
    [ObservableProperty] private DateTimeOffset _newDate = DateTimeOffset.Now;
    [ObservableProperty] private string _selectedCategory = "Jedzenie";
    [ObservableProperty] private bool _isExpenseType = true;

    [ObservableProperty] private decimal _totalBalance;
    [ObservableProperty] private decimal _totalIncome;
    [ObservableProperty] private decimal _totalExpense;

    [ObservableProperty] private ISeries[] _pieSeries = Array.Empty<ISeries>();

    public string[] Categories { get; } = {
        "Jedzenie", "Transport", "Dom", "Rozrywka", "Zdrowie",
        "Edukacja", "Zakupy", "Wynagrodzenie", "Inne"
    };

    public MainWindowViewModel()
    {
        _allTransactions = DataService.Load();
        ApplyFilter("all");
    }

    [RelayCommand]
    public void AddTransaction()
    {
        if (string.IsNullOrWhiteSpace(NewTitle) || NewAmount is null || NewAmount <= 0) return;

        var t = new Transaction
        {
            Title = NewTitle,
            Amount = NewAmount.Value,
            Category = SelectedCategory,
            Date = NewDate.Date,
            IsExpense = IsExpenseType
        };

        _allTransactions.Insert(0, t);
        DataService.Save(_allTransactions);

        NewTitle = string.Empty;
        NewAmount = null;
        ApplyFilter("current");
    }

    [RelayCommand]
    public void DeleteTransaction(Transaction t)
    {
        if (t == null) return;
        _allTransactions.Remove(t);
        DataService.Save(_allTransactions);
        ApplyFilter("current");
    }

    private string _currentFilterMode = "all";

    [RelayCommand]
    public void Filter(string mode)
    {
        _currentFilterMode = mode;
        ApplyFilter(mode);
    }

    private void ApplyFilter(string mode)
    {
        if (mode == "current") mode = _currentFilterMode;

        FilteredTransactions.Clear();
        IEnumerable<Transaction> query = _allTransactions;
        var now = DateTime.Now.Date;

        if (mode == "week")
        {
            int currentDayOfWeek = (int)now.DayOfWeek;
            if (currentDayOfWeek == 0) currentDayOfWeek = 7;

            var startOfWeek = now.AddDays(-(currentDayOfWeek - 1));
            var endOfWeek = startOfWeek.AddDays(7);

            query = query.Where(t => t.Date.Date >= startOfWeek && t.Date.Date < endOfWeek);
        }
        else if (mode == "month")
        {
            query = query.Where(t => t.Date.Month == now.Month && t.Date.Year == now.Year);
        }

        var sorted = query.OrderByDescending(x => x.Date).ToList();

        foreach (var item in sorted)
        {
            FilteredTransactions.Add(item);
        }

        RecalculateStats(sorted);
    }

    private void RecalculateStats(List<Transaction> displayedTransactions)
    {
        TotalBalance = _allTransactions.Sum(x => x.IsExpense ? -x.Amount : x.Amount);
        TotalIncome = displayedTransactions.Where(x => !x.IsExpense).Sum(x => x.Amount);
        TotalExpense = displayedTransactions.Where(x => x.IsExpense).Sum(x => x.Amount);

        PieSeries = displayedTransactions
            .Where(x => x.IsExpense)
            .GroupBy(x => x.Category)
            .Select(g => new PieSeries<decimal>
            {
                Values = new decimal[] { g.Sum(x => x.Amount) },
                Name = g.Key,
                // СДЕЛАЛИ ОЧЕНЬ МАЛЕНЬКУЮ ДЫРКУ (30), ЧТОБЫ ГРАФИК БЫЛ ЖИРНЫМ И ЛЕГКИМ ДЛЯ НАЖАТИЯ
                InnerRadius = 30,
                HoverPushout = 15
            })
            .ToArray();
    }
}