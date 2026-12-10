using System;
using System.Collections.Generic;

namespace Lab6
{
    /// <summary>
    /// Класс, содержащий расширяющие методы для коллекции <see cref="List{T}"/>.
    /// </summary>
    public static class ListExtensions
    {
        /// <summary>
        /// Вычисляет сумму только чётных чисел в коллекции.
        /// </summary>
        /// <param name="numbers">Коллекция целых чисел.</param>
        /// <returns>Сумма чётных чисел коллекции. Если чётных чисел нет, возвращает 0.</returns>
        /// <exception cref="ArgumentNullException">Если <paramref name="numbers"/> равен <c>null</c>.</exception>
        public static int SumEven(this List<int> numbers)
        {
            if (numbers == null)
            {
                throw new ArgumentNullException(nameof(numbers));
            }

            int sum = 0;
            int index = 0;
            while (index < numbers.Count)
            {
                if (numbers[index] % 2 == 0)
                {
                    sum = checked(sum + numbers[index]);
                }

                index++;
            }

            return sum;
        }
    }
}