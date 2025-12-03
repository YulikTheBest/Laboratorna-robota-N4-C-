using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Globalization;
using System.Text;

// ====================================================================
// 1. КЛАС КОРИСТУВАЦЬКОГО ВИКЛЮЧЕННЯ (InvalidDataException)
// ====================================================================

public class InvalidDataException : Exception
{
    public InvalidDataException(string message) : base(message) { }
}


// ====================================================================
// 2. КЛАС-СТРУКТУРА ДАНИХ: BOOK (КНИГА)
// ====================================================================

public class Book
{
    private int _inventoryNumber;
    private string _title;
    private string _author;
    private int _year;
    // ЗМІНА 1: Замість _price використовуємо _pages (int)
    private int _pages;

    public Book()
    {
        InventoryNumber = 0;
        Title = "Без назви";
        Author = "Невідомий";
        Year = DateTime.Now.Year;
        Pages = 0; // ЗМІНА 2: Ініціалізація сторінок
    }

    // ЗМІНА 3: Конструктор приймає int pages замість decimal price
    public Book(int invNum, string title, string author, int year, int pages)
    {
        InventoryNumber = invNum;
        Title = title;
        Author = author;
        Year = year;
        Pages = pages; // ЗМІНА 4: Присвоєння кількості сторінок
    }

    // --- Властивості (get і set) з валідацією ---

    public int InventoryNumber
    {
        get { return _inventoryNumber; }
        set
        {
            if (value <= 0)
                throw new InvalidDataException("Інвентарний номер має бути додатнім.");
            _inventoryNumber = value;
        }
    }

    public string Title
    {
        get { return _title; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidDataException("Назва книги не може бути порожньою.");
            _title = value;
        }
    }

    public string Author
    {
        get { return _author; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidDataException("Автор не може бути порожнім.");
            _author = value;
        }
    }

    public int Year
    {
        get { return _year; }
        set
        {
            if (value < 1000 || value > DateTime.Now.Year)
                throw new InvalidDataException($"Рік видання має бути в діапазоні від 1000 до {DateTime.Now.Year}.");
            _year = value;
        }
    }

    // ЗМІНА 5: Властивість Pages замість Price
    public int Pages
    {
        get { return _pages; }
        set
        {
            // ЗМІНА 6: Валідація для сторінок (має бути додатнім числом)
            if (value <= 0)
                throw new InvalidDataException("Кількість сторінок має бути додатнім числом.");
            _pages = value;
        }
    }

    // ЗМІНА 7: Змінено вивід ToString() для сторінок
    public override string ToString()
    {
        return $"№{InventoryNumber,-5} | Назва: {Title,-25} | Автор: {Author,-15} | Рік: {Year} | Сторінок: {Pages}";
    }
}


// ====================================================================
// 3. КЛАС-МЕНЕДЖЕР: BOOKDATABASE
// ====================================================================

public class BookDatabase
{
    private List<Book> _books = new List<Book>();
    private const string DatabaseFilePath = "books_db.txt";
    private static readonly CultureInfo InvariantCulture = CultureInfo.InvariantCulture;

    public void AddRecord(Book book)
    {
        _books.Add(book);
        SaveToFile();
    }

    public bool DeleteRecord(int index)
    {
        if (index >= 0 && index < _books.Count)
        {
            _books.RemoveAt(index);
            SaveToFile();
            return true;
        }
        return false;
    }

    // ЗМІНА 8: Редагування використовує Pages замість Price
    public bool EditRecord(int index, Book newBookData)
    {
        if (index >= 0 && index < _books.Count)
        {
            _books[index].InventoryNumber = newBookData.InventoryNumber;
            _books[index].Title = newBookData.Title;
            _books[index].Author = newBookData.Author;
            _books[index].Year = newBookData.Year;
            _books[index].Pages = newBookData.Pages; // ЗМІНА

            SaveToFile();
            return true;
        }
        return false;
    }

