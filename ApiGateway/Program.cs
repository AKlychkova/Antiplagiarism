var builder = WebApplication.CreateBuilder(args);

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

app.MapReverseProxy();

app.Run();
