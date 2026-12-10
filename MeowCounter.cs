using System;

namespace Lab6
{
    /// <summary>
    /// Обёртка над мяукающим объектом, которая считает количество его мяуканий.
    /// Позволяет узнать число мяуканий, не изменяя класс самого объекта (например, <see cref="Cat"/>).
    /// </summary>
    public class MeowCounter : IMeowable
    {
        private readonly IMeowable _meowable;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="MeowCounter"/>.
        /// </summary>
        /// <param name="meowable">Мяукающий объект, мяуканья которого нужно считать.</param>
        /// <exception cref="ArgumentNullException">Если <paramref name="meowable"/> равен <c>null</c>.</exception>
        public MeowCounter(IMeowable meowable)
        {
            if (meowable == null)
            {
                throw new ArgumentNullException(nameof(meowable));
            }

            _meowable = meowable;
        }

        /// <summary>
        /// Количество мяуканий, выполненных через счётчик.
        /// </summary>
        public int Count { get; private set; }

        /// <summary>
        /// Вызывает мяуканье у обёрнутого объекта и увеличивает счётчик.
        /// </summary>
        public void Meow()
        {
            _meowable.Meow();
            Count++;
        }
    }
}