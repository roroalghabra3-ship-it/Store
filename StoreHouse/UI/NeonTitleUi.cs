using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace StorehouseMangmentTest.UI
{
    public static class NeonTitleUi
    {

    

        public static void Draw()
        {
            var colors = new[]
            {
                Color.Cyan1,
                Color.MediumPurple,
                Color.HotPink
            };

            var color = colors[
                (int)(DateTime.Now.TimeOfDay.TotalSeconds / 3) % colors.Length
            ];

            var title = new FigletText("Store Manager")
                .Centered()
                .Color(color);

            var panel = new Panel(title)
                .Border(BoxBorder.Double)
                .BorderStyle(new Style(color))
                .Expand();

            AnsiConsole.Write(panel);
        }
    }
}
