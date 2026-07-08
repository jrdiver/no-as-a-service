using System.Security.Cryptography;
using System.Text.Json;

namespace NaaS;

public class Program {
    private static readonly RandomNumberGenerator Rng = RandomNumberGenerator.Create();

    public static void Main(string[] args) {
        var builder = WebApplication.CreateBuilder(args);

        var app = builder.Build();
        //app.UseHttpsRedirection();

        IWebHostEnvironment _env = builder.Environment;
        string dataPath = Path.Combine(_env.ContentRootPath, "reasons.json");
        string data = File.ReadAllText(dataPath);
        string[] reasons = JsonSerializer.Deserialize<string[]>(data)!;

        app.MapGet("/", () => {
            string no = reasons[RandomNumberGenerator.GetInt32(reasons.Length)];
            return Results.Json(no);
        });

        app.Run();
    }
}
