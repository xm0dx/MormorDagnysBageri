using System;
using Client.Enums;
using Client.Factories;
using Client.ViewModels;
using Core.Interfaces;
using Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Client.Helpers;

public static class ServiceCollectionExtensions
{
    public static void AddServices(this IServiceCollection collection)
    {
        collection.AddSingleton<MainWindowViewModel>();
        collection.AddSingleton<PageViewFactory>();
        collection.AddTransient<HomeViewModel>();
        collection.AddTransient<SuppliersViewModel>();
        collection.AddTransient<IngredientsViewModel>();
        collection.AddTransient<AddSupplierViewModel>();
        collection.AddTransient<AddIngredientViewModel>();

        // en registrering som täcker alla entiteter
        collection.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        collection.AddScoped<ISupplierRepository, SupplierRepository>();
        collection.AddScoped<IIngredientRepository, IngredientRepository>();
        collection.AddScoped<IPostalCodeRepository, PostalCodeRepository>();

        // fabriken som skapar rätt viewmodel för varje sida
        collection.AddSingleton<Func<PageViewsEnum, ViewModelBase>>(c => name => name switch
        {
            PageViewsEnum.Home => c.GetRequiredService<HomeViewModel>(),
            PageViewsEnum.Suppliers => c.GetRequiredService<SuppliersViewModel>(),
            PageViewsEnum.Ingredients => c.GetRequiredService<IngredientsViewModel>(),
            PageViewsEnum.AddSupplier => c.GetRequiredService<AddSupplierViewModel>(),
            PageViewsEnum.AddIngredient => c.GetRequiredService<AddIngredientViewModel>(),
            _ => throw new InvalidOperationException()
        });
    }
}
