using Google.GenAI;
using HotelManagement.Api.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<Client>(sp =>
{
var apiKey = Environment.GetEnvironmentVariable("GOOGLE_AI_API_KEY");
return new Google.GenAI.Client(apiKey: apiKey);
});

builder.Services.AddScoped<AiSevice>();

builder.WebHost.UseKestrel(options =>
{
    options.ListenAnyIP(5000);
});

var app = builder.Build();

app.MapOpenApi();
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
