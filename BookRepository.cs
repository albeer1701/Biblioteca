using System.Collections.ObjectModel;
using System.Linq;

namespace Biblioteca;

public static class BookRepository
{
    private static readonly ObservableCollection<Book> _books = new();

    public static ReadOnlyObservableCollection<Book> Books { get; } =
        new ReadOnlyObservableCollection<Book>(_books);

    public static void Add(Book b) => _books.Add(b);

    public static IEnumerable<string> GetDistinctAuthors() =>
        _books.Select(b => b.Author)
              .Where(s => !string.IsNullOrWhiteSpace(s))
              .Distinct()
              .OrderBy(s => s);

    public static IEnumerable<string> GetDistinctPublishers() =>
        _books.Select(b => b.Publisher)
              .Where(s => !string.IsNullOrWhiteSpace(s))
              .Distinct()
              .OrderBy(s => s);

    public static IEnumerable<Book> GetByAuthor(string a) =>
        _books.Where(b => b.Author == a);

    public static IEnumerable<Book> GetByPublisher(string p) =>
        _books.Where(b => b.Publisher == p);
}
