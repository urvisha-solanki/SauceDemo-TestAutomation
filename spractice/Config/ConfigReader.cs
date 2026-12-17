using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace spractice.Config
{
    public  static class ConfigReader
    {
        public static TestSettings Settings { get; private set; }
        static ConfigReader()
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            Settings = configuration.Get<TestSettings>();
        }

    }
}
