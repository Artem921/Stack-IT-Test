using Application;
using Application.Mapping;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using Infrastructure;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.WebSockets;
using Stack_IT_Test;
using Stack_IT_Test.Configuration;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(builder =>
{
    builder
        .RegisterModule(new InfrastructureModule())
        .RegisterModule(new ApplicationModule());
});

builder.Services.AddControllers(options =>
{
})
.ConfigureApplicationPartManager(manager => manager.FeatureProviders.Add(new InternalControllerFeatureProvider()))
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    options.JsonSerializerOptions.WriteIndented = false;
    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
});

builder.Services.AddScoped<WebSocketEndpoint>();
builder.Services.AddAutoMapper(typeof(MapperProfile));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Доверяем заголовкам от nginx (X-Forwarded-Proto, X-Forwarded-For, X-Forwarded-Host)
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor
                     | ForwardedHeaders.XForwardedProto
                     | ForwardedHeaders.XForwardedHost
});

// Swagger включён всегда — доступ к нему ограничивай на уровне nginx, если нужно
app.UseSwagger();
app.UseSwaggerUI();

app.ApplyMigrations();

// UseHttpsRedirection убран: TLS терминируется на nginx, редирект 80->443 уже есть в nginx.conf

app.UseAuthorization();

app.UseWebSockets(new WebSocketOptions
{
    KeepAliveInterval = TimeSpan.FromSeconds(30)
});

app.UseMiddleware<WebSocketMiddleware>();

app.Map("/ws/accrual", async context =>
{
    if (!context.WebSockets.IsWebSocketRequest)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        return;
    }

    using var webSocket = await context.WebSockets.AcceptWebSocketAsync();
    var endpoint = context.RequestServices.GetRequiredService<WebSocketEndpoint>();
    await endpoint.HandleAsync(webSocket, context.RequestAborted);
});

app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

app.Run();
