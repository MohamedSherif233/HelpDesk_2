using Microsoft.EntityFrameworkCore;
using HelpDesk.DAL;
using Microsoft.Extensions.DependencyInjection;
using HelpDesk.BL.Servises;

var builder = WebApplication.CreateBuilder(args);
var ConnectionString = builder.Configuration.GetConnectionString("Con");


builder.Services.AddDbContext<HelpDesk.DAL.HelpDesk_DbContext>(options =>
    options.UseSqlServer(ConnectionString,
        b => b.MigrationsAssembly("HelpDesk.API")));

builder.Services.AddControllers();


builder.Services.AddScoped<TicketService>();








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
