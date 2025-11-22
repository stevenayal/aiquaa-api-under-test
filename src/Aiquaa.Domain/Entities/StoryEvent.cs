namespace Aiquaa.Domain.Entities;

public class StoryEvent
{
    public Guid Id { get; set; }
    public Guid MythId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Order { get; set; }
    public string Summary { get; set; } = string.Empty;
    public string KeyLesson { get; set; } = string.Empty;

    public Myth? Myth { get; set; }
}
