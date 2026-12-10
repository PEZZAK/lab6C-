using System;

namespace Lab6
{
    /// <summary>
    /// Класс, содержащий математические операции и метод, принимающий делегат.
    /// </summary>
    public static class Calculator
    {
        /// <summary>
        /// Складывает два целых числа.
        /// </summary>
        /// <param name="a">Первое слагаемое.</param>
        /// <param name="b">Второе слагаемое.</param>
        /// <returns>Сумма двух чисел.</returns>
        public static int Add(int a, int b)
        {
            return checked(a + b);
        }

        /// <summary>
        /// Вычитает одно целое число из другого.
        /// </summary>
        /// <param name="a">Уменьшаемое.</param>
        /// <param name="b">Вычитаемое.</param>
        /// <returns>Разность двух чисел.</returns>
        public static int Subtract(int a, int b)
        {
            return checked(a - b);
        }

        /// <summary>
        /// Умножает два целых числа.
        /// </summary>
        /// <param name="a">Первый множитель.</param>
        /// <param name="b">Второй множитель.</param>
        /// <returns>Произведение двух чисел.</returns>
        public static int Multiply(int a, int b)
        {
            return checked(a * b);
        }

        /// <summary>
        /// Выполняет переданную математическую операцию над двумя числами.
        /// </summary>
        /// <param name="a">Первое число.</param>
        /// <param name="b">Второе число.</param>
        /// <param name="op">Делегат математической операции.</param>
        /// <returns>Результат выполнения операции.</returns>
        /// <exception cref="ArgumentNullException">Если <paramref name="op"/> равен <c>null</c>.</exception>
        public static int Calculate(int a, int b, MathOperation op)
        {
            if (op == null)
            {
                throw new ArgumentNullException(nameof(op));
            }

            return op(a, b);
        }
    }
}