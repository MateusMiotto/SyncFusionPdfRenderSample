namespace MauiApp1
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            // Registrar rotas para navegação
            Routing.RegisterRoute(nameof(Views.PdfValidPage), typeof(Views.PdfValidPage));
            Routing.RegisterRoute(nameof(Views.PdfCorruptedPage), typeof(Views.PdfCorruptedPage));
            Routing.RegisterRoute(nameof(Views.PdfPasswordPage), typeof(Views.PdfPasswordPage));
        }
    }
}
