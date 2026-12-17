using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace spractice.Helpers
{
    public static class ScreenshotHelper
    {
        public static async Task TakeScreenshotAsync(
           IPage page,
           string fileName)
        {
            string folderPath = Path.Combine(
                AppContext.BaseDirectory,
                "Screenshots");

            Directory.CreateDirectory(folderPath);

            string filePath = Path.Combine(
                folderPath,
                fileName);

            await page.ScreenshotAsync(
                new PageScreenshotOptions
                {
                    Path = filePath,
                    FullPage = true
                });
        }
    }
}
