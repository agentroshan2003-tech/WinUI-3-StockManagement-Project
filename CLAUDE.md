\# WPF Dashboard with MaterialDesignInXAML + Supabase — Setup Guide



Overview



You'll build a WPF Windows app with a flat, modern UI (no default gray Windows controls) that connects to Supabase (Postgres) as the cloud database, with a Dashboard page containing a customized DataGrid for stock/product data.



Two ways to talk to Supabase:



Option A — Supabase REST API (via HttpClient) — simplest, works like any REST backend, respects Supabase's Row Level Security (RLS).

Option B — Direct Postgres connection (via Npgsql) — faster for complex queries, bypasses REST layer.



Recommendation: Use Option A (REST API) — it's what Supabase is designed around, keeps your Postgres credentials off the client, and lets you use Supabase Auth + RLS properly for security.



This replaces the hand-rolled flat styles from the previous guide with \*\*MaterialDesignInXAML\*\*, a ready-made design system for WPF.



\---

\## 1. Install the Package



```

Install-Package MaterialDesignThemes

```

(This pulls in `MaterialDesignColors` as a dependency automatically.)



\---



\## 2. Wire Up App.xaml



Replace your `App.xaml` resources with the Material Design theme dictionaries:



```xml

<Application x:Class="StockDashboard.App.App"

&#x20;            xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"

&#x20;            xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">

&#x20;   <Application.Resources>

&#x20;       <ResourceDictionary>

&#x20;           <ResourceDictionary.MergedDictionaries>

&#x20;               <ResourceDictionary Source="pack://application:,,,/MaterialDesignThemes.Wpf;component/Themes/MaterialDesignTheme.Light.xaml" />

&#x20;               <ResourceDictionary Source="pack://application:,,,/MaterialDesignThemes.Wpf;component/Themes/MaterialDesignTheme.Defaults.xaml" />

&#x20;               <ResourceDictionary Source="pack://application:,,,/MaterialDesignColors;component/Themes/Recommended/Primary/MaterialDesignColor.Blue.xaml" />

&#x20;               <ResourceDictionary Source="pack://application:,,,/MaterialDesignColors;component/Themes/Recommended/Accent/MaterialDesignColor.Lime.xaml" />

&#x20;           </ResourceDictionary.MergedDictionaries>

&#x20;       </ResourceDictionary>

&#x20;   </Application.Resources>

</Application>

```



Swap `Blue`/`Lime` for any palette from Material Design's color list if you want a different brand color.



\---



\## 3. Update MainWindow to Use the Material Style



```xml

<Window x:Class="StockDashboard.App.MainWindow"

&#x20;       xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"

&#x20;       xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"

&#x20;       xmlns:materialDesign="http://materialdesigninxaml.net/winfx/xaml/themes"

&#x20;       TextElement.Foreground="{DynamicResource MaterialDesignBody}"

&#x20;       Background="{DynamicResource MaterialDesignPaper}"

&#x20;       FontFamily="{materialDesign:MaterialDesignFont}"

&#x20;       Title="Stock Dashboard" Height="720" Width="1200">



&#x20;   <materialDesign:DialogHost>

&#x20;       <Grid>

&#x20;           <Grid.ColumnDefinitions>

&#x20;               <ColumnDefinition Width="220"/>

&#x20;               <ColumnDefinition Width="\*"/>

&#x20;           </Grid.ColumnDefinitions>



&#x20;           <!-- Sidebar -->

&#x20;           <materialDesign:Card Grid.Column="0" Background="{DynamicResource MaterialDesignDarkBackground}">

&#x20;               <StackPanel>

&#x20;                   <TextBlock Text="STOCK APP" FontSize="20" FontWeight="Bold"

&#x20;                              Foreground="White" Margin="20"/>



&#x20;                   <Button Content="Dashboard" Style="{StaticResource MaterialDesignFlatButton}"

&#x20;                           Foreground="White" HorizontalContentAlignment="Left" Margin="10,5"

&#x20;                           Click="NavDashboard\_Click"/>

&#x20;                   <Button Content="Products" Style="{StaticResource MaterialDesignFlatButton}"

&#x20;                           Foreground="White" HorizontalContentAlignment="Left" Margin="10,5"

&#x20;                           Click="NavProducts\_Click"/>

&#x20;                   <Button Content="Stock Entry" Style="{StaticResource MaterialDesignFlatButton}"

&#x20;                           Foreground="White" HorizontalContentAlignment="Left" Margin="10,5"/>

&#x20;                   <Button Content="Reports" Style="{StaticResource MaterialDesignFlatButton}"

&#x20;                           Foreground="White" HorizontalContentAlignment="Left" Margin="10,5"/>

&#x20;               </StackPanel>

&#x20;           </materialDesign:Card>



&#x20;           <!-- Main content -->

&#x20;           <Frame x:Name="MainFrame" Grid.Column="1" NavigationUIVisibility="Hidden" Margin="20"/>

&#x20;       </Grid>

&#x20;   </materialDesign:DialogHost>

</Window>

```



