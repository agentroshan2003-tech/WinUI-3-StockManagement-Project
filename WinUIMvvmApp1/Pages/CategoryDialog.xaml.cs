using Microsoft.UI.Xaml.Controls;
using WinUIMvvmApp1.Models;

namespace WinUIMvvmApp1.Pages
{
    public sealed partial class CategoryDialog : ContentDialog
    {
        private readonly ItemCategory _category;

        public ItemCategory? Result { get; private set; }

        public CategoryDialog(ItemCategory? existing = null)
        {
            this.InitializeComponent();
            _category = existing ?? new ItemCategory();
            NameBox.Text = _category.Name;
            this.PrimaryButtonClick += OnPrimaryButtonClick;
        }

        private void OnPrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
        {
            var name = NameBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                ErrorText.Text = "Category name is required.";
                ErrorText.Visibility = Microsoft.UI.Xaml.Visibility.Visible;
                args.Cancel = true;
                return;
            }

            _category.Name = name;
            Result = _category;
        }
    }
}