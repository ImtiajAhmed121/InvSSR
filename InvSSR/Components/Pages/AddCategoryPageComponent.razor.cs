using Domain;
using Microsoft.AspNetCore.Components;
 
namespace InvSSR.Components.Pages;
public partial class AddCategoryPageComponent
{
    string CategoryName;
    bool IsActive;
    [Parameter] public int CategoryId { get; set; }

    Category? Category;
    List<Category> categories = new();
    protected override Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            categories = db.Categories;

            Category = db.Categories.Where(x => x.Id == CategoryId).FirstOrDefault();

            if (Category != null)
            {
                CategoryName = Category.Name;
                IsActive = Category.IsActive;
            }
            StateHasChanged();
        }
        return base.OnAfterRenderAsync(firstRender);
    }

    private void SaveCategory()
    {
        if (Category == null)
        {
            int Id = 1;
            if (db.Categories.Count > 0)
            {
                Id = db.Categories.Max(x => x.Id) + 1;
            }
            var Category = new Category
            {
                Id = Id,
                Name = CategoryName,
                IsActive = IsActive
            };

            db.Categories.Add(Category);
        }
        else
        {
            Category.Name = CategoryName;
            Category.IsActive = IsActive;
        }

        NavManager.NavigateTo("/Categories");
    }
}