`DialogHost` isn't required, but it's included because Material Design's popup dialogs (used later for "Add Product" forms, confirmations, etc.) need it as a wrapper.



\---



\## 4. Dashboard Page with Material DataGrid



`Pages/DashboardPage.xaml`:



```xml

<Page x:Class="StockDashboard.App.Pages.DashboardPage"

&#x20;     xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"

&#x20;     xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"

&#x20;     xmlns:materialDesign="http://materialdesigninxaml.net/winfx/xaml/themes">



&#x20;   <Grid Margin="10">

&#x20;       <Grid.RowDefinitions>

&#x20;           <RowDefinition Height="Auto"/>

&#x20;           <RowDefinition Height="Auto"/>

&#x20;           <RowDefinition Height="\*"/>

&#x20;       </Grid.RowDefinitions>



&#x20;       <TextBlock Text="Product Stock Overview" Style="{StaticResource MaterialDesignHeadline5TextBlock}"

&#x20;                   Margin="0,0,0,15"/>



&#x20;       <!-- Search box with Material floating label -->

&#x20;       <TextBox Grid.Row="1" x:Name="SearchBox"

&#x20;                 materialDesign:HintAssist.Hint="Search products..."

&#x20;                 Style="{StaticResource MaterialDesignOutlinedTextBox}"

&#x20;                 Width="300" HorizontalAlignment="Left" Margin="0,0,0,15"

&#x20;                 TextChanged="SearchBox\_TextChanged"/>



&#x20;       <!-- DataGrid inside a Material Card for elevation/shadow -->

&#x20;       <materialDesign:Card Grid.Row="2" Padding="0">

&#x20;           <DataGrid x:Name="ProductsGrid"

&#x20;                     Style="{StaticResource MaterialDesignDataGrid}"

&#x20;                     AutoGenerateColumns="False"

&#x20;                     CanUserAddRows="False"

&#x20;                     IsReadOnly="True"

&#x20;                     materialDesign:DataGridAssist.CellPadding="13 8 8 8"

&#x20;                     materialDesign:DataGridAssist.ColumnHeaderPadding="8">



&#x20;               <DataGrid.Columns>

&#x20;                   <DataGridTextColumn Header="SKU" Binding="{Binding Sku}" Width="120"/>

&#x20;                   <DataGridTextColumn Header="Product Name" Binding="{Binding Name}" Width="\*"/>

&#x20;                   <DataGridTextColumn Header="Category" Binding="{Binding Category}" Width="150"/>

&#x20;                   <DataGridTextColumn Header="Stock" Binding="{Binding CurrentStock}" Width="100"/>



&#x20;                   <!-- Status column using a Material Chip look -->

&#x20;                   <DataGridTemplateColumn Header="Status" Width="140">

&#x20;                       <DataGridTemplateColumn.CellTemplate>

&#x20;                           <DataTemplate>

&#x20;                               <Border CornerRadius="12" Padding="10,4" HorizontalAlignment="Left"

&#x20;                                       Background="{Binding StatusColor}">

&#x20;                                   <TextBlock Text="{Binding StatusText}" Foreground="White" FontSize="12"/>

&#x20;                               </Border>

&#x20;                           </DataTemplate>

&#x20;                       </DataGridTemplateColumn.CellTemplate>

&#x20;                   </DataGridTemplateColumn>

&#x20;               </DataGrid.Columns>

&#x20;           </DataGrid>

&#x20;       </materialDesign:Card>

&#x20;   </Grid>

</Page>

```



\*\*Key Material-specific pieces used here:\*\*

\- `Style="{StaticResource MaterialDesignDataGrid}"` — instantly applies Material's flat, shadow-free grid look with proper row hover/selection states.

\- `materialDesign:DataGridAssist.CellPadding` / `ColumnHeaderPadding` — controls spacing without custom `ControlTemplate`s.

\- `materialDesign:Card` — wraps the grid in a subtle elevated card (gives it the shadow/depth look Material Design is known for).

\- `materialDesign:HintAssist.Hint` — gives the search box a floating label instead of placeholder text.

\- `MaterialDesignHeadline5TextBlock` — typography style so your page titles match Material's type scale automatically.



\---



\## 5. Code-Behind (Same as Before, No Changes Needed)



```csharp

public partial class DashboardPage : Page

{

&#x20;   private readonly SupabaseService \_supabase = new();



&#x20;   public DashboardPage()

&#x20;   {

&#x20;       InitializeComponent();

&#x20;       LoadData();

&#x20;   }



&#x20;   private async void LoadData()

&#x20;   {

&#x20;       var products = await \_supabase.GetProductsAsync();



&#x20;       foreach (var p in products)

&#x20;       {

&#x20;           if (p.CurrentStock <= p.ReorderLevel)

&#x20;           {

&#x20;               p.StatusText = "Low Stock";

&#x20;               p.StatusColor = "#E74C3C";

&#x20;           }

&#x20;           else

&#x20;           {

&#x20;               p.StatusText = "In Stock";

&#x20;               p.StatusColor = "#2ECC71";

&#x20;           }

&#x20;       }



&#x20;       ProductsGrid.ItemsSource = products;

&#x20;   }



&#x20;   private void SearchBox\_TextChanged(object sender, TextChangedEventArgs e)

&#x20;   {

&#x20;       var view = CollectionViewSource.GetDefaultView(ProductsGrid.ItemsSource);

&#x20;       view.Filter = item =>

&#x20;           ((Product)item).Name.Contains(SearchBox.Text, StringComparison.OrdinalIgnoreCase);

&#x20;   }

}

```



\*(Your `SupabaseService` and `Product` model from the previous guide don't change at all — only the XAML/styling layer changes.)\*



\---



\## 6. Add Product Dialog (Material Design's Signature Feature)



Instead of a separate popup window, use `DialogHost` for an in-app modal — this is one of the nicer things Material Design gives you for free:



```xml

<Button Content="+ Add Product" Style="{StaticResource MaterialDesignRaisedButton}"

&#x20;       Click="AddProduct\_Click" Margin="0,0,0,10" HorizontalAlignment="Right"/>

```



```csharp

private async void AddProduct\_Click(object sender, RoutedEventArgs e)

{

&#x20;   var dialogContent = new AddProductDialog(); // a small UserControl with form fields

&#x20;   var result = await DialogHost.Show(dialogContent, "RootDialog");

&#x20;   if (result is Product newProduct)

&#x20;   {

&#x20;       await \_supabase.AddProductAsync(newProduct);

&#x20;       LoadData(); // refresh grid

&#x20;   }

}

```

Wrap your `MainWindow`'s content in `<materialDesign:DialogHost Identifier="RootDialog">` (already shown in Step 3) for this to work.



\---



\## 7. Quick Reference — Useful Material Styles



| Element | Style to use |

|---|---|

| Primary action button | `MaterialDesignRaisedButton` |

| Secondary/text button | `MaterialDesignFlatButton` |

| Icon-only button | `MaterialDesignIconButton` |

| Text input | `MaterialDesignOutlinedTextBox` or `MaterialDesignFilledTextBox` |

| Card/panel | `<materialDesign:Card>` |

| Page title | `MaterialDesignHeadline5TextBlock` |

| Section label | `MaterialDesignSubtitle1TextBlock` |

| DataGrid | `MaterialDesignDataGrid` |



Full style catalog/demo app: search "Material Design In XAML Toolkit" demo on GitHub — it ships with a live gallery of every control style.



\---



\## 8. Next Steps



1\. Run the app — you should immediately see rounded cards, proper elevation shadows, and Material typography without writing custom `ControlTemplate`s.

2\. Build the \*\*Products page\*\* and \*\*Stock Entry page\*\* the same way — reuse `MaterialDesignCard`, `MaterialDesignDataGrid`, and `DialogHost` patterns.

3\. Optional: add a dark mode toggle by swapping `MaterialDesignTheme.Light.xaml` for `MaterialDesignTheme.Dark.xaml` at runtime using `PaletteHelper` (Material Design's built-in theme switcher API).

