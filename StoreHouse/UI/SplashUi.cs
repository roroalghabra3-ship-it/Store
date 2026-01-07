using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace StorehouseMangmentTest.UI
{
    public static class SplashUi
    {
        public static void ShowSplashScreen()
        {
            var neonColors = new[]
            {
        Color.Cyan1,
        Color.MediumPurple,
        Color.HotPink
    };
            var startTime = DateTime.Now;
            int index = 0;
            while ((DateTime.Now - startTime).TotalSeconds < 2)
            {
                AnsiConsole.Clear();
                var title = new FigletText("Store Manager")
                    .Centered()
                    .Color(neonColors[index]);
                var panel = new Panel(title)
                    .Border(BoxBorder.Double)
                    .BorderStyle(new Style(neonColors[index]))
                    .Padding(1, 1)
                    .Expand();
                AnsiConsole.Write(panel);
                index = (index + 1) % neonColors.Length;
                Thread.Sleep(200);
            }
        }
    }
}
