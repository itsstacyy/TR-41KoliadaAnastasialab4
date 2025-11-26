using System;

namespace StarWarsSystem.Commands.Base
{
    /// <summary>
    /// Базовий клас для команд з спільною функціональністю
    /// </summary>
    public abstract class BaseCommand : ICommand
    {
        public abstract string Name { get; }
        public abstract string Description { get; }

        public abstract void Execute(string[] args);

        public virtual void ShowHelp()
        {
            Console.WriteLine($"\nДовідка: {Name}");
            Console.WriteLine($"Опис: {Description}");
            Console.WriteLine($"Використання: {GetUsage()}");
            ShowExamples();
        }

        protected abstract string GetUsage();

        protected virtual void ShowExamples()
        {
            // Override in derived classes if needed
        }

        protected void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Помилка: {message}");
            Console.ResetColor();
        }

        protected void PrintSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"{message}");
            Console.ResetColor();
        }

        protected void PrintInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"{message}");
            Console.ResetColor();
        }
    }
}