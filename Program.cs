using Microsoft.OpenApi.Models; 
using Swashbuckle.AspNetCore.SwaggerGen;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddSwaggerGen(options =>
{
    
    options.SwaggerDoc("all", new OpenApiInfo
    {
        Title = "Full API",
        Version = "v1"
    });

    
    options.SwaggerDoc("limited", new OpenApiInfo
    {
        Title = "Limited API",
        Version = "v1"
    });

  
    options.DocInclusionPredicate((docName, apiDesc) =>
    {
        if (docName == "all")
            return true;

        if (docName == "limited")
        {
            var hasAttr = apiDesc.CustomAttributes().Any(attr => attr.GetType() == typeof(ShowInLimitedSwaggerAttribute));
            return hasAttr;
        }

        return false;
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();


    app.UseSwagger();

    // UI for "all"
    app.Map("/swagger/all", subApp =>
    {
        subApp.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/all/swagger.json", "All APIs");
            options.RoutePrefix = string.Empty; 
        });
    });

    // UI for "limited"
    app.Map("/swagger/limited", subApp =>
    {
        subApp.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/limited/swagger.json", "Limited APIs");
            options.RoutePrefix = string.Empty;  
        });
    });
}

app.UseAuthorization();
app.MapControllers();
app.Run();
