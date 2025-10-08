using Microsoft.Identity.Client;

namespace OnlineMarketplace.Application.DTOs;

public class FeatureDTO : BaseDTO
{
    public string Name { get; set; } = default!;
}
