namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
           
        }

        private async void OnValidPdfClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(Views.PdfValidPage));
        }

        private async void OnCorruptedPdfClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(Views.PdfCorruptedPage));
        }

        private async void OnPasswordPdfClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(Views.PdfPasswordPage));
        }
    }
}
