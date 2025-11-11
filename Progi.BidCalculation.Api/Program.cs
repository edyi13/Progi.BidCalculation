using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using Microsoft.OpenApi.Models;
using Progi.BidCalculation.Api.Validators;
using Progi.BidCalculation.Domain.Interfaces;
using Progi.BidCalculation.Domain.Services;
using Progi.BidCalculation.Dto;
using Progi.BidCalculation.Interfaces;
using Progi.BidCalculation.UseCases;
using FluentValidation;
using FluentValidation.Results;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

// plaform services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Progi Bid Calculation API",
        Version = "v1",
        Description = "Calulates fees and total for vehicle auctions"
    });
});

// cors configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsConfig", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173", "http://progi-vue-app.s3-website-us-east-1.amazonaws.com")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// dependency injection configuration
builder.Services.AddValidatorsFromAssemblyContaining<RequestValidator>();
// use singleton for stateless services
builder.Services.AddSingleton<IFeeRule, BasicBuyerFeeRule>();
builder.Services.AddSingleton<IFeeRule, SellerSpecialFeeRule>();
builder.Services.AddSingleton<IFeeRule, AssociationFeeRule>();
builder.Services.AddSingleton<IFeeRule, StorageFeeRule>();

builder.Services.AddSingleton<IFeeCalculator, FeeCalculator>();

builder.Services.AddSingleton<ICalculateTotalPrice, CalculateTotalPrice>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// endpoints
// recives base price and vehicle type, returns breakdown and total
app.MapPost("/calc/price",
    async (PriceCalculationRequestDto request, ICalculateTotalPrice useCase, IValidator<PriceCalculationRequestDto> validator) =>
    {
        ValidationResult validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
        {
            var errors = validation.Errors
                .Select(e => new { field = e.PropertyName, error = e.ErrorMessage });
            return Results.ValidationProblem(
                validation.Errors.GroupBy(e => e.PropertyName)
                                 .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()));
        }
        
        var result = useCase.Calculate(request.BasePrice, request.VehicleType);

        return Results.Ok(result);
    })
    .WithName("CalculatePrice");

app.UseAuthorization();

app.UseCors("CorsConfig");

app.MapControllers();

app.Run();
