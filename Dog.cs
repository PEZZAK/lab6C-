using System;

namespace Lab6
{
    /// <summary>
    /// Класс, представляющий собаку, способную издавать звук (для демонстрации интерфейса <see cref="IMeowable"/>).
    /// </summary>
    public class Dog : IMeowable
    {
        /// <summary>
        /// Кличка собаки.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="Dog"/>.
        /// </summary>
        /// <param name="name">Кличка собаки.</param>
        /// <exception cref="ArgumentException">Если кличка пуста.</exception>
        public Dog(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Кличка собаки не может быть пустой.", nameof(name));
            }

            Name = name;
        }

        /// <summary>
        /// Издаёт звук, аналогичный мяуканью (для демонстрации интерфейса).
        /// </summary>
        public void Meow()
        {
            Console.WriteLine($"{Name}: мяу! (но это собака)");
        }
    }
}