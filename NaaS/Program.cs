using System.Text.Json;
using System.Text.Json.Serialization;

namespace NaaS;

public class Program {
    public static void Main(string[] args) {
        WebApplicationBuilder builder = WebApplication.CreateSlimBuilder(args);
        builder.Logging.AddFilter("Microsoft.AspNetCore", LogLevel.Warning);

        WebApplication app = builder.Build();
        //app.UseHttpsRedirection();

        IWebHostEnvironment _env = builder.Environment;
        string dataPath = Path.Combine(_env.ContentRootPath, "reasons.json");
        string data = File.ReadAllText(dataPath);
        string[] reasons = JsonSerializer.Deserialize(data, AppJsonSerializerContext.Default.StringArray)!;

        byte[][] payloads = new byte[reasons.Length][];
        for (int i = 0; i < reasons.Length; i++) {
            payloads[i] = JsonSerializer.SerializeToUtf8Bytes(reasons[i], AppJsonSerializerContext.Default.String);
        }

        app.MapGet("/", (HttpContext context) => {
            byte[] payload = payloads[Random.Shared.Next(payloads.Length)];
            context.Response.ContentType = "application/json; charset=utf-8";
            context.Response.ContentLength = payload.Length;
            return context.Response.Body.WriteAsync(payload.AsMemory(), context.RequestAborted).AsTask();
        });

        app.Run();
    }
}

[JsonSerializable(typeof(string))]
[JsonSerializable(typeof(string[]))]
internal partial class AppJsonSerializerContext : JsonSerializerContext;