    public void DisplayRecords()
    {
        if (!_books.Any())
        {
            Console.WriteLine("База даних книг порожня.");
            return;
        }

        Console.WriteLine("\n--- КНИГИ У БІБЛІОТЕЦІ ---");
        for (int i = 0; i < _books.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_books[i]}");
        }
        Console.WriteLine("--------------------------\n");
    }

    public List<Book> SearchByTitle(string searchParam)
    {
        return _books.Where(b => b.Title.Equals(searchParam, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public void SortByYear()
    {
        _books = _books.OrderBy(b => b.Year).ToList();
        Console.WriteLine("База відсортована за роком видання.");
        DisplayRecords();
    }

    // --- Робота з файлом ---

    // ЗМІНА 9: Збереження Pages замість Price
    private void SaveToFile()
    {
        var lines = _books.Select(b =>
          $"{b.InventoryNumber}|" +
          $"{b.Title}|" +
          $"{b.Author}|" +
          $"{b.Year}|" +
    // Pages тепер int, тому використовуємо ToString()
                $"{b.Pages.ToString(InvariantCulture)}");

        File.WriteAllLines(DatabaseFilePath, lines);
    }

    public void LoadFromFile()
    {
        if (File.Exists(DatabaseFilePath))
        {
            try
            {
                var lines = File.ReadAllLines(DatabaseFilePath);
                _books.Clear();
                foreach (var line in lines)
                {
                    var parts = line.Split('|');
                    if (parts.Length == 5)
                    {
                        _books.Add(new Book(
                          int.Parse(parts[0], InvariantCulture),
                          parts[1],
                          parts[2],
                          int.Parse(parts[3], InvariantCulture),
            // ЗМІНА 10: Парсинг int для сторінок замість decimal
                                        int.Parse(parts[4], InvariantCulture)
                        ));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка при завантаженні файлу: {ex.Message}. Створюється нова база.");
                _books = GetInitialRecords();
                SaveToFile();
            }
        }
        else
        {
            _books = GetInitialRecords();
            SaveToFile();
        }
    }

    // ЗМІНА 11: Початкові дані тепер містять КІЛЬКІСТЬ СТОРІНОК (int)
    private List<Book> GetInitialRecords()
    {
        return new List<Book>
    {
      new Book(100, "1984", "Джордж Орвелл", 1949, 328),
      new Book(101, "Майстер і Маргарита", "Михайло Булгаков", 1966, 480),
      new Book(102, "Зачарована Десна", "Олександр Довженко", 1956, 176),
      new Book(103, "Тіні забутих предків", "Михайло Коцюбинський", 1911, 240),
      new Book(104, "Три товариші", "Еріх Марія Ремарк", 1936, 496),
      new Book(105, "Портрет Доріана Грея", "Оскар Уайльд", 1891, 352),
      new Book(106, "Кобзар", "Тарас Шевченко", 1840, 608),
      new Book(107, "Фауст", "Йоганн Вольфганг Гете", 1832, 656),
      new Book(108, "Собор Паризької Богоматері", "Віктор Гюго", 1831, 576),
      new Book(109, "Гаррі Поттер і філософський камінь", "Джоан Роулінг", 1997, 336),
      new Book(110, "451° за Фаренгейтом", "Рей Бредбері", 1953, 272)
    };
    }
}

// ====================================================================
// 4. ГОЛОВНИЙ КЛАС ТА МЕНЮ ПРОГРАМИ
// ====================================================================

class Program
{
    static BookDatabase db = new BookDatabase();

    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        db.LoadFromFile();

        Console.WriteLine("Лабораторна робота №4: Облік книг (Варіант 1).");

        bool running = true;
        while (running)
        {
            ShowMenu();
            // Зчитування команди
            ConsoleKeyInfo key = Console.ReadKey(true);

            try
            {
                switch (Char.ToLower(key.KeyChar))
                {
                    case 'в': db.DisplayRecords(); break;
                    case 'д': AddBookPrompt(); break;
                    case 'р': EditBookPrompt(); break;
                    case 'з': DeleteBookPrompt(); break;
                    case 'п': SearchBookPrompt(); break;
                    case 'с': db.SortByYear(); break;
                    case 'ф':
                    case 'х': running = false; break;
                    default: Console.WriteLine("\nНевідома команда. Спробуйте ще раз."); break;
                }
            }
            catch (InvalidDataException ex)
            {
                Console.WriteLine($"\nПОМИЛКА ВВЕДЕННЯ (Валідація): {ex.Message}");
            }
            catch (FormatException)
            {
                // ЗМІНА 12: Оновлено повідомлення про помилку формату
                Console.WriteLine("\nПОМИЛКА ВВЕДЕННЯ: Невірний формат даних. Введіть числа (інвентарний номер, рік, кількість сторінок) відповідно до очікувань.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nНепередбачувана помилка: {ex.Message}");
            }

            Console.WriteLine("Натисніть будь-яку клавішу для продовження...");
            Console.ReadKey(true);

            // ВИПРАВЛЕННЯ: Скидаємо буфер введення, щоб уникнути помилки при наступному Console.ReadKey()
            // Цей метод зчитує залишковий Enter, залишений попередніми Console.ReadLine().
            if (Console.In.Peek() != -1)
            {
                Console.ReadLine();
            }
        }

        Console.WriteLine("\nПрограма завершена. Дані збережено.");
    }

    // Решта методів (ShowMenu, AddBookPrompt, EditBookPrompt, DeleteBookPrompt, SearchBookPrompt)
    // залишаються без змін, оскільки вони коректно працюють з Console.ReadLine()

    static void ShowMenu()
    {
        Console.WriteLine("\n--- МЕНЮ БІБЛІОТЕКИ КНИГ ---");
        Console.WriteLine("В: Вивести всі записи");
        Console.WriteLine("Д: Додати нову книгу");
        Console.WriteLine("Р: Редагувати запис");
        Console.WriteLine("З: Знищити запис");
        Console.WriteLine("П: Пошук за назвою книги");
        Console.WriteLine("С: Сортування за роком видання");
        Console.WriteLine("Ф: Вихід з програми (збереження даних)");
        Console.Write("Ваш вибір: ");
    }

    static void AddBookPrompt()
    {
        Console.WriteLine("\n--- ДОДАВАННЯ КНИГИ ---");

        Console.Write("Інвентарний номер: ");
        int invNum = int.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

        Console.Write("Назва книги: ");
        string title = Console.ReadLine();

        Console.Write("Автор: ");
        string author = Console.ReadLine();

        Console.Write("Рік видання: ");
        int year = int.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

        // ЗМІНА 13: Запит на кількість сторінок (int) замість ціни (decimal)
        Console.Write("Кількість сторінок: ");
        int pages = int.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

        // ЗМІНА 14: Передача int pages в конструктор
        Book newBook = new Book(invNum, title, author, year, pages);

        db.AddRecord(newBook);
        Console.WriteLine("Книга успішно додана.");
    }

    static void DeleteBookPrompt()
    {
        db.DisplayRecords();
        Console.WriteLine("\n--- ЗНИЩЕННЯ ЗАПИСУ ---");
        Console.Write("Введіть порядковий номер запису для видалення: ");
        if (int.TryParse(Console.ReadLine(), out int index) && index > 0)
        {
            if (db.DeleteRecord(index - 1))
            {
                Console.WriteLine("Запис успішно видалено.");
            }
            else
            {
                Console.WriteLine("Помилка: Невірний порядковий номер.");
            }
        }
        else
        {
            Console.WriteLine("Помилка: Введіть коректний номер.");
        }
    }

    static void EditBookPrompt()
    {
        db.DisplayRecords();
        Console.WriteLine("\n--- РЕДАГУВАННЯ ЗАПИСУ ---");
        Console.Write("Введіть порядковий номер запису для редагування: ");

        if (int.TryParse(Console.ReadLine(), out int index) && index > 0)
        {
            Console.WriteLine("Введіть НОВІ дані для книги:");

            Console.Write("Інвентарний номер: ");
            int invNum = int.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Назва книги: ");
            string title = Console.ReadLine();

            Console.Write("Автор: ");
            string author = Console.ReadLine();

            Console.Write("Рік видання: ");
            int year = int.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            // ЗМІНА 15: Запит на кількість сторінок (int) замість ціни (decimal)
            Console.Write("Кількість сторінок: ");
            int pages = int.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            // ЗМІНА 16: Передача int pages в конструктор
            Book updatedBook = new Book(invNum, title, author, year, pages);

            if (db.EditRecord(index - 1, updatedBook))
            {
                Console.WriteLine("Запис успішно відредаговано.");
            }
            else
            {
                Console.WriteLine("Редагування скасовано через невірний індекс.");
            }
        }
        else
        {
            Console.WriteLine("Помилка: Введіть коректний номер.");
        }
    }

    static void SearchBookPrompt()
    {
        Console.WriteLine("\n--- ПОШУК КНИГИ ---");
        Console.Write("Введіть назву книги для пошуку: ");
        string search = Console.ReadLine();

        var results = db.SearchByTitle(search);

        if (results.Any())
        {
            Console.WriteLine($"\nЗНАЙДЕНО КНИГ ({results.Count}):");
            foreach (var book in results)
            {
                Console.WriteLine(book);
            }
        }
        else
        {
            Console.WriteLine($"Книгу з назвою '{search}' не знайдено.");
        }
    }
}