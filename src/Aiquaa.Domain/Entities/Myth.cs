using Aiquaa.Domain.Enums;

namespace Aiquaa.Domain.Entities;

public class Myth
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string OriginRegion { get; set; } = string.Empty;
    public MythEra Era { get; set; }
    public string ShortSummary { get; set; } = string.Empty;
    public string FullStory { get; set; } = string.Empty;
    public MythCategory Category { get; set; }
    public bool IsNatureGuardian { get; set; }
    public DangerLevel DangerLevel { get; set; }

    // Navigation properties
    public ICollection<Character> Characters { get; set; } = new List<Character>();
    public ICollection<Location> Locations { get; set; } = new List<Location>();
    public ICollection<StoryEvent> StoryEvents { get; set; } = new List<StoryEvent>();
}
