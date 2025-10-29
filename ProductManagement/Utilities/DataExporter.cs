using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using BusinessObjects.Models;

namespace ProductManagement.Utilities
{
    public static class DataExporter
    {
        public static void ExportToJson(List<Product> products, string filePath)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };
                
                var json = JsonSerializer.Serialize(products, options);
                File.WriteAllText(filePath, json);
                Logger.LogInfo($"Data exported to {filePath}");
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error exporting data to {filePath}", ex);
                throw;
            }
        }

        public static List<Product> ImportFromJson(string filePath)
        {
            try
            {
                var json = File.ReadAllText(filePath);
                var products = JsonSerializer.Deserialize<List<Product>>(json);
                Logger.LogInfo($"Data imported from {filePath}");
                return products ?? new List<Product>();
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error importing data from {filePath}", ex);
                throw;
            }
        }

        public static void ExportToCsv(List<Product> products, string filePath)
        {
            try
            {
                using var writer = new StreamWriter(filePath);
                writer.WriteLine("ID,Product Name,Price,Units In Stock,Category");
                
                foreach (var product in products)
                {
                    writer.WriteLine($"{product.ProductId},{product.ProductName},{product.Price},{product.UnitsInStock},{product.Category?.CategoryName}");
                }
                
                Logger.LogInfo($"Data exported to CSV: {filePath}");
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error exporting CSV to {filePath}", ex);
                throw;
            }
        }
    }
}
