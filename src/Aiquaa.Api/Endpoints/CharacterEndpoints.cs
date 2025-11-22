using Aiquaa.Application.DTOs;
using Aiquaa.Application.Validators;
using Aiquaa.Domain.Entities;
using Aiquaa.Infrastructure.Persistence;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aiquaa.Api.Endpoints;

public static class CharacterEndpoints
{
    public static void MapCharacterEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/characters").WithTags("Characters");

        group.MapGet("/", async (AiquaaDbContext db) =>
        {
            return await db.Characters
                .Select(c => new CharacterDto(c.Id, c.Name, c.Type.ToString(), c.Role, c.Description, c.Powers))
                .ToListAsync();
        })
        .WithName("GetCharacters")
        .WithOpenApi();

        group.MapGet("/{id}", async (Guid id, AiquaaDbContext db) =>
        {
            var character = await db.Characters.FindAsync(id);
            if (character == null) return Results.NotFound();

            return Results.Ok(new CharacterDto(character.Id, character.Name, character.Type.ToString(), character.Role, character.Description, character.Powers));
        })
        .WithName("GetCharacterById")
        .WithOpenApi();

        group.MapPost("/", async (CreateCharacterDto dto, IValidator<CreateCharacterDto> validator, AiquaaDbContext db) =>
        {
            var validationResult = await validator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return Results.ValidationProblem(validationResult.ToDictionary());
            }

            var character = new Character
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Type = dto.Type,
                Role = dto.Role,
                Description = dto.Description,
                Powers = dto.Powers,
                AssociatedMythId = dto.AssociatedMythId
            };

            db.Characters.Add(character);
            await db.SaveChangesAsync();

            return Results.Created($"/characters/{character.Id}", character);
        })
        .WithName("CreateCharacter")
        .WithOpenApi();
    }
}
