using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Interfaces;

namespace Client.ViewModels;

public partial class SuppliersViewModel : ViewModelBase
{
    private readonly ISupplierRepository? _repo;

    [ObservableProperty]
    public partial ObservableCollection<SuppliersListDto> Suppliers { get; set; } = [];

    // text som visas under listan, t.ex. om något gick fel
    [ObservableProperty]
    public partial string Message { get; set; } = string.Empty;

    // används bara av designern i vs code
    public SuppliersViewModel()
    {
        PageTitle = "Leverantörer";
    }

    public SuppliersViewModel(ISupplierRepository repo)
    {
        PageTitle = "Leverantörer";
        _repo = repo;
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
            if (_repo is not null)
            {
                var entities = await _repo.ListAllWithPostalCodeAsync();

                // projicering, entitet blir dto
                var suppliers = entities.Select(s => new SuppliersListDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    ContactPerson = s.ContactPerson,
                    Phone = s.Phone,
                    Email = s.Email,
                    Address = s.AddressLine,
                    PostalCode = s.PostalCode.Code,
                    City = s.PostalCode.City
                });

                Suppliers = new ObservableCollection<SuppliersListDto>(suppliers);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    // tar bort en leverantör, råvarorna blir kvar men utan leverantör
    [RelayCommand]
    private async Task DeleteSupplier(SuppliersListDto supplier)
    {
        if (_repo is null) return;

        var entity = await _repo.FindByIdAsync(supplier.Id);
        if (entity is null)
        {
            Message = "Leverantören finns inte längre.";
            return;
        }

        _repo.Delete(entity);

        if (await _repo.SaveAllAsync())
        {
            await LoadSuppliers();
            Message = $"{supplier.Name} är borttagen.";
        }
        else
        {
            Message = "Det gick inte att ta bort leverantören.";
        }
    }
}
