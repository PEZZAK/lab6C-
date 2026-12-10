using System;

namespace Lab6
{
    /// <summary>
    /// Класс дроби, кэширующий вычисление вещественного значения.
    /// Наследует <see cref="Fraction"/> и реализует <see cref="IFractionActions"/>.
    /// </summary>
    public class CachedFraction : Fraction, IFractionActions
    {
        private double? _cachedValue;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="CachedFraction"/>.
        /// </summary>
        /// <param name="numerator">Числитель.</param>
        /// <param name="denominator">Знаменатель (не может быть равен нулю).</param>
        /// <exception cref="ArgumentException">Если знаменатель равен нулю.</exception>
        public CachedFraction(int numerator, int denominator)
            : base(numerator, denominator)
        {
        }

        /// <summary>
        /// Возвращает вещественное значение дроби, кэшируя результат.
        /// </summary>
        /// <returns>Числитель, делённый на знаменатель.</returns>
        public double GetDecimalValue()
        {
            if (_cachedValue == null)
            {
                _cachedValue = (double)Numerator / Denominator;
            }

            return _cachedValue.Value;
        }

        /// <summary>
        /// Устанавливает числитель дроби и сбрасывает кэш.
        /// </summary>
        /// <param name="numerator">Новый числитель.</param>
        public void SetNumerator(int numerator)
        {
            Numerator = numerator;
            _cachedValue = null;
        }

        /// <summary>
        /// Устанавливает знаменатель дроби и сбрасывает кэш.
        /// Если знаменатель отрицателен, знак переносится в числитель.
        /// </summary>
        /// <param name="denominator">Новый знаменатель (не может быть равен нулю).</param>
        /// <exception cref="ArgumentException">Если знаменатель равен нулю.</exception>
        /// <exception cref="OverflowException">Если не удаётся сменить знак у <see cref="int.MinValue"/>.</exception>
        public void SetDenominator(int denominator)
        {
            if (denominator == 0)
            {
                throw new ArgumentException("Знаменатель не может быть равен нулю.", nameof(denominator));
            }

            int newNumerator = Numerator;

            if (denominator < 0)
            {
                newNumerator = checked(-newNumerator);
                denominator = checked(-denominator);
            }

            Numerator = newNumerator;
            Denominator = denominator;
            _cachedValue = null;
        }
    }
}