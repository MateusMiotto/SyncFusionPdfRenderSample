using MauiApp1.ViewModels;

namespace MauiApp1.Views;
public partial class PdfCorruptedPage : ContentPage
{
    public PdfCorruptedPage()
    {
        InitializeComponent();
        BindingContext = new PdfCorruptedViewModel();
    }
}