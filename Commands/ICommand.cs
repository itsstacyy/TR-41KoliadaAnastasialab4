namespace StarWarsSystem.Commands
{
    /// <summary>
    /// Інтерфейс для всіх команд системи
    /// Гарантує створення методів для виконання команд та відображення довідки
    /// </summary>
    public interface ICommand
    {
        /// <summary>
        /// Назва команди (як її вводити в терміналі)
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Опис команди
        /// </summary>
        string Description { get; }

        /// <summary>
        /// Виконати команду з заданими аргументами
        /// </summary>
        /// <param name="args">Аргументи команди</param>
        void Execute(string[] args);

        /// <summary>
        /// Показати довідку по використанню команди
        /// </summary>
        void ShowHelp();
    }
}