static int? Quote(string input)
{
    if (!int.TryParse(input, System.Globalization.NumberStyles.None,
        System.Globalization.CultureInfo.InvariantCulture, out int grams)
        || grams is < 1 or > 20000) return null;
    return 200 + ((grams + 499) / 500) * 100;
}

if (args.Contains("--self-test"))
{
    foreach (var (value, expected) in new (string, int?)[] {
        ("0", null), ("x", null), ("500", 300), ("501", 400),
        ("20000", 4200), ("20001", null) })
    {
        if (Quote(value) != expected || Quote(value) != expected)
            throw new Exception($"Unexpected quote for {value}");
    }
    Console.WriteLine("Quote checks passed");
    return;
}

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.MapGet("/quote/{weight}", IResult (string weight) =>
{
    if (Quote(weight) is int cents) return Results.Ok(new { cents });
    return Results.BadRequest(new { error = "invalid_grams" });
});
app.Run();
