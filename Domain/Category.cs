

namespace Domain;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; }

    public string PersonName { get; set; } = string.Empty;      // NEW
    public string Email { get; set; } = string.Empty;     // NEW
    public bool IsActive { get; set; }
    public string FavoriteColor { get; set; } = "red";




}
