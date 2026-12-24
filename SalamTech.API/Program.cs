using Helper.Secuirty;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Twilio;
using Twilio.Rest.Verify.V2.Service;

namespace SalamTech.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            // Set EPPlus License Context
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            var hasher = new PasswordHasher();
            string rawPassword = "a123456";
            string hashedPassword = hasher.HashPassword(rawPassword);

            Console.WriteLine("Hashed Password:");
            Console.WriteLine(hashedPassword);

            var hasher2 = new PasswordHasher();
            bool match = hasher2.VerifyHashedPassword("123456", "sha1:64000:18:jtn+i9OhqhGFoBb87ffzYUPne4/3nwFq:K+NQlYoWW3Ja12pO99uzQ6J/");

            Console.WriteLine(match ? "Matched ✅" : "❌ Not matched");

            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}
