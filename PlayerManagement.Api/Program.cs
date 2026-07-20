using MediatR;
using PlayerManagement.Application.Common.Interfaces;
using PlayerManagement.Application.Features.Players.Commands.CreatePlayer;
using PlayerManagement.Contracts.Requests;
using PlayerManagement.Domain.Entities;
using PlayerManagement.Infrastructure.DependencyInjections;
using PlayerManagement.Infrastructure.Persistence.Repositories;
using ContractGender = PlayerManagement.Contracts.Enum.Gender;
using DomainGender = PlayerManagement.Domain.Enum.Gender;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.RegisterInfrastructure(builder.Configuration);
builder.Services.AddScoped<IPlayerRepository,PlayerRepository>();
builder.Services.AddMediatR(configuratuion =>
    configuratuion.RegisterServicesFromAssembly(typeof(CreatePlayerCommand).Assembly)
    ); 


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();


app.MapPost("/players",async (
    CreatePlayerRequest request,
    ISender sender,
    CancellationToken cancelllationToken) =>
{
    var gender = request.Gender switch
    {
        ContractGender.Male => DomainGender.Male,
        ContractGender.Female => DomainGender.Female,
        _ => throw new ArgumentOutOfRangeException(nameof(request.Gender))
    };

    var command = new CreatePlayerCommand(
        request.FirstName,
        request.LastName,
        request.DateOfBirth,
        gender,
        request.Country,
        request.Ranking,
        request.Email,
        request.PhoneNumber,
        request.HeightCm,
        request.WeightKg,
        request.TurnedProfessionalOn);

    var newplayerid = await sender.Send(command);

    return Results.Created($"/players/{newplayerid}", new
    {
        Id = newplayerid
    });

});


app.Run();
