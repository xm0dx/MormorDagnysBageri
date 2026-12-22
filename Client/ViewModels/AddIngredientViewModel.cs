using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;

namespace Client.ViewModels;

public partial class AddIngredientViewModel : ViewModelBase
{
    private readonly IIngredientRepository? _ingredients;
    private readonly ISupplierRepository? _suppliers;

    [ObservableProperty]
    public partial string ItemNumber { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Name { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string PricePerKg { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Stock { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string MinStock { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Message { get; set; } = string.Empty;

    [ObservableProperty]
    public partial List<SupplierChoiceDto> Suppliers { get; set; } = [];

    [ObservableProperty]
    public partial SupplierChoiceDto? SelectedSupplier { get; set; }

    public AddIngredientViewModel()
    {
        PageTitle = "Ny råvara";
    }

    public AddIngredientViewModel(IIngredientRepository ingredients, ISupplierRepository suppliers) : this()
    {
        _ingredients = ingredients;
        _suppliers = suppliers;
        Init();
    }

    private async void Init()
    {
        await LoadSuppliers();
    }

    private async Task LoadSuppliers()
    {
        try
        {
            var suppliers = await _suppliers!.ListAllAsync();
            Suppliers = suppliers.OrderBy(s => s.Name)
                .Select(s => new SupplierChoiceDto(s.Id, s.Name)).ToList();

            if (Suppliers.Count == 0)
                Message = "Lägg till en leverantör först.";
        }
        catch (Exception)
        {
            Message = "Det gick inte att hämta leverantörerna.";
        }
    }

    // tillåt både komma och punkt som decimaltecken, talet får inte vara negativt
    private static bool TryReadNumber(string text, out double value)
    {
        var ok = double.TryParse(text.Trim().Replace(',', '.'), CultureInfo.InvariantCulture, out value);
        return ok && value >= 0;
    }

    [RelayCommand]
    private async Task Save()
    {
        if (string.IsNullOrWhiteSpace(ItemNumber) || string.IsNullOrWhiteSpace(Name) || SelectedSupplier == null)
        {
            Message = "Fyll i artikelnummer och namn och välj en leverantör.";
            return;
        }

        if (!TryReadNumber(PricePerKg, out var price) || !TryReadNumber(Stock, out var stock) ||
            !TryReadNumber(MinStock, out var minStock))
        {
            Message = "Pris och lagernivåer måste vara tal från 0 och uppåt.";
            return;
        }

        var ingredient = new Ingredient
        {
            ItemNumber = ItemNumber.Trim(),
            Name = Name.Trim(),
            PricePerKg = price,
            Stock = stock,
            MinStock = minStock,
            SupplierId = SelectedSupplier.Id
        };

        try
        {
            _ingredients!.Add(ingredient);
            if (await _ingredients.SaveAllAsync())
            {
                ItemNumber = string.Empty;
                Name = string.Empty;
                PricePerKg = string.Empty;
                Stock = string.Empty;
                MinStock = string.Empty;
                SelectedSupplier = null;
                Message = "Råvaran är sparad.";
                return;
            }
        }
        catch (Exception)
        {
            // ta bort den osparade råvaran så att vi kan försöka igen
            _ingredients!.Delete(ingredient);
        }

        Message = "Det gick inte att spara. Finns artikelnumret redan?";
    }
}
