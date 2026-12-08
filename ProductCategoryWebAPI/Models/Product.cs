using System.ComponentModel.DataAnnotations;

namespace ProductCategoryWebAPI.Models;

public class Product
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int Stock { get; set; }

    //public int CategoryId { get; set; }   //Внешний ключ для связи товаров и категорий

    //public Category? Category { get; set; }
}