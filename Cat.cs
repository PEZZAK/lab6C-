using System;
using System.Linq;

namespace Lab6
{
    /// <summary>
    /// Класс, представляющий кота. Кот имеет имя, умеет мяукать и реализует интерфейс <see cref="IMeowable"/>.
    /// </summary>
    public class Cat : IMeowable
    {
        /// <summary>
        /// Имя кота.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="Cat"/>.
        /// </summary>
        /// <param name="name">Имя кота.</param>
        /// <exception cref="ArgumentException">Если имя пустое или состоит из пробелов.</exception>
        public Cat(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Имя кота не может быть пустым.", nameof(name));
            }

            Name = name;
        }

        /// <summary>
        /// Издаёт одно мяуканье: выводит «Имя: мяу!».
        /// </summary>
        public void Meow()
        {
            Console.WriteLine($"{Name}: мяу!");
        }

        /// <summary>
        /// Издаёт мяуканье указанное количество раз, выводя «Имя: мяу-мяу-…-мяу!».
        /// </summary>
        /// <param name="times">Количество мяуканий (должно быть больше нуля).</param>
        /// <exception cref="ArgumentOutOfRangeException">Если <paramref name="times"/> меньше или равно нулю.</exception>
        public void Meow(int times)
        {
            if (times <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(times), "Количество мяуканий должно быть больше нуля.");
            }

            Console.WriteLine($"{Name}: {string.Join("-", Enumerable.Repeat("мяу", times))}!");
        }

        /// <summary>
        /// Возвращает строковое представление кота.
        /// </summary>
        /// <returns>Строка вида "кот: Имя".</returns>
        public override string ToString()
        {
            return $"кот: {Name}";
        }
    }
}