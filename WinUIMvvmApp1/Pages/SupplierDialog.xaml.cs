using Microsoft.UI.Xaml.Controls;
using WinUIMvvmApp1.Models;

namespace WinUIMvvmApp1.Pages
{
    public sealed partial class SupplierDialog : ContentDialog
    {
        private readonly Supplier _supplier;

        public Supplier? Result { get; private set; }

        public SupplierDialog(Supplier? existing = null)
        {
            this.InitializeComponent();
            _supplier = existing ?? new Supplier();

            NameBox.Text = _supplier.Name;
            ContactNumberBox.Text = _supplier.ContactNumber ?? "";
            EmailBox.Text = _supplier.Email ?? "";
            AddressBox.Text = _supplier.Address ?? "";
            ActiveToggle.IsOn = _supplier.Status == "active";

            this.PrimaryButtonClick += OnPrimaryButtonClick;
        }

        private void OnPrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
        {
            var name = NameBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                ErrorText.Text = "Supplier name is required.";
                ErrorText.Visibility = Microsoft.UI.Xaml.Visibility.Visible;
                args.Cancel = true;
                return;
            }

            _supplier.Name = name;
            _supplier.ContactNumber = string.IsNullOrWhiteSpace(ContactNumberBox.Text) ? null : ContactNumberBox.Text.Trim();
            _supplier.Email = string.IsNullOrWhiteSpace(EmailBox.Text) ? null : EmailBox.Text.Trim();
            _supplier.Address = string.IsNullOrWhiteSpace(AddressBox.Text) ? null : AddressBox.Text.Trim();
            _supplier.Status = ActiveToggle.IsOn ? "active" : "inactive";

            Result = _supplier;
        }
    }
}