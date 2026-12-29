using Google.GenAI;
using HotelManagement.Api.Domain.Interfaces;
using HotelManagement.Api.Domain.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IHotelService,HotelService>();
builder.Services.AddScoped<IRoomService, RoomService>();
builder.Services.AddScoped<IAttachmentService, AttachmentService>();
builder.Services.AddScoped<IRoomAttachmentService, RoomAttachmentService>();

builder.Services.AddAutoMapper(i =>
{
    i.AddProfile<HotelManagement.Api.Domain.Mappers.HotelMapper>();
});

builder.Services.AddDbContext<HotelManagement.Api.Core.Database.HotelDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    options.UseNpgsql(connectionString);
});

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
