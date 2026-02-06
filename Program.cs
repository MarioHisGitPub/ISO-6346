using System;
using Gtk;

namespace ContainerValidatorApp
{
    class Program
    {
        static void Main()
        {
            Application.Init();
            new MainWindow();
            Application.Run();
        }
    }
}