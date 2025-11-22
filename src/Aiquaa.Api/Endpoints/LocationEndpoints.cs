using Aiquaa.Application.DTOs;
using Aiquaa.Application.Validators;
using Aiquaa.Domain.Entities;
using Aiquaa.Infrastructure.Persistence;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aiquaa.Api.Endpoints;

public static class LocationEndpoints
{
    public static void MapLocationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/locations").WithTags("Locations");

        group.MapGet("/", async (AiquaaDbContext db) =>
        {
            return await db.Locations
                .Select(l => new LocationDto(l.Id, l.Name, l.Region, l.Description, l.RiskLevel.ToString()))
                .ToListAsync();
        })
        .WithName("GetLocations")
        .WithOpenApi();

        group.MapGet("/{id}", async (Guid id, AiquaaDbContext db) =>
        {
            var location = await db.Locations.FindAsync(id);
            if (location == null) return Results.NotFound();

            return Results.Ok(new LocationDto(location.Id, location.Name, location.Region, location.Description, location.RiskLevel.ToString()));
        })
        .WithName("GetLocationById")
        .WithOpenApi();

        group.MapPost("/", async (CreateLocationDto dto, IValidator<CreateLocationDto> validator, AiquaaDbContext db) =>
        {
            var validationResult = await validator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return Results.ValidationProblem(validationResult.ToDictionary());
            }

            var location = new Location
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Region = dto.Region,
                Description = dto.Description,
                RiskLevel = dto.RiskLevel
            };

            db.Locations.Add(location);
            await db.SaveChangesAsync();

            return Results.Created($"/locations/{location.Id}", location);
        })
        .WithName("CreateLocation")
        .WithOpenApi();
    }
}
