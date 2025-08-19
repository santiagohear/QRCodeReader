using Aspose.BarCode.BarCodeRecognition;
using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace QRCodeReader.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public string Get()
        {
            string codes = string.Empty;
            using (BarCodeReader reader = new BarCodeReader($"C:\\Users\\usuario\\Desktop\\Nexos\\Fabrica\\Carvajal\\EjemplosDocumentos\\qr2.png", DecodeType.QR))
            {
                //Read barcodes
                reader.ReadBarCodes();
                Console.WriteLine("ReadFoundBarCodes:");
                Console.WriteLine($"BarCodes count:{reader.FoundCount.ToString()}");
                foreach (BarCodeResult result in reader.FoundBarCodes)
                {
                    codes += $" code: {result.CodeText}";
                    Console.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                }
                return codes;
            }

            //return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            //{
            //    Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            //    TemperatureC = Random.Shared.Next(-20, 55),
            //    Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            //})
            //.ToArray();
        }
    }
}
