using System;

namespace Lab6
{
    /// <summary>
    /// Класс, представляющий обыкновенную дробь с числителем и знаменателем.
    /// Поддерживает арифметические операции, сравнение и клонирование.
    /// Арифметические операции возвращают новую дробь и не изменяют операнды.
    /// </summary>
    public class Fraction : ICloneable
    {
        /// <summary>
        /// Числитель дроби.
        /// </summary>
        public int Numerator { get; protected set; }

        /// <summary>
        /// Знаменатель дроби (всегда положительный).
        /// </summary>
        public int Denominator { get; protected set; }

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="Fraction"/>.
        /// Если знаменатель отрицателен, знак переносится в числитель.
        /// </summary>
        /// <param name="numerator">Числитель.</param>
        /// <param name="denominator">Знаменатель (не может быть равен нулю).</param>
        /// <exception cref="ArgumentException">Если знаменатель равен нулю.</exception>
        /// <exception cref="OverflowException">Если не удаётся сменить знак у <see cref="int.MinValue"/>.</exception>
        public Fraction(int numerator, int denominator)
        {
            if (denominator == 0)
            {
                throw new ArgumentException("Знаменатель не может быть равен нулю.", nameof(denominator));
            }

            if (denominator < 0)
            {
                numerator = checked(-numerator);
                denominator = checked(-denominator);
            }

            Numerator = numerator;
            Denominator = denominator;
        }

        /// <summary>
        /// Складывает две дроби.
        /// </summary>
        /// <param name="a">Первое слагаемое.</param>
        /// <param name="b">Второе слагаемое.</param>
        /// <returns>Новая дробь — сумма.</returns>
        /// <exception cref="ArgumentNullException">Если один из операндов равен <c>null</c>.</exception>
        /// <exception cref="OverflowException">Если результат не помещается в <see cref="int"/>.</exception>
        public static Fraction operator +(Fraction a, Fraction b)
        {
            ArgumentNullException.ThrowIfNull(a);
            ArgumentNullException.ThrowIfNull(b);

            return new Fraction(
                checked(a.Numerator * b.Denominator + b.Numerator * a.Denominator),
                checked(a.Denominator * b.Denominator));
        }

        /// <summary>
        /// Складывает дробь и целое число.
        /// </summary>
        /// <param name="a">Дробь.</param>
        /// <param name="value">Целое число.</param>
        /// <returns>Новая дробь — сумма.</returns>
        public static Fraction operator +(Fraction a, int value) => a + new Fraction(value, 1);

        /// <summary>
        /// Складывает целое число и дробь.
        /// </summary>
        /// <param name="value">Целое число.</param>
        /// <param name="a">Дробь.</param>
        /// <returns>Новая дробь — сумма.</returns>
        public static Fraction operator +(int value, Fraction a) => new Fraction(value, 1) + a;

        /// <summary>
        /// Вычитает из одной дроби другую.
        /// </summary>
        /// <param name="a">Уменьшаемое.</param>
        /// <param name="b">Вычитаемое.</param>
        /// <returns>Новая дробь — разность.</returns>
        /// <exception cref="ArgumentNullException">Если один из операндов равен <c>null</c>.</exception>
        /// <exception cref="OverflowException">Если результат не помещается в <see cref="int"/>.</exception>
        public static Fraction operator -(Fraction a, Fraction b)
        {
            ArgumentNullException.ThrowIfNull(a);
            ArgumentNullException.ThrowIfNull(b);

            return new Fraction(
                checked(a.Numerator * b.Denominator - b.Numerator * a.Denominator),
                checked(a.Denominator * b.Denominator));
        }

        /// <summary>
        /// Вычитает из дроби целое число.
        /// </summary>
        /// <param name="a">Дробь.</param>
        /// <param name="value">Целое число.</param>
        /// <returns>Новая дробь — разность.</returns>
        public static Fraction operator -(Fraction a, int value) => a - new Fraction(value, 1);

        /// <summary>
        /// Вычитает дробь из целого числа.
        /// </summary>
        /// <param name="value">Целое число.</param>
        /// <param name="a">Дробь.</param>
        /// <returns>Новая дробь — разность.</returns>
        public static Fraction operator -(int value, Fraction a) => new Fraction(value, 1) - a;

