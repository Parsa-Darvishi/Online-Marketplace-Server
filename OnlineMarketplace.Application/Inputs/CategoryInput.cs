namespace OnlineMarketplace.Application.Inputs;

public class CategoryInput
{
}

public class CreateNewCategoryInput
 {
    public string Name { get; set; }
    public string NameFa { get; set; }
    public string Description { get; set; }
    public string ParentCategoryId { get; set; }
    public DateTime CreateAt { get; set; }
    public DateTime UpdateAt { get; set; }
}

public class UpdateCategoryInput
{
    public int CategoryId { get; set; }
    public string Name { get; set; }
    public string NameFa { get; set; }
    public string Description { get; set; }
    public string ParentCategoryId { get; set; }
    public DateTime CreateAt { get; set; }
    public DateTime UpdateAt { get; set; }
}