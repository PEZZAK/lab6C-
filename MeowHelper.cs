using System;

namespace Lab6
{
    /// <summary>
    /// Класс-помощник для работы с мяукающими объектами.
    /// </summary>
    public static class MeowHelper
    {
        private const int MeowsCareTimes = 5;

        /// <summary>
        /// Вызывает мяуканье у каждого объекта из набора.
        /// </summary>
        /// <param name="meowables">Массив мяукающих объектов.</param>
        /// <exception cref="ArgumentNullException">Если <paramref name="meowables"/> равен <c>null</c>.</exception>
        /// <exception cref="ArgumentException">Если массив содержит <c>null</c>.</exception>
        public static void MeowAll(IMeowable[] meowables)
        {
            if (meowables == null)
            {
                throw new ArgumentNullException(nameof(meowables));
            }

            int index = 0;
            while (index < meowables.Length)
            {
                if (meowables[index] == null)
                {
                    throw new ArgumentException("Массив содержит null-элемент.", nameof(meowables));
                }

                meowables[index].Meow();
                index++;
            }
        }

        /// <summary>
        /// Заставляет переданный объект помяукать 5 раз, вызывая только метод интерфейса
        /// <see cref="IMeowable.Meow"/>. Количество мяуканий можно узнать после вызова,
        /// передав объект в обёртке <see cref="MeowCounter"/>.
        /// </summary>
        /// <param name="meowable">Мяукающий объект.</param>
        /// <exception cref="ArgumentNullException">Если <paramref name="meowable"/> равен <c>null</c>.</exception>
        public static void MeowsCare(IMeowable meowable)
        {
            if (meowable == null)
            {
                throw new ArgumentNullException(nameof(meowable));
            }

            int index = 0;
            while (index < MeowsCareTimes)
            {
                meowable.Meow();
                index++;
            }
        }
    }
}