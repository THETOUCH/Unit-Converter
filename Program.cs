using System.Runtime.InteropServices;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Allow serving static files from "html" folder
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "html")),
    RequestPath = ""
});

app.Run(async (context) =>
{
    context.Response.ContentType = "text/html; charset=utf-8";

    if (context.Request.Path == "/postlength")
    {
        await Calculation.CalculateLength(context);
    }
    else if (context.Request.Path == "/postweight")
    {
        await Calculation.CalculateWeight(context);
    }
    else if (context.Request.Path == "/posttemperature")
    {
        await Calculation.CalculateTemperature(context);
    }
    else
    {
        await context.Response.SendFileAsync("html/index.html");
    }
});

app.Run();



class Calculation
{
    public static async Task CalculateLength(HttpContext context)
    {
        Dictionary<string, decimal> dictionary = new Dictionary<string, decimal>
        {
            ["millimeter"] = 0.001m,
            ["centimeter"] = 0.01m,
            ["meter"] = 1m,
            ["kilometer"] = 1000m,
            ["inch"] = 0.0254m,
            ["foot"] = 0.3048m,
            ["yard"] = 0.9144m,
            ["mile"] = 1609.344m
        };
        Dictionary<string, string> dictionary2 = new Dictionary<string, string>
        {
            ["millimeter"] = "mm",
            ["centimeter"] = "cm",
            ["meter"] = "m",
            ["kilometer"] = "km",
            ["inch"] = "in",
            ["foot"] = "ft",
            ["yard"] = "yd",
            ["mile"] = "mi"
        };
        IFormCollection form = context.Request.Form;
        string value = form["value"];
        string from = form["convertfrom"];
        string to = form["converto"];

        decimal valueDecimal = Convert.ToDecimal(value);

        decimal answer = valueDecimal * dictionary[from] / dictionary[to];
        await context.Response.WriteAsync(
        $"<div>" +
        $"<p>Result of your calculation</p>" +
        $"<p>{valueDecimal} {dictionary2[from]} = {answer} {dictionary2[to]}</p>" +
        $"<a href='/'><button>Reset</button></a>" +
        $"</div>");
    }
    public static async Task CalculateWeight(HttpContext context)
    {
        Dictionary<string, decimal> dictionary = new Dictionary<string, decimal>
        {
            ["milligram"] = 0.000001m,
            ["gram"] = 0.001m,
            ["kilogram"] = 1m,
            ["tonne"] = 1000m,
            ["ounce"] = 0.0283495m,
            ["pound"] = 0.453592m
        };
        Dictionary<string, string> dictionary1 = new Dictionary<string, string>
        {
            ["milligram"] = "mg",
            ["gram"] = "g",
            ["kilogram"] = "kg",
            ["tonne"] = "t",
            ["ounce"] = "oz",
            ["pound"] = "lb"
        };
        IFormCollection form = context.Request.Form;
        string value = form["value"];
        string from = form["convertfrom"];
        string to = form["converto"];

        decimal valueDecimal = Convert.ToDecimal(value);

        decimal answer = valueDecimal * dictionary[from] / dictionary[to];
        await context.Response.WriteAsync(
        $"<div>" +
        $"<p>Result of your calculation</p>" +
        $"<p>{valueDecimal} {dictionary1[from]} = {answer} {dictionary1[to]}</p>" +
        $"<a href='/'><button>Reset</button></a>" +
        $"</div>");
    }
    public static async Task CalculateTemperature(HttpContext context)
    {
        Dictionary<string, Func<decimal, decimal>> dictionary = new Dictionary<string, Func<decimal, decimal>>
        {
            ["celsius"] = x => x,
            ["fahrenheit"] = x => (x - 32m) * 5m / 9m,
            ["kelvin"] = x => x - 273.15m
        };
        Dictionary<string, string> dictionary1 = new Dictionary<string, string>
        {
            ["celsius"] = "°C",
            ["fahrenheit"] = "°F",
            ["kelvin"] = "K"
        };
        IFormCollection form = context.Request.Form;
        string value = form["value"];
        string from = form["convertfrom"];
        string to = form["converto"];
        decimal valueDecimal = Convert.ToDecimal(value);

        // сначала переводим в базовую единицу (Celsius)
        decimal valueInCelsius = dictionary[from](valueDecimal);

        // потом из базовой единицы в целевую
        decimal answer = to switch
        {
            "celsius" => valueInCelsius,
            "fahrenheit" => valueInCelsius * 9m / 5m + 32m,
            "kelvin" => valueInCelsius + 273.15m,
            _ => throw new Exception("Unknown unit")
        };

        await context.Response.WriteAsync(
            $"<div>" +
            $"<p>Result of your calculation</p>" +
            $"<p>{valueDecimal} {dictionary1[from]} = {answer} {dictionary1[to]}</p>" +
            $"<a href='/temperature.html'><button>Reset</button></a>" +
            $"</div>");
    }
}