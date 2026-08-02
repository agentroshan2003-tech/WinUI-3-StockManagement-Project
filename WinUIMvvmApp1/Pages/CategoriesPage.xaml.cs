using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Collections.ObjectModel;
using WinUIMvvmApp1.Models;

namespace WinUIMvvmApp1.Pages
{
    public sealed partial class CategoriesPage : Page
    {
        public ObservableCollection<CategoryRow> Rows { get; } = new();

        public CategoriesPage()
        {
            this.InitializeComponent();
            CategoriesList.ItemsSource = Rows;
            _ = LoadAsync();
        }

        private async Task LoadAsync()
        {
            LoadingRing.IsActive = true;
            EmptyState.Visibility = Visibility.Collapsed;

            try
            {
                var categories = await App.Data.GetCategoriesAsync();

                Rows.Clear();
                foreach (var category in categories)
                    Rows.Add(new CategoryRow { Category = category });

                EmptyState.Visibility = Rows.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            }
            finally
            {
                LoadingRing.IsActive = false;
            }
        }

        private async void AddCategory_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new CategoryDialog { XamlRoot = this.XamlRoot };
            var result = await dialog.ShowAsync();

            if (result == ContentDialogResult.Primary && dialog.Result is not null)
            {
                await App.Data.AddCategoryAsync(dialog.Result);
                await LoadAsync();
            }
        }

        private async void EditCategory_Click(object sender, RoutedEventArgs e)
        {
            var row = (CategoryRow)((Button)sender).Tag;
            var dialog = new CategoryDialog(row.Category) { XamlRoot = this.XamlRoot };
            var result = await dialog.ShowAsync();

            if (result == ContentDialogResult.Primary && dialog.Result is not null)
            {
                await App.Data.UpdateCategoryAsync(dialog.Result);
                await LoadAsync();
            }
        }

        private async void DeleteCategory_Click(object sender, RoutedEventArgs e)
        {
            var row = (CategoryRow)((Button)sender).Tag;

            var confirm = new ContentDialog
            {
                Title = "Delete Category",
                Content = $"Delete \"{row.Name}\"? This cannot be undone.",
                PrimaryButtonText = "Delete",
                SecondaryButtonText = "Cancel",
                DefaultButton = ContentDialogButton.Secondary,
                XamlRoot = this.XamlRoot
            };

            if (await confirm.ShowAsync() == ContentDialogResult.Primary)
            {
                await App.Data.DeleteCategoryAsync(row.Category.Id);
                await LoadAsync();
            }
        }
    }

    public class CategoryRow
    {
        public ItemCategory Category { get; set; } = new();
        public string Name => Category.Name;
    }
}