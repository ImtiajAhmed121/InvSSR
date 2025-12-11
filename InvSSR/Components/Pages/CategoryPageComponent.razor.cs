using Blazorise;
using Blazorise.DataGrid;
using Domain;

namespace InvSSR.Components.Pages;

public partial class CategoryPageComponent
{
    List<Category> Categories { get; set; } = new();
    DataGrid<Category> _GridRef { get; set; } = new();

    private Modal modalRef;

    private string CategoryName = string.Empty;
    private string PersonName = string.Empty;
    private string Email = string.Empty;

    private bool enabled;
    private Category? category;
    private string SelectedColor { get; set; } = "red";
    Task OnCheckedValueChanged(string value)
    {
        SelectedColor = value;

        return Task.CompletedTask;
    }

    protected override Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            Categories = db.Categories;
            StateHasChanged();
        }

        return base.OnAfterRenderAsync(firstRender);
    }

    private void AddCategory()
    {
        category = null;
        CategoryName = string.Empty;
        PersonName = string.Empty;
        Email = string.Empty;
        enabled = true;

        SelectedColor = "red";

        modalRef.Show();
    }

    private void EditCategory(Category item)
    {
        category = item;

        CategoryName = item.Name;
        PersonName = item.PersonName;
        Email = item.Email;
        enabled = item.IsActive;

        SelectedColor = item.FavoriteColor;

        StateHasChanged();
        modalRef.Show();
    }

    private async Task ConfirmDeleteCategory(Category item)
    {
        bool? confirmed = await MessageService.Confirm(
            "Are you sure you want to delete this category?",
            "Delete Confirmation"
        );

        if (confirmed == true)
        {
            db.Categories.Remove(item);
            Categories = db.Categories;
            StateHasChanged();
        }
    }
    private Task ShowModal() => modalRef.Show();
    private Task HideModal() => modalRef.Hide();

    private void SaveCategory()
    {
        // Basic validation
        if (string.IsNullOrWhiteSpace(CategoryName) ||
            string.IsNullOrWhiteSpace(PersonName) ||
            string.IsNullOrWhiteSpace(Email) ||
            !Email.Contains("@"))
        {
            return;
        }

        if (category == null)
        {
            int Id = db.Categories.Count > 0 ? db.Categories.Max(x => x.Id) + 1 : 1;

            var newCategory = new Category
            {
                Id = Id,
                Name = CategoryName,
                PersonName = PersonName,
                Email = Email,
                IsActive = enabled,
                FavoriteColor = SelectedColor
            };

            db.Categories.Add(newCategory);
        }
        else
        {
            category.Name = CategoryName;
            category.PersonName = PersonName;
            category.Email = Email;
            category.IsActive = enabled;
            category.FavoriteColor = SelectedColor;
        }

        Categories = db.Categories;
        HideModal();
        StateHasChanged();
    }

    void ValidateEmail(ValidatorEventArgs e)
    {
        var email = Convert.ToString(e.Value);

        e.Status =
            string.IsNullOrEmpty(email) ? ValidationStatus.None :
            email.Contains("@") ? ValidationStatus.Success :
            ValidationStatus.Error;
    }
}
