using Domain;
using Microsoft.AspNetCore.Components;

namespace InvSSR.Components.Pages;

public partial class AddProductComponent
{
    string ProductName;
    string category;
    string categoryModel;

    string ManufactureCompany;
    DateTime ExpireDate;
    double ProductRate;
    bool IsActive;

    [Parameter] public int ProductId { get; set; }

    Product? product;

    List<string> countries = new List<string>()
    {
        "Bangladesh",
        "India",
        "USA",
        "China"
    };


    List<Category> categories = new();


    protected override Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            categories = db.Categories;

            product = db.Products.Where(x => x.Id == ProductId).FirstOrDefault();
            if (product != null)
            {
                ProductName = product.Name;
                ProductRate = product.Rate;
                ManufactureCompany = product.ManufcatureCompany;
                IsActive = product.IsActive;
                ProductRate = product.Rate;
                ExpireDate = product.ExpireDate;

                category = product.Category;

            }
            StateHasChanged();
        }
        return base.OnAfterRenderAsync(firstRender);
    }

    private void SaveProduct()
    {
        if (product == null)
        {
            int Id = 1;
            if (db.Products.Count > 0)
            {
                Id = db.Products.Max(x => x.Id) + 1;
            }
            var product = new Product
            {
                Id = Id,
                Name = ProductName,
                ManufcatureCompany = ManufactureCompany,
                ExpireDate = ExpireDate,
                Rate = ProductRate,
                Category = category,

                CategoryModel = categoryModel,
                IsActive = IsActive
            };

            db.Products.Add(product);
        }
        else
        {
            product.Name = ProductName;
            product.ManufcatureCompany = ManufactureCompany;
            product.ExpireDate = ExpireDate;
            product.Rate = ProductRate;
            product.Category = category;

            product.CategoryModel = categoryModel;
            product.IsActive = IsActive;
        }

        NavManager.NavigateTo("/products");
    }
    private void ToggleIsActive(Microsoft.AspNetCore.Components.Web.MouseEventArgs args)
    {
        throw new NotImplementedException();
    }
    // Method to toggle the "Is Active" state
    private void ToggleIsActive()
    {
        IsActive = !IsActive;  // Toggle the IsActive boolean
    }
}
