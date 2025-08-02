using ECAManager.Services.Interfaces;

namespace ECAManager.WebApi.StartUp
{
    public static class ApiEndpointsService
    {
        public static void AddApiEndpoints(this WebApplication app)
        {
            app.MapPost("/meter-reading-uploads", async (HttpRequest request,
                IMeterReadingProcessorService service) =>
            {
                if (!request.HasFormContentType)
                    return Results.BadRequest("Content type must be multipart/form-data.");

                var form = await request.ReadFormAsync();
                var file = form.Files.GetFile("file");
                if (file == null)
                    return Results.BadRequest("No file uploaded.");

                using var stream = file.OpenReadStream();
                using var reader = new StreamReader(stream);
                var csvContent = await reader.ReadToEndAsync();
                
                var processed = await service.ProcessMeterReadingsAsync(csvContent);               

                return Results.Ok(processed.Value);
            });

        }
        
    }
}
