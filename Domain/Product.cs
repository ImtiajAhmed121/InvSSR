
namespace Domain;

public class Product
{
    public int Id { get; set; } 
    public string? Name { get; set; }
    public string? Category { get; set; }
    public string? CategoryModel { get; set; }
    public double Rate { get; set; }

    public string? ManufcatureCompany {  get; set; }



    public DateTime ExpireDate { get; set; }
    public bool IsActive { get; set; } = true;
}
