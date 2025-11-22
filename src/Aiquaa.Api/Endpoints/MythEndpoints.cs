using Aiquaa.Application.DTOs;
using Aiquaa.Application.Validators;
using Aiquaa.Domain.Entities;
using Aiquaa.Infrastructure.Persistence;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aiquaa.Api.Endpoints;

public static class MythEndpoints
{
    public static void MapMythEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/myths").WithTags("Myths");

        group.MapGet("/", async (AiquaaDbContext db) =>
        {
            return await db.Myths
                .Select(m => new MythDto(
                    m.Id, m.Name, m.OriginRegion, m.Era.ToString(), m.ShortSummary, m.FullStory, m.Category.ToString(), m.IsNatureGuardian, m.DangerLevel.ToString(),
                    new List<CharacterDto>(), new List<LocationDto>(), new List<StoryEventDto>()
                ))
                .ToListAsync();
        })
        .WithName("GetMyths")
        .WithOpenApi();

        group.MapGet("/{id}", async (Guid id, AiquaaDbContext db) =>
        {
            var myth = await db.Myths.FindAsync(id);
            if (myth == null) return Results.NotFound();

            return Results.Ok(new MythDto(
                myth.Id, myth.Name, myth.OriginRegion, myth.Era.ToString(), myth.ShortSummary, myth.FullStory, myth.Category.ToString(), myth.IsNatureGuardian, myth.DangerLevel.ToString(),
                new List<CharacterDto>(), new List<LocationDto>(), new List<StoryEventDto>()
            ));
        })
        .WithName("GetMythById")
        .WithOpenApi();

        group.MapGet("/{id}/full", async (Guid id, AiquaaDbContext db) =>
        {
            var myth = await db.Myths
                .Include(m => m.Characters)
                .Include(m => m.Locations)
                .Include(m => m.StoryEvents)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (myth == null) return Results.NotFound();

            return Results.Ok(new MythDto(
                myth.Id, myth.Name, myth.OriginRegion, myth.Era.ToString(), myth.ShortSummary, myth.FullStory, myth.Category.ToString(), myth.IsNatureGuardian, myth.DangerLevel.ToString(),
                myth.Characters.Select(c => new CharacterDto(c.Id, c.Name, c.Type.ToString(), c.Role, c.Description, c.Powers)).ToList(),
                myth.Locations.Select(l => new LocationDto(l.Id, l.Name, l.Region, l.Description, l.RiskLevel.ToString())).ToList(),
                myth.StoryEvents.Select(e => new StoryEventDto(e.Id, e.Title, e.Order, e.Summary, e.KeyLesson)).ToList()
            ));
        })
        .WithName("GetMythFull")
        .WithOpenApi();

        group.MapPost("/", async (CreateMythDto dto, IValidator<CreateMythDto> validator, AiquaaDbContext db) =>
        {
            var validationResult = await validator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return Results.ValidationProblem(validationResult.ToDictionary());
            }

            var myth = new Myth
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                OriginRegion = dto.OriginRegion,
                Era = dto.Era,
                ShortSummary = dto.ShortSummary,
                FullStory = dto.FullStory,
                Category = dto.Category,
                IsNatureGuardian = dto.IsNatureGuardian,
                DangerLevel = dto.DangerLevel
            };

            db.Myths.Add(myth);
            await db.SaveChangesAsync();

            return Results.Created($"/myths/{myth.Id}", myth);
        })
        .WithName("CreateMyth")
        .WithOpenApi();

        group.MapPut("/{id}", async (Guid id, CreateMythDto dto, IValidator<CreateMythDto> validator, AiquaaDbContext db) =>
        {
            var validationResult = await validator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return Results.ValidationProblem(validationResult.ToDictionary());
            }

            var myth = await db.Myths.FindAsync(id);
            if (myth == null) return Results.NotFound();

            myth.Name = dto.Name;
            myth.OriginRegion = dto.OriginRegion;
            myth.Era = dto.Era;
            myth.ShortSummary = dto.ShortSummary;
            myth.FullStory = dto.FullStory;
            myth.Category = dto.Category;
            myth.IsNatureGuardian = dto.IsNatureGuardian;
            myth.DangerLevel = dto.DangerLevel;

            await db.SaveChangesAsync();

            return Results.NoContent();
        })
        .WithName("UpdateMyth")
        .WithOpenApi();

        group.MapDelete("/{id}", async (Guid id, AiquaaDbContext db) =>
        {
            var myth = await db.Myths.FindAsync(id);
            if (myth == null) return Results.NotFound();

            db.Myths.Remove(myth);
            await db.SaveChangesAsync();

            return Results.NoContent();
        })
        .WithName("DeleteMyth")
        .WithOpenApi();
    }
}
