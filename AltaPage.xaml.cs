namespace Biblioteca;

public partial class AltaPage : ContentPage
{
    private string? _coverPath;

    public AltaPage()
    {
        InitializeComponent();
    }

    private async void OnSelectImageClicked(object sender, EventArgs e)
    {
        var result = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = "Selecciona la portada del libro",
            FileTypes = FilePickerFileType.Images
        });

        if (result is null)
            return;

        var destDir = FileSystem.Current.AppDataDirectory;
        var file = $"{Guid.NewGuid()}{Path.GetExtension(result.FileName)}";
        var dest = Path.Combine(destDir, file);

        using var src = await result.OpenReadAsync();
        using var dst = File.OpenWrite(dest);
        await src.CopyToAsync(dst);

        _coverPath = dest;
        CoverPreview.Source = ImageSource.FromFile(dest);
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        var title = TitleEntry.Text?.Trim();
        var author = AuthorEntry.Text?.Trim();
        var pub = PublisherEntry.Text?.Trim();

        if (string.IsNullOrWhiteSpace(title) ||
            string.IsNullOrWhiteSpace(author) ||
            string.IsNullOrWhiteSpace(pub) ||
            string.IsNullOrWhiteSpace(_coverPath))
        {
            await DisplayAlertAsync("Faltan datos", "Rellena todos los campos y selecciona la portada.", "OK");
            return;
        }

        BookRepository.Add(new Book
        {
            Title = title,
            Author = author,
            Publisher = pub,
            CoverPath = _coverPath
        });

        await DisplayAlertAsync("Guardado", "Libro guardado correctamente.", "Aceptar");
    }

    private void OnClearClicked(object sender, EventArgs e)
    {
        TitleEntry.Text = "";
        AuthorEntry.Text = "";
        PublisherEntry.Text = "";
        CoverPreview.Source = null;
        _coverPath = null;
    }
}