        /// <summary>
        /// Умножает две дроби.
        /// </summary>
        /// <param name="a">Первый множитель.</param>
        /// <param name="b">Второй множитель.</param>
        /// <returns>Новая дробь — произведение.</returns>
        /// <exception cref="ArgumentNullException">Если один из операндов равен <c>null</c>.</exception>
        /// <exception cref="OverflowException">Если результат не помещается в <see cref="int"/>.</exception>
        public static Fraction operator *(Fraction a, Fraction b)
        {
            ArgumentNullException.ThrowIfNull(a);
            ArgumentNullException.ThrowIfNull(b);

            return new Fraction(
                checked(a.Numerator * b.Numerator),
                checked(a.Denominator * b.Denominator));
        }

        /// <summary>
        /// Умножает дробь на целое число.
        /// </summary>
        /// <param name="a">Дробь.</param>
        /// <param name="value">Целое число.</param>
        /// <returns>Новая дробь — произведение.</returns>
        public static Fraction operator *(Fraction a, int value) => a * new Fraction(value, 1);

        /// <summary>
        /// Умножает целое число на дробь.
        /// </summary>
        /// <param name="value">Целое число.</param>
        /// <param name="a">Дробь.</param>
        /// <returns>Новая дробь — произведение.</returns>
        public static Fraction operator *(int value, Fraction a) => new Fraction(value, 1) * a;

        /// <summary>
        /// Делит одну дробь на другую.
        /// </summary>
        /// <param name="a">Делимое.</param>
        /// <param name="b">Делитель.</param>
        /// <returns>Новая дробь — частное.</returns>
        /// <exception cref="ArgumentNullException">Если один из операндов равен <c>null</c>.</exception>
        /// <exception cref="DivideByZeroException">Если делитель равен нулю.</exception>
        /// <exception cref="OverflowException">Если результат не помещается в <see cref="int"/>.</exception>
        public static Fraction operator /(Fraction a, Fraction b)
        {
            ArgumentNullException.ThrowIfNull(a);
            ArgumentNullException.ThrowIfNull(b);

            if (b.Numerator == 0)
            {
                throw new DivideByZeroException("Деление на ноль невозможно.");
            }

            return new Fraction(
                checked(a.Numerator * b.Denominator),
                checked(a.Denominator * b.Numerator));
        }

        /// <summary>
        /// Делит дробь на целое число.
        /// </summary>
        /// <param name="a">Дробь.</param>
        /// <param name="value">Целое число (не ноль).</param>
        /// <returns>Новая дробь — частное.</returns>
        /// <exception cref="DivideByZeroException">Если <paramref name="value"/> равно нулю.</exception>
        public static Fraction operator /(Fraction a, int value) => a / new Fraction(value, 1);

        /// <summary>
        /// Делит целое число на дробь.
        /// </summary>
        /// <param name="value">Целое число.</param>
        /// <param name="a">Дробь (не ноль).</param>
        /// <returns>Новая дробь — частное.</returns>
        /// <exception cref="DivideByZeroException">Если дробь равна нулю.</exception>
        public static Fraction operator /(int value, Fraction a) => new Fraction(value, 1) / a;

        /// <summary>
        /// Сравнивает две дроби по состоянию (числителю и знаменателю).
        /// </summary>
        /// <param name="obj">Сравниваемый объект.</param>
        /// <returns><c>true</c>, если объект — дробь с теми же числителем и знаменателем.</returns>
        public override bool Equals(object? obj)
        {
            if (obj is not Fraction other)
            {
                return false;
            }

            return Numerator == other.Numerator && Denominator == other.Denominator;
        }

        /// <summary>
        /// Возвращает хэш-код дроби, согласованный с <see cref="Equals(object?)"/>.
        /// </summary>
        /// <returns>Хэш-код дроби.</returns>
        public override int GetHashCode()
        {
            return HashCode.Combine(Numerator, Denominator);
        }

        /// <summary>
        /// Возвращает строковое представление дроби вида "числитель/знаменатель".
        /// </summary>
        /// <returns>Строка вида "числитель/знаменатель".</returns>
        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }

        /// <summary>
        /// Создаёт копию дроби: новый объект с теми же значениями полей.
        /// </summary>
        /// <returns>Новая дробь с тем же числителем и знаменателем.</returns>
        public object Clone()
        {
            return new Fraction(Numerator, Denominator);
        }
    }
}