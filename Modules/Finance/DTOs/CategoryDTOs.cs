using System.ComponentModel.DataAnnotations;

namespace SmartFinance.API.Modules.Finance.DTOs;

public class CreateCategoryDto
{
    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string Name { get; set; }

    [Required]
    [RegularExpression("^(Income|Expense)$", ErrorMessage = "Type must be either Income or Expense")]
    public string Type { get; set; }
}

public class UpdateCategoryDto
{
    [Required]
    public int Id { get; set; }

    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string Name { get; set; }
}

public class CategoryResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Type { get; set; }
    public DateTime CreatedAt { get; set; }
}
