using Aiquaa.Domain.Enums;

namespace Aiquaa.Domain.Entities;

public class Character
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public CharacterType Type { get; set; }
    public string Role { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> Powers { get; set; } = new List<string>();

    public Guid AssociatedMythId { get; set; }
    public Myth? AssociatedMyth { get; set; }
}
