using System.Text.Encodings.Web;
using System.Text.Json;
using Core.Entities;

namespace Infrastructure.Data;

// läser in testdata från json-filerna om tabellerna är tomma
public class SeedData
{
    public static void AddData(BakeryDbContext context)
    {
        var jsonOptions = new JsonSerializerOptions()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        // postnummer först, leverantörerna pekar på dem
        if (!context.PostalCodes.Any())
        {
            var postalCodeData = File.ReadAllText("../Infrastructure/Data/TestData/postalcodes.json");
            var postalCodes = JsonSerializer.Deserialize<List<PostalCode>>(postalCodeData, jsonOptions);

            if (postalCodes is null) return;

            context.PostalCodes.AddRange(postalCodes);
            context.SaveChanges();
        }

        if (!context.Suppliers.Any())
        {
            var supplierData = File.ReadAllText("../Infrastructure/Data/TestData/suppliers.json");
            var suppliers = JsonSerializer.Deserialize<List<Supplier>>(supplierData, jsonOptions);

            if (suppliers is null) return;

            context.Suppliers.AddRange(suppliers);
            context.SaveChanges();
        }

        // råvarorna sist, de pekar på leverantörerna
        if (!context.Ingredients.Any())
        {
            var ingredientData = File.ReadAllText("../Infrastructure/Data/TestData/ingredients.json");
            var ingredients = JsonSerializer.Deserialize<List<Ingredient>>(ingredientData, jsonOptions);

            if (ingredients is null) return;

            context.Ingredients.AddRange(ingredients);
            context.SaveChanges();
        }
    }
}
