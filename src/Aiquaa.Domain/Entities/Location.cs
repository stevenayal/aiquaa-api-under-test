using Aiquaa.Domain.Enums;

namespace Aiquaa.Domain.Entities;

public class Location
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public LocationRiskLevel RiskLevel { get; set; }

    public ICollection<Myth> AssociatedMyths { get; set; } = new List<Myth>();
}
