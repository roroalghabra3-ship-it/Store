using System;
using System.Collections.Generic;
using System.Text;
using Spectre.Console;

namespace Utilities
{
    public static class UiExecutor
    {
        public static void Run(Action action, bool clearOnRetry = true)
        {
            while (true)
            {
                try
                {
                    action();
                    break;
                }
                catch (Exception ex)
                {
                    AnsiConsole.MarkupLine($"[red]{ex.Message}[/]");
                    AnsiConsole.MarkupLine("[grey]Press any key to try again or ESC to cancel...[/]");

                    var key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Escape)
                        break;

                    if (clearOnRetry)
                        Console.Clear();
                }
            }
        }
    }
}
