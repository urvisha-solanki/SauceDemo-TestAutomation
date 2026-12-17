using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace spractice.TestData
{
    public static class TestDataReader
    {
        private static readonly IConfiguration Configuration;

        static TestDataReader()
        {
            string filePath = Path.Combine(
                AppContext.BaseDirectory,
                "TestData",
                "LoginData.json"
            );

            Configuration = new ConfigurationBuilder()
                .AddJsonFile(filePath, optional: false)
                .Build();
        }

        public static string GetValue(string key)
        {
            return Configuration[key]
                ?? throw new Exception($"Test data not found: {key}");
        }
    }
}
