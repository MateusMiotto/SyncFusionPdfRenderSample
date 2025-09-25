using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;


namespace MauiApp1.ViewModels;
public partial class PdfPasswordViewModel : BaseViewModel
{
    [ObservableProperty] Stream? pdfStream;

    [RelayCommand]
    public async Task LoadPdf()
    {
        if (PdfStream != null) return;
      
        try
        {
            await DownloadFile();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Fail downloading PDF: {ex.Message}");
        }
    }

    //pdf password 123456
    private async Task DownloadFile()
    {
        const string link = "https://www.tecsmart.com.br/download/pdfbaseprotected.pdf"; // adicionar https
        if (string.IsNullOrWhiteSpace(link)) return;

        using var httpClient = new HttpClient();
        var response = await httpClient.GetAsync(link, HttpCompletionOption.ResponseHeadersRead, CancellationToken.None);
        if (!response.IsSuccessStatusCode)
        {
            response.Dispose();
            throw new Exception("Fail download file. Error code: " + response.StatusCode);
        }

        var sourceStream = await response.Content.ReadAsStreamAsync();
        var ms = new MemoryStream();
        await sourceStream.CopyToAsync(ms, CancellationToken.None);
        ms.Position = 0;
        response.Dispose();
        await MainThread.InvokeOnMainThreadAsync(() =>
        {
            PdfStream?.Dispose();
            PdfStream = ms;
        });
    }

}
