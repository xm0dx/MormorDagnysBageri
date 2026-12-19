using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Interfaces;

namespace Client.ViewModels;

public partial class IngredientsViewModel : ViewModelBase
{
    private readonly IIngredientRepository? _repo;
    private readonly ISupplierRepository? _supplierRepo;

    [ObservableProperty]
    public partial ObservableCollection<IngredientsListDto> Ingredients { get; set; } = [];

    // råvaran som är vald för ändring, null = ingen vald
    [ObservableProperty]
    public partial IngredientsListDto? SelectedIngredient { get; set; }

    [ObservableProperty]
    public partial bool IsEditing { get; set; }

    [ObservableProperty]
    public partial string NewPrice { get; set; } = string.Empty;

    [ObservableProperty]
    public partial List<SupplierChoiceDto> Suppliers { get; set; } = [];

    [ObservableProperty]
    public partial SupplierChoiceDto? SelectedSupplier { get; set; }

    [ObservableProperty]
    public partial string Message { get; set; } = string.Empty;

    // används bara av designern i vs code
    public IngredientsViewModel()
    {
        PageTitle = "Råvaror";
    }

    public IngredientsViewModel(IIngredientRepository repo, ISupplierRepository supplierRepo)
    {
        PageTitle = "Råvaror";
        _repo = repo;
        _supplierRepo = supplierRepo;
        Init();
    }

    private async void Init()
    {
        await LoadIngredients();
        await LoadSuppliers();
    }

    private async Task LoadIngredients()
    {
        try
        {
            if (_repo is not null)
            {
                var entities = await _repo.ListAllWithSupplierAsync();

                // projicering, entitet blir dto
                var ingredients = entities.Select(i => new IngredientsListDto
                {
                    Id = i.Id,
                    ItemNumber = i.ItemNumber,
                    Name = i.Name,
                    PricePerKg = i.PricePerKg,
                    Stock = i.Stock,
                    MinStock = i.MinStock,
                    SupplierId = i.SupplierId,
                    // leverantören kan vara borttagen, då är den null
                    SupplierName = i.Supplier?.Name ?? "Saknas"
                });

                Ingredients = new ObservableCollection<IngredientsListDto>(ingredients);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    // leverantörerna till rullistan när man ändrar
    private async Task LoadSuppliers()
    {
        try
        {
            if (_supplierRepo is not null)
            {
                var suppliers = await _supplierRepo.ListAllAsync();
                Suppliers = suppliers.OrderBy(s => s.Name)
                    .Select(s => new SupplierChoiceDto(s.Id, s.Name)).ToList();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    // knappen ändra på en rad i listan
    [RelayCommand]
    private void StartEdit(IngredientsListDto ingredient)
    {
        SelectedIngredient = ingredient;
        NewPrice = ingredient.PricePerKg.ToString(CultureInfo.InvariantCulture);
        SelectedSupplier = Suppliers.FirstOrDefault(s => s.Id == ingredient.SupplierId);
        Message = string.Empty;
        IsEditing = true;
    }

    [RelayCommand]
    private void CancelEdit()
    {
        SelectedIngredient = null;
        IsEditing = false;
        Message = string.Empty;
    }

    [RelayCommand]
    private async Task SaveEdit()
    {
        if (SelectedIngredient is null || SelectedSupplier is null)
        {
            Message = "Välj en leverantör.";
            return;
        }

        // tillåt både komma och punkt som decimaltecken
        if (!double.TryParse(NewPrice.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out var price) || price < 0)
        {
            Message = "Priset måste vara ett tal från 0 och uppåt.";
            return;
        }

        try
        {
            // hämta entiteten, ändra bara pris och leverantör, spara
            var ingredient = await _repo!.FindByIdAsync(SelectedIngredient.Id);
            if (ingredient is null)
            {
                Message = "Råvaran finns inte längre.";
                return;
            }

            ingredient.PricePerKg = price;
            ingredient.SupplierId = SelectedSupplier.Id;
            _repo.Update(ingredient);

            if (await _repo.SaveAllAsync())
            {
                await LoadIngredients();
                CancelEdit();
                Message = "Råvaran är uppdaterad.";
                return;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        Message = "Det gick inte att spara.";
    }
}
