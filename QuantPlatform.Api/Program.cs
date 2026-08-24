using QuantPlatform.Application.MarketData;
using QuantPlatform.Infrastructure.MarketData.AlphaVantage;

var builder = WebApplication.CreateBuilder(args);

var alphaVantageOptions =
    builder.Configuration
        .GetSection(AlphaVantageOptions.SectionName)
        .Get<AlphaVantageOptions>()
    ?? throw new InvalidOperationException(
        "AlphaVantage configuration is missing.");

builder.Services.AddSingleton(alphaVantageOptions);

builder.Services.AddHttpClient<AlphaVantageClient>(client =>
{
    client.BaseAddress = new Uri("https://www.alphavantage.co/");
});
builder.Services.AddScoped<IMarketDataProvider>(
    provider => provider.GetRequiredService<AlphaVantageClient>());
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
