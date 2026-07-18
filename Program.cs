// Program.cs
// Ini adalah "otak" website kita, ditulis dengan C#. Tugasnya:
// 1. Menyajikan halaman web (file di folder wwwroot)
// 2. Menerima file gambar/video yang di-upload
// 3. Mengingat file apa yang terakhir di-upload (biar muncul lagi walau halaman di-refresh)

using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var uploadsDir = Path.Combine(app.Environment.WebRootPath, "uploads");
var currentFilePath = Path.Combine(app.Environment.ContentRootPath, "current.json");
var allowedTypes = new[] { "image/", "video/" };
const long maxFileSizeBytes = 100 * 1024 * 1024; // 100MB

Directory.CreateDirectory(uploadsDir);

// Sajikan semua file di folder wwwroot (html, css, js, dan hasil upload)
// UseDefaultFiles membuat "/" otomatis membuka index.html
app.UseDefaultFiles();
app.UseStaticFiles();

// Endpoint untuk menerima upload dari form di halaman web
app.MapPost("/upload", async (IFormFile? media) =>
{
    if (media is null || media.Length == 0)
    {
        return Results.BadRequest(new { error = "Tidak ada file yang diterima" });
    }

    if (media.Length > maxFileSizeBytes)
    {
        return Results.BadRequest(new { error = "Ukuran file terlalu besar (maksimal 100MB)" });
    }

    var isAllowed = allowedTypes.Any(prefix => media.ContentType.StartsWith(prefix));
    if (!isAllowed)
    {
        return Results.BadRequest(new { error = "Hanya file gambar atau video yang boleh di-upload" });
    }

    var uniqueName = $"{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}{Path.GetExtension(media.FileName)}";
    var filePath = Path.Combine(uploadsDir, uniqueName);

    await using (var stream = File.Create(filePath))
    {
        await media.CopyToAsync(stream);
    }

    var info = new
    {
        url = $"/uploads/{uniqueName}",
        type = media.ContentType.StartsWith("video/") ? "video" : "image",
    };

    // Simpan info file terakhir supaya muncul lagi saat halaman dibuka ulang
    await File.WriteAllTextAsync(currentFilePath, JsonSerializer.Serialize(info));

    return Results.Ok(info);
}).DisableAntiforgery(); // form publik tanpa login, tidak perlu antiforgery token

// Endpoint untuk mengambil info file terakhir yang di-upload
app.MapGet("/current", async () =>
{
    if (!File.Exists(currentFilePath))
    {
        return Results.Ok((object?)null);
    }

    var json = await File.ReadAllTextAsync(currentFilePath);
    return Results.Content(json, "application/json");
});

app.Run();
