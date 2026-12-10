using System;

namespace Lab6
{
    /// <summary>
    /// Класс, представляющий книгу с названием, автором и годом издания.
    /// </summary>
    public class Book
    {
        /// <summary>
        /// Название книги.
        /// </summary>
        public string Title { get; }

        /// <summary>
        /// Автор книги.
        /// </summary>
        public string Author { get; }

        /// <summary>
        /// Год издания книги.
        /// </summary>
        public int Year { get; }

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="Book"/>.
        /// </summary>
        /// <param name="title">Название книги.</param>
        /// <param name="author">Автор книги.</param>
        /// <param name="year">Год издания (от 1 до текущего года).</param>
        /// <exception cref="ArgumentException">Если название или автор пусты, либо год некорректен.</exception>
        public Book(string title, string author, int year)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Название книги не может быть пустым.", nameof(title));
            }

            if (string.IsNullOrWhiteSpace(author))
            {
                throw new ArgumentException("Автор книги не может быть пустым.", nameof(author));
            }

            if (year < 1 || year > DateTime.Now.Year)
            {
                throw new ArgumentException("Некорректный год издания.", nameof(year));
            }

            Title = title;
            Author = author;
            Year = year;
        }
    }
}