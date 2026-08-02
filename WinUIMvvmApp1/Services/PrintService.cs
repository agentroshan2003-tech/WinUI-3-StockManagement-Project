using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Printing;
using Windows.Graphics.Printing;
using WinRT.Interop;

namespace WinUIMvvmApp1.Services
{
    public class PrintService
    {
        private PrintDocument? _printDocument;
        private IPrintDocumentSource? _printDocumentSource;
        private UIElement? _content;
        private PrintManager? _printManager;

        public async Task PrintAsync(UIElement content, string jobName)
        {
            _content = content;

            _printDocument = new PrintDocument();
            _printDocumentSource = _printDocument.DocumentSource;
            _printDocument.Paginate += OnPaginate;
            _printDocument.GetPreviewPage += OnGetPreviewPage;
            _printDocument.AddPages += OnAddPages;

            var hwnd = WindowNative.GetWindowHandle(App.Window);
            _printManager = PrintManagerInterop.GetForWindow(hwnd);
            _printManager.PrintTaskRequested += OnPrintTaskRequested;

            try
            {
                await PrintManagerInterop.ShowPrintUIForWindowAsync(hwnd);
            }
            finally
            {
                _printManager.PrintTaskRequested -= OnPrintTaskRequested;
            }
        }

        private void OnPrintTaskRequested(PrintManager sender, PrintTaskRequestedEventArgs args)
        {
            var printTask = args.Request.CreatePrintTask("Stock Voucher", sourceRequested =>
            {
                sourceRequested.SetSource(_printDocumentSource);
            });
        }

        private void OnPaginate(object sender, Microsoft.UI.Xaml.Printing.PaginateEventArgs e)
        {
            _printDocument!.SetPreviewPageCount(1, PreviewPageCountType.Final);
        }

        private void OnGetPreviewPage(object sender, Microsoft.UI.Xaml.Printing.GetPreviewPageEventArgs e)
        {
            _printDocument!.SetPreviewPage(1, _content);
        }

        private void OnAddPages(object sender, Microsoft.UI.Xaml.Printing.AddPagesEventArgs e)
        {
            _printDocument!.AddPage(_content);
            _printDocument.AddPagesComplete();
        }
    }
}