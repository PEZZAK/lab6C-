namespace Lab6
{
    /// <summary>
    /// Интерфейс, описывающий операции над дробью: получение вещественного значения,
    /// установка числителя и установка знаменателя.
    /// </summary>
    public interface IFractionActions
    {
        /// <summary>
        /// Возвращает вещественное значение дроби.
        /// </summary>
        /// <returns>Вещественное значение дроби.</returns>
        double GetDecimalValue();

        /// <summary>
        /// Устанавливает числитель дроби.
        /// </summary>
        /// <param name="numerator">Новый числитель.</param>
        void SetNumerator(int numerator);

        /// <summary>
        /// Устанавливает знаменатель дроби.
        /// </summary>
        /// <param name="denominator">Новый знаменатель (не может быть равен нулю).</param>
        void SetDenominator(int denominator);
    }
}