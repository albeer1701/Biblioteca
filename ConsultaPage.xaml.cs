namespace Biblioteca;

public partial class ConsultaPage : ContentPage
{
    private bool _byAuthor = true;
    private string? _currentGroup;

    public ConsultaPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadGroups();
    }

    private void OnModeChanged(object sender, CheckedChangedEventArgs e)
    {
        _byAuthor = RbAuthors.IsChecked;
        LabelGroup.Text = _byAuthor ? "Autores" : "Editoriales";
        _currentGroup = null;
        CoverImage.Source = null;
        ListTitles.ItemsSource = null;
        LoadGroups();
    }

    private void LoadGroups()
    {
        var values = _byAuthor
            ? BookRepository.GetDistinctAuthors()
            : BookRepository.GetDistinctPublishers();

        if (!values.Any())
        {
            DisplayAlertAsync("Sin datos", "No hay libros registrados aún.", "OK");
        }

        ListGroup.ItemsSource = values.ToList();
    }

    private void OnGroupSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is string value)
        {
            _currentGroup = value;

            var books = _byAuthor
                ? BookRepository.GetByAuthor(value)
                : BookRepository.GetByPublisher(value);

            ListTitles.ItemsSource = books.Select(b => b.Title).ToList();
            CoverImage.Source = null;
        }
    }

    private void OnTitleDoubleTapped(object sender, TappedEventArgs e)
    {
        if (ListTitles.SelectedItem is not string title || string.IsNullOrEmpty(_currentGroup))
            return;

        var book = (_byAuthor
            ? BookRepository.GetByAuthor(_currentGroup)
            : BookRepository.GetByPublisher(_currentGroup))
            .FirstOrDefault(b => b.Title == title);

        if (book?.CoverPath is not null && File.Exists(book.CoverPath))
            CoverImage.Source = ImageSource.FromFile(book.CoverPath);
        else
            CoverImage.Source = null;
    }
}
