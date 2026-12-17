using System;
using System.Collections.Generic;
using System.Text;

namespace spractice.Config
{
    public class TestSettings
    {
        public string BaseUrl { get; set; }

        public BrowserSettings Browser { get; set; }

        public int Timeout { get; set; }

        public string Username { get; set; }

        public string Password { get; set; }
    }

    public class BrowserSettings
    {
        public string Name { get; set; }

        public bool Headless { get; set; }

        public int SlowMo { get; set; }
    }
}
