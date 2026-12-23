using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;

namespace Client.ViewModels;

// sidan för att lägga till en ny leverantör
public partial class AddSupplierViewModel : ViewModelBase
{
    private readonly ISupplierRepository? _supplierRepo;
    private readonly IPostalCodeRepository? _postalCodeRepo;

    [ObservableProperty]
    public partial string Name { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ContactPerson { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Phone { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Email { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string AddressLine { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string PostalCode { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string City { get; set; } = string.Empty;

    // text till användaren, fel eller bekräftelse
    [ObservableProperty]
    public partial string Message { get; set; } = string.Empty;

    public AddSupplierViewModel()
    {
        PageTitle = "Ny leverantör";
    }

    public AddSupplierViewModel(ISupplierRepository supplierRepo, IPostalCodeRepository postalCodeRepo)
    {
        PageTitle = "Ny leverantör";
        _supplierRepo = supplierRepo;
        _postalCodeRepo = postalCodeRepo;
    }

    [RelayCommand]
    private async Task Save()
    {
        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(ContactPerson) ||
            string.IsNullOrWhiteSpace(Phone) || string.IsNullOrWhiteSpace(Email) ||
            string.IsNullOrWhiteSpace(AddressLine) || string.IsNullOrWhiteSpace(PostalCode) ||
            string.IsNullOrWhiteSpace(City))
        {
            Message = "Alla fält måste fyllas i.";
            return;
        }

        Supplier? supplier = null;

        try
        {
            // finns postnumret redan återanvänder vi det, annars skapas ett nytt
            var postalCode = await _postalCodeRepo!.FindByCodeAsync(PostalCode.Trim());

            if (postalCode is null)
            {
                postalCode = new PostalCode
                {
                    Code = PostalCode.Trim(),
                    City = City.Trim()
                };
            }

            supplier = new Supplier
            {
                Name = Name.Trim(),
                ContactPerson = ContactPerson.Trim(),
                Phone = Phone.Trim(),
                Email = Email.Trim(),
                AddressLine = AddressLine.Trim(),
                PostalCode = postalCode
            };

            _supplierRepo!.Add(supplier);

            if (await _supplierRepo.SaveAllAsync())
            {
                ClearData();
                Message = "Leverantören är sparad.";
            }
            else
            {
                Message = "Det gick inte att spara.";
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);

            // ta bort det osparade så att vi kan försöka igen
            if (supplier is not null)
            {
                _supplierRepo!.Delete(supplier);

                // id 0 = postnumret är nytt och inte heller sparat
                if (supplier.PostalCode.Id == 0) _postalCodeRepo!.Delete(supplier.PostalCode);
            }

            Message = "Det gick inte att spara, finns namnet eller e-posten redan?";
        }
    }

    private void ClearData()
    {
        Name = string.Empty;
        ContactPerson = string.Empty;
        Phone = string.Empty;
        Email = string.Empty;
        AddressLine = string.Empty;
        PostalCode = string.Empty;
        City = string.Empty;
    }
}
