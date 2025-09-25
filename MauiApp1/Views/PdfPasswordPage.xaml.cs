using MauiApp1.ViewModels;

namespace MauiApp1.Views;
public partial class PdfPasswordPage : ContentPage
{
    public PdfPasswordPage()
    {
        InitializeComponent();
        BindingContext = new PdfPasswordViewModel();
    }
}