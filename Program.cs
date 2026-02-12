using ChatGPT.Models.Response;
using ChatGPT.Repository;
using ChatGPT.Repository.IRepository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<IModelRepository, ModelRepository>();
builder.Services.AddScoped<ISqlFactoryRepository, SqlFactoryRepository>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient();

builder.Services.Configure<ConnectionStrings>(builder.Configuration.GetSection("ConnectionStrings"));
builder.Services.Configure<Settings>(builder.Configuration.GetSection("Values"));

builder.Services.AddScoped<ISqlFactoryRepository, SqlFactoryRepository>();
builder.Services.AddScoped<IModelRepository, ModelRepository>();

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
