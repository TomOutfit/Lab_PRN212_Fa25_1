using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BusinessObjects;
using BusinessObjects.Models;
using Services;
using Services.Interfaces;
using ProductManagement.Utilities;

namespace ProductManagement;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly IProductService productService;
    private readonly ICategoryService categoryService;

    public MainWindow(IProductService productService, ICategoryService categoryService)
    {
        this.productService = productService;
        this.categoryService = categoryService;
        InitializeComponent();
        Logger.LogInfo("MainWindow constructed");
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        Logger.LogInfo("MainWindow Loaded event");
        LoadCategories();
        LoadProducts();
    }

    private void LoadCategories()
    {
        var cats = categoryService.GetAll();
        cboCategory.ItemsSource = cats;
        cboCategory.DisplayMemberPath = nameof(Category.CategoryName);
        cboCategory.SelectedValuePath = nameof(Category.CategoryId);
    }

    private void LoadProducts()
    {
        dgData.ItemsSource = productService.GetAll().OrderBy(p => p.ProductId).ToList();
    }

    private void dgData_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (dgData.SelectedItem is Product p)
        {
            txtProductID.Text = p.ProductId.ToString();
            txtProductName.Text = p.ProductName;
            txtPrice.Text = p.Price.ToString();
            txtUnitsInStock.Text = p.UnitsInStock.ToString();
            cboCategory.SelectedValue = p.CategoryId;
        }
    }

    private void btnCreate_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Product name is required", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Please enter a valid price (>= 0)", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            if (!short.TryParse(txtUnitsInStock.Text, out short units) || units < 0)
            {
                MessageBox.Show("Please enter a valid units in stock (>= 0)", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            if (cboCategory.SelectedValue == null)
            {
                MessageBox.Show("Please select a category", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var p = new Product
            {
                ProductName = txtProductName.Text.Trim(),
                Price = price,
                UnitsInStock = units,
                CategoryId = Convert.ToInt32(cboCategory.SelectedValue)
            };
            productService.Create(p);
            LoadProducts();
            ClearForm();
            MessageBox.Show("Product created successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error creating product: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            Logger.LogError($"Error creating product: {ex.Message}");
        }
    }

    private void btnUpdate_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!int.TryParse(txtProductID.Text, out int productId) || productId <= 0)
            {
                MessageBox.Show("Please select a product to update", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Product name is required", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Please enter a valid price (>= 0)", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            if (!short.TryParse(txtUnitsInStock.Text, out short units) || units < 0)
            {
                MessageBox.Show("Please enter a valid units in stock (>= 0)", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            if (cboCategory.SelectedValue == null)
            {
                MessageBox.Show("Please select a category", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var p = new Product
            {
                ProductId = productId,
                ProductName = txtProductName.Text.Trim(),
                Price = price,
                UnitsInStock = units,
                CategoryId = Convert.ToInt32(cboCategory.SelectedValue)
            };
            productService.Update(p);
            LoadProducts();
            MessageBox.Show("Product updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error updating product: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            Logger.LogError($"Error updating product: {ex.Message}");
        }
    }

    private void btnDelete_Click(object sender, RoutedEventArgs e)
    {
        if (dgData.SelectedItem is Product p)
        {
            var result = MessageBox.Show($"Are you sure you want to delete product '{p.ProductName}'?", 
                                        "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
        {
            try
            {
                    productService.Delete(p.ProductId);
                    LoadProducts();
                    ClearForm();
                    MessageBox.Show("Product deleted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                    MessageBox.Show($"Error deleting product: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    Logger.LogError($"Error deleting product: {ex.Message}");
                }
            }
        }
        else
        {
            MessageBox.Show("Please select a product to delete", "No Selection", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void btnClose_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void btnSearch_Click(object sender, RoutedEventArgs e)
    {
        PerformSearch();
    }

    private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
    {
        // Real-time search as user types
        PerformSearch();
    }

    private void PerformSearch()
    {
        try
        {
            var keyword = txtSearch.Text?.Trim();
            var all = productService.GetAll().OrderBy(p => p.ProductId);
            if (!string.IsNullOrEmpty(keyword))
            {
                all = all.Where(p => (p.ProductName ?? string.Empty).Contains(keyword, StringComparison.OrdinalIgnoreCase)).OrderBy(p => p.ProductId);
            }
            var resultList = all.ToList();
            dgData.ItemsSource = resultList;
            Logger.LogInfo($"Search performed with keyword: '{keyword}', found {resultList.Count} results");
        }
        catch (Exception ex)
        {
            Logger.LogError($"Error during search: {ex.Message}");
            MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void btnClearSearch_Click(object sender, RoutedEventArgs e)
    {
        txtSearch.Clear();
        LoadProducts();
    }

    private void btnAnalytics_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var products = productService.GetAll();
            var totalProducts = products.Count;
            var totalValue = products.Sum(p => p.Price * p.UnitsInStock);
            var avgPrice = products.Any() ? products.Average(p => p.Price) : 0;
            var lowStock = products.Count(p => p.UnitsInStock < 10);
            var categories = products.GroupBy(p => p.Category?.CategoryName ?? "Unknown")
                                   .OrderByDescending(g => g.Count())
                                   .Take(5);

            var analytics = $"📊 PRODUCT ANALYTICS REPORT\n\n" +
                          $"📦 Total Products: {totalProducts:N0}\n" +
                          $"💰 Total Inventory Value: {totalValue:C2}\n" +
                          $"📈 Average Price: {avgPrice:C2}\n" +
                          $"⚠️ Low Stock Items: {lowStock}\n\n" +
                          $"🏆 TOP CATEGORIES:\n";

            foreach (var cat in categories)
            {
                analytics += $"• {cat.Key}: {cat.Count()} products\n";
            }

            MessageBox.Show(analytics, "Analytics Report", MessageBoxButton.OK, MessageBoxImage.Information);
            Logger.LogInfo("Analytics report generated");
        }
        catch (Exception ex)
        {
            Logger.LogError($"Error generating analytics: {ex.Message}");
            MessageBox.Show($"Lỗi khi tạo báo cáo: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void btnExport_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var saveDialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "JSON files (*.json)|*.json|CSV files (*.csv)|*.csv",
                Title = "Export dữ liệu sản phẩm"
            };

            if (saveDialog.ShowDialog() == true)
            {
                var products = productService.GetAll().OrderBy(p => p.ProductId).ToList();
                
                if (saveDialog.FileName.EndsWith(".json"))
                {
                    ExportToJson(products, saveDialog.FileName);
                }
                else if (saveDialog.FileName.EndsWith(".csv"))
                {
                    ExportToCsv(products, saveDialog.FileName);
                }

                MessageBox.Show($"Đã xuất {products.Count} sản phẩm thành công!", "Export", MessageBoxButton.OK, MessageBoxImage.Information);
                Logger.LogInfo($"Data exported to {saveDialog.FileName}");
            }
        }
        catch (Exception ex)
        {
            Logger.LogError($"Error during export: {ex.Message}");
            MessageBox.Show($"Lỗi khi xuất dữ liệu: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ExportToJson(List<Product> products, string filePath)
    {
        var json = System.Text.Json.JsonSerializer.Serialize(products, new System.Text.Json.JsonSerializerOptions
        {
            WriteIndented = true
        });
        System.IO.File.WriteAllText(filePath, json);
    }

    private void ExportToCsv(List<Product> products, string filePath)
    {
        using var writer = new System.IO.StreamWriter(filePath);
        writer.WriteLine("ID,Product Name,Price,Units In Stock,Category");
        
        foreach (var product in products)
        {
            writer.WriteLine($"{product.ProductId},{product.ProductName},{product.Price},{product.UnitsInStock},{product.Category?.CategoryName}");
        }
    }

    private void ClearForm()
    {
        txtProductID.Clear();
        txtProductName.Clear();
        txtPrice.Clear();
        txtUnitsInStock.Clear();
        cboCategory.SelectedIndex = -1;
    }

    private void btnBackup_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var backupPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "backups");
            if (!System.IO.Directory.Exists(backupPath))
                System.IO.Directory.CreateDirectory(backupPath);

            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var backupFile = System.IO.Path.Combine(backupPath, $"backup_{timestamp}.json");
            
            var products = productService.GetAll().OrderBy(p => p.ProductId).ToList();
            ExportToJson(products, backupFile);
            
            MessageBox.Show($"Backup created successfully!\nLocation: {backupFile}", "Backup Complete", 
                          MessageBoxButton.OK, MessageBoxImage.Information);
            Logger.LogInfo($"Backup created: {backupFile}");
        }
        catch (Exception ex)
        {
            Logger.LogError($"Error creating backup: {ex.Message}");
            MessageBox.Show($"Lỗi khi tạo backup: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}