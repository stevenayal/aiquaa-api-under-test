using Aiquaa.Domain.Enums;

namespace Aiquaa.Application.DTOs;

public record MythDto(
    Guid Id,
    string Name,
    string OriginRegion,
    string Era,
    string ShortSummary,
    string FullStory,
    string Category,
    bool IsNatureGuardian,
    string DangerLevel,
    List<CharacterDto> Characters,
    List<LocationDto> Locations,
    List<StoryEventDto> StoryEvents
);

public record CreateMythDto(
    string Name,
    string OriginRegion,
    MythEra Era,
    string ShortSummary,
    string FullStory,
    MythCategory Category,
    bool IsNatureGuardian,
    DangerLevel DangerLevel
);

public record CharacterDto(
    Guid Id,
    string Name,
    string Type,
    string Role,
    string Description,
    List<string> Powers
);

public record CreateCharacterDto(
    string Name,
    CharacterType Type,
    string Role,
    string Description,
    List<string> Powers,
    Guid AssociatedMythId
);

public record LocationDto(
    Guid Id,
    string Name,
    string Region,
    string Description,
    string RiskLevel
);

public record CreateLocationDto(
    string Name,
    string Region,
    string Description,
    LocationRiskLevel RiskLevel
);

public record StoryEventDto(
    Guid Id,
    string Title,
    int Order,
    string Summary,
    string KeyLesson
);

public record CreateStoryEventDto(
    string Title,
    int Order,
    string Summary,
    string KeyLesson,
    Guid MythId
);
