using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;
using Core.Interfaces;

namespace Client.ViewModels;

public partial class SuppliersViewModel : ViewModelBase
{
    private readonly ISupplierRepository? _repo;

    [ObservableProperty]
    public partial ObservableCollection<SuppliersListDto> Suppliers { get; set; } = [];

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
}
