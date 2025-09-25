using MauiApp1.ViewModels;
using Syncfusion.Pdf.Security;

namespace MauiApp1.Views;

public partial class PdfValidPage : ContentPage
{
    public PdfValidPage(PdfValidViewModel model)
    {
        InitializeComponent();
        BindingContext = model;
    }
}