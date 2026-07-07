using KilicDenizLogistic.DataAccess;
using KilicDenizLogistic.Business;
using KilicDenizLogistic.Business.Hubs;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices.Marshalling;

var builder = WebApplication.CreateBuilder(args);

// 1. CORS Politikasını Tanımlıyoruz
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy => policy.WithOrigins("http://localhost:5173")
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .AllowCredentials()); // SignalR için bu satır şarttır!
});

builder.Services.AddControllers();

// 2. SignalR Servisini Kaydediyoruz (Dün eklediğimiz kısım)
builder.Services.AddSignalR();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 3. CORS Güvenlik Kapısını Açıyoruz (Tam UseAuthorization üstünde)
app.UseCors("AllowReactApp");

app.UseAuthorization();

app.MapControllers();

// 4. SignalR Hub Yolunu Haritalandırıyoruz (Dün eklediğimiz kısım)
app.MapHub<NotificationHub>("/notificationHub");

app.Run();  