namespace OnlineMarketplace.Application.DTOs;

public class CategoryDTO : BaseDTO
{
    // public string CategoryId { get; set; }
    public string Name { get; set; }
    public string NameFa { get; set; }
    public string Description { get; set; }
    public string ParentCategoryId {  get; set; }  
    public DateTime CreateAt { get; set; }
    public DateTime UpdateAt { get; set; }
}
