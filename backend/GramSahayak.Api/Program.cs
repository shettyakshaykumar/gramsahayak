using GramSahayak.Application;
using GramSahayak.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddCors(options => options.AddPolicy("frontend", policy =>
    policy.WithOrigins("http://localhost:4200", "http://127.0.0.1:4200").AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddSingleton<ISchemeRepository>(_ => new JsonSchemeRepository(builder.Environment.ContentRootPath));
builder.Services.AddScoped<ISchemeService, SchemeService>();
builder.Services.AddScoped<IAIConversationService, MockAIConversationService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) app.MapOpenApi();

app.UseCors("frontend");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
