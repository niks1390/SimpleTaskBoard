using Microsoft.EntityFrameworkCore;
using SimpleTaskBoard.src.SimpleTaskBoard.Core.Interfaces;
using SimpleTaskBoard.src.SimpleTaskBoard.Infrastructure;
using SimpleTaskBoard.src.SimpleTaskBoard.Api.Services;


var builder = WebApplication.CreateBuilder(args);


// Database setup
builder.Services.AddDbContext<ApplicationDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


// Register services
builder.Services.AddScoped<ITaskService, TaskService>();


// Blob configuration (optional)
//var blobConn = builder.Configuration.GetSection("AzureBlob:ConnectionString").Value;
//var blobContainer = builder.Configuration.GetSection("AzureBlob:Container").Value;
//if (!string.IsNullOrEmpty(blobConn))
//{
//    builder.Services.AddSingleton(new BlobService(blobConn, blobContainer));
//}


// Add controllers and Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();
app.MapControllers();


app.Run();