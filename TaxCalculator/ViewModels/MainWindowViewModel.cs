using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using TaxCalculator.Models;
using TaxCalculator.Models.Strategies;

namespace TaxCalculator.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    // --- State (Auto-generated properties) ---

    /// <summary>
    /// The gross income input by the user.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NetPayDisplay))] // Auto-update dependent property
    private decimal _grossIncome = 55000;

    /// <summary>
    /// The selected country for tax calculation.
    /// </summary>
    [ObservableProperty]
    private string _selectedCountry = "USA";

    /// <summary>
    /// The selected region/state/province for tax calculation.
    /// </summary>
    [ObservableProperty]
    private string _selectedRegion = "New York";

    /// <summary>
    /// Indicates whether the region selection is enabled.
    /// </summary>
    [ObservableProperty]
    private bool _isRegionEnabled = true;

    /// <summary>
    /// The selected frequency of the income input.
    /// </summary>
    [ObservableProperty]
    private Frequency _selectedFrequency = Frequency.Annual; // Input Frequency

    /// <summary>
    /// The frequency at which to display the net pay.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NetPayDisplay))]
    private Frequency _viewFrequency = Frequency.Annual; // Tab Frequency

    /// <summary>
    /// The angle for the tax sweep in a pie chart representation.
    /// </summary>    
    public double TaxSweepAngle => _annualResult != null
    ? (_annualResult.AverageTaxRate / 100d) * 360d
    : 0;

    // --- Data ---

    /// <summary>
    /// The annual tax calculation result.
    /// </summary>
    private TaxResult _annualResult;

    /// <summary>
    /// The list of available countries.
    /// </summary>
    public ObservableCollection<string> Countries { get; } = ["USA", "Canada", "Colombia"];

    /// <summary>
    /// The list of available regions/states/provinces based on the selected country.
    /// </summary>
    public ObservableCollection<string> Regions { get; } = ["New York", "California", "Texas", "Florida"];

    /// <summary>
    /// The list of deductions to display in the UI.
    /// </summary>
    public ObservableCollection<TaxItem> DisplayedDeductions { get; } = [];

    /// <summary>
    /// The list of available income frequencies.
    /// </summary>
    public Frequency[] Frequencies => Enum.GetValues<Frequency>();

    // --- Computed Properties ---

    /// <summary>
    /// The net pay display string formatted according to the selected view frequency.
    /// </summary>
    public string NetPayDisplay => _annualResult == null ? "$0" :
        FrequencyHelper.ConvertFromAnnual(_annualResult.NetPay, ViewFrequency).ToString("C0");

    /// <summary>
    /// The average tax rate display string.
    /// </summary>
    public string TaxRateDisplay => _annualResult != null ? $"{_annualResult.AverageTaxRate:F1}%" : "0%";

    // --- Methods ---

    /// <summary>
    /// Initializes a new instance of the MainWindowViewModel class.
    /// </summary>
    public MainWindowViewModel() => Calculate();

    /// <summary>
    /// Calculates the tax based on the current inputs.
    /// </summary>
    [RelayCommand]
    private void Calculate()
    {
        // 1. Normalize
        decimal annual = SelectedFrequency switch
        {
            Frequency.Month => GrossIncome * 12,
            Frequency.Weekly => GrossIncome * 52,
            Frequency.Hour => GrossIncome * 2080,
            _ => GrossIncome
        };

        // 2. Strategy
        var strategy = GetStrategy(SelectedCountry);
        _annualResult = strategy.Calculate(annual, SelectedRegion);

        // 3. Update UI
        UpdateViewList();
    }

    /// <summary>
    /// Called when SelectedCountry changes.
    /// </summary>
    /// <param name="value">The new selected country.</param>
    partial void OnSelectedCountryChanged(string value)
    {
        UpdateRegions();
        Calculate();
    }

    /// <summary>
    /// Called when ViewFrequency changes.
    /// </summary>
    /// <param name="value">The new view frequency.</param>
    partial void OnViewFrequencyChanged(Frequency value) => UpdateViewList();

    /// <summary>
    /// Called when GrossIncome changes.
    /// </summary>
    /// <param name="value">The new gross income.</param>
    partial void OnGrossIncomeChanged(decimal value) => Calculate();

    /// <summary>
    /// Called when SelectedRegion changes.
    /// </summary>
    /// <param name="value">The new selected region.</param>
    partial void OnSelectedRegionChanged(string value) => Calculate();

    /// <summary>
    /// Updates the list of regions based on the selected country.
    /// </summary>
    private void UpdateRegions()
    {
        Regions.Clear();
        ITaxStrategy strategy = GetStrategy(_selectedCountry);
        strategy.GetRegions().ToList().ForEach(Regions.Add);
        SelectedRegion = Regions.FirstOrDefault();
        IsRegionEnabled = _selectedCountry != "Colombia";
    }

    private void UpdateViewList()
    {
        if (_annualResult == null) return;

        DisplayedDeductions.Clear();

        // Add the Gross Salary row first
        DisplayedDeductions.Add(new()
        {
            Name = "Salary",
            Amount = FrequencyHelper.ConvertFromAnnual(_annualResult.GrossIncome, _viewFrequency)
        });

        // Add converted deductions
        _annualResult.Deductions.ForEach(it =>
        {
            DisplayedDeductions.Add(new()
            {
                Name = it.Name,
                Amount = FrequencyHelper.ConvertFromAnnual(it.Amount, _viewFrequency)
            });
        });

        // Refresh dependent properties
        OnPropertyChanged(nameof(NetPayDisplay));
        OnPropertyChanged(nameof(TaxRateDisplay));
        OnPropertyChanged(nameof(TaxSweepAngle));        
    }

    private static ITaxStrategy GetStrategy(string country) => country switch
    {
        "USA" => new UsaTaxStrategy(),
        "Canada" => new CanadaTaxStrategy(),
        "Colombia" => new ColombiaTaxStrategy(),
        _ => new UsaTaxStrategy()
    };
}
