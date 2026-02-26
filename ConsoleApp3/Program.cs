using System;
using System.Collections.Generic;

namespace HomeWork3
{
    public abstract class Document
    {
        public string Author { get; set; }

        public Document(string author)
        {
            Author = author;
        }

        public abstract void Render();

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Автор: {Author}");
        }
    }

    public class TextDocument : Document
    {
        public string Content { get; set; }

        public TextDocument(string author, string content) : base(author)
        {
            Content = content;
        }

        public override void Render()
        {
            Console.WriteLine($"Рендеринг текстового документа (автор: {Author}):");
            Console.WriteLine($"Содержимое: {Content}");
            Console.WriteLine(new string('-', 50));
        }
    }

    public class ImageDocument : Document
    {
        public string Resolution { get; set; }

        public ImageDocument(string author, string resolution) : base(author)
        {
            Resolution = resolution;
        }

        public override void Render()
        {
            Console.WriteLine($"Рендеринг изображения (автор: {Author}):");
            Console.WriteLine($"Разрешение: {Resolution}");
            Console.WriteLine($"Отображение изображения с качеством {Resolution}...");
            Console.WriteLine(new string('-', 50));
        }
    }

    public class PdfDocument : Document
    {
        public int PageCount { get; set; }

        public PdfDocument(string author, int pageCount) : base(author)
        {
            PageCount = pageCount;
        }

        public override void Render()
        {
            Console.WriteLine($"Рендеринг PDF документа (автор: {Author}):");
            Console.WriteLine($"Количество страниц: {PageCount}");
            Console.WriteLine($"Отображение PDF с {PageCount} страницами...");
            Console.WriteLine(new string('-', 50));
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Система рендеринга документов ===\n");

            List<Document> documents = new List<Document>();

            documents.Add(new TextDocument("Иван Петров",
                "Это пример текстового документа. Он содержит важную информацию."));

            documents.Add(new ImageDocument("Анна Сидорова", "1920x1080"));

            documents.Add(new TextDocument("Петр Иванов",
                "Краткое описание проекта: разработка системы документооборота."));

            documents.Add(new ImageDocument("Мария Козлова", "3840x2160"));

            documents.Add(new PdfDocument("Алексей Смирнов", 25));

            Console.WriteLine("Начинаем рендеринг документов...\n");

            int documentNumber = 1;
            foreach (var document in documents)
            {
                Console.WriteLine($"Документ #{documentNumber++}:");

document.Render();
            }

            Console.WriteLine($"\nВсего отрендерено документов: {documents.Count}");
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}