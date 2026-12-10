using System;

namespace Lab6
{
    /// <summary>
    /// Класс, содержащий расширяющие методы для типа <see cref="string"/>.
    /// </summary>
    public static class StringExtensions
    {
        /// <summary>
        /// Проверяет, является ли строка палиндромом (без учёта регистра и пробелов).
        /// Встроенные методы для проверки палиндрома и преобразования регистра не используются.
        /// </summary>
        /// <param name="value">Проверяемая строка.</param>
        /// <returns><c>true</c>, если строка является палиндромом; иначе <c>false</c>.</returns>
        /// <exception cref="ArgumentNullException">Если <paramref name="value"/> равен <c>null</c>.</exception>
        public static bool IsPalindrome(this string value)
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            int left = 0;
            int right = value.Length - 1;

            while (left < right)
            {
                if (value[left] == ' ')
                {
                    left++;
                    continue;
                }

                if (value[right] == ' ')
                {
                    right--;
                    continue;
                }

                if (ToLowerChar(value[left]) != ToLowerChar(value[right]))
                {
                    return false;
                }

                left++;
                right--;
            }

            return true;
        }

        /// <summary>
        /// Приводит латинскую или русскую букву к нижнему регистру арифметикой над кодами символов.
        /// </summary>
        /// <param name="symbol">Символ.</param>
        /// <returns>Символ в нижнем регистре (остальные символы возвращаются без изменений).</returns>
        private static char ToLowerChar(char symbol)
        {
            if (symbol >= 'A' && symbol <= 'Z')
            {
                return (char)(symbol + ('a' - 'A'));
            }

            if (symbol >= 'А' && symbol <= 'Я')
            {
                return (char)(symbol + ('а' - 'А'));
            }

            if (symbol == 'Ё')
            {
                return 'ё';
            }

            return symbol;
        }
    }
}