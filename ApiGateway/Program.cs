var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddHttpClient("yarp")
    .ConfigureHttpClient(c =>
    {
        c.Timeout = TimeSpan.FromSeconds(15);
    });
builder.Services
    .AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/file-storing/swagger/v1/swagger.json", "File Storing API");
        options.SwaggerEndpoint("/file-analysis/swagger/v1/swagger.json", "File Analysis API");
    });
}

app.Use(async (ctx, next) =>
{
    await next();

    if (ctx.Response.StatusCode is 502 or 503)
    {
        ctx.Response.ContentType = "application/json";
        await ctx.Response.WriteAsync("""
                                      {
                                        "error": "SERVICE_UNAVAILABLE",
                                        "message": "Service is temporarily unavailable"
                                      }
                                      """);
    }
});

app.MapReverseProxy();

app.Run();
