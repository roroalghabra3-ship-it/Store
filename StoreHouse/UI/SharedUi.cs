using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace StorehouseMangmentTest.UI
{
    public static class SharedUi
    {

        public static void Success(string message)
        {
            AnsiConsole.MarkupLine($"[bold green]✔ {message}[/]");
            Pause();
        }
        public static void Pause()
        {
            AnsiConsole.MarkupLine("[grey]Press any key to continue...[/]");
            Console.ReadKey();
        }
        public static void Error(string message)
        {
            AnsiConsole.MarkupLine($"[red]✖ {message}[/]");
            Pause();
        }

        public static void Header(string title)
        {
            AnsiConsole.Write(new Rule($"[blue]{title}[/]").RuleStyle("grey"));
        }


    }
}
