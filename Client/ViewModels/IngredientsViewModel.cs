using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;
using Core.Interfaces;

namespace Client.ViewModels;

public partial class IngredientsViewModel : ViewModelBase
{
    private readonly IIngredientRepository? _repo;

    [ObservableProperty]
    public partial ObservableCollection<IngredientsListDto> Ingredients { get; set; } = [];

    // används bara av designern i vs code
    public IngredientsViewModel()
    {
        PageTitle = "Råvaror";
    }

    public IngredientsViewModel(IIngredientRepository repo)
    {
        PageTitle = "Råvaror";
        _repo = repo;
        Init();
    }

    private async void Init()
    {
        await LoadIngredients();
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
}
