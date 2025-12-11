using Blazorise.DataGrid;
using Domain;

namespace InvSSR.Components.Pages;

public partial class ProductsPageComponent
{
    List<Product> Products { get; set; } = new();
    DataGrid<Product> _GridRef { get; set; } = new();

    protected override Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            Products = db.Products;
            StateHasChanged();
        }
        return base.OnAfterRenderAsync(firstRender);
    }

    private void AddProduct()
    {
        NavManager.NavigateTo("/products-add");
    }

    private void DeleteProduct(Product product)
    {
        db.Products.Remove(product);
    }

    private void EditProduct(Product product)
    {
        NavManager.NavigateTo("/products-add/" + product.Id.ToString());
    }
}
