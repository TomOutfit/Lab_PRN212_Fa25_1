using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using BusinessObjects.Models;

namespace DataAccessLayer.Utilities;

public static class DataLoader
{
    private static readonly string DataDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
    private static readonly string DataFilePath = Path.Combine(DataDirectory, "data.json");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        AllowTrailingCommas = true,
        ReadCommentHandling = JsonCommentHandling.Skip
    };

    public static JsonRoot LoadFromJson()
    {
        if (!File.Exists(DataFilePath))
        {
            var empty = new JsonRoot();
            SaveToJson(empty);
            return empty;
        }

        try
        {
            string json = File.ReadAllText(DataFilePath);
            var data = JsonSerializer.Deserialize<JsonRoot>(json, JsonOptions);
            if (data == null)
            {
                throw new Exception("JSON content is null or invalid");
            }

            if (data.Products != null && data.Categories != null)
            {
                foreach (var product in data.Products)
                {
                    product.Category = data.Categories.FirstOrDefault(c => c.CategoryId == product.CategoryId);
                }
            }

            return data;
        }
        catch (JsonException ex)
        {
            throw new Exception($"JSON parse error: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error loading JSON: {ex.Message}", ex);
        }
    }

    public static void SaveToJson(JsonRoot data)
    {
        try
        {
            if (!Directory.Exists(DataDirectory))
            {
                Directory.CreateDirectory(DataDirectory);
            }

            string json = JsonSerializer.Serialize(data, JsonOptions);
            File.WriteAllText(DataFilePath, json);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error saving JSON: {ex.Message}", ex);
        }
    }
}


