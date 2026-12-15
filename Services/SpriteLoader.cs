
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Media.Imaging;

namespace ElementsGame.Services;

public static class SpriteLoader
{
    private static readonly Dictionary<string, BitmapImage> Cache = new();

    public static BitmapImage Load(string spritePath)
    {
        if (string.IsNullOrWhiteSpace(spritePath))
        {
            throw new ArgumentException(
                "Путь к изображению не может быть пустым.",
                nameof(spritePath));
        }

        string normalizedPath = spritePath.Replace(
            '/', Path.DirectorySeparatorChar);

        if (Cache.TryGetValue(normalizedPath, out BitmapImage? cachedImage))
        {
            return cachedImage;
        }

        string fullPath = Path.Combine(
            AppContext.BaseDirectory,
            "Resources",
            "Sprites",
            normalizedPath);

        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException(
                $"Не найден файл изображения: {fullPath}",
                fullPath);
        }

        var image = new BitmapImage();

        image.BeginInit();
        image.UriSource = new Uri(fullPath, UriKind.Absolute);
        image.CacheOption = BitmapCacheOption.OnLoad;
        image.EndInit();
        image.Freeze();

        Cache.Add(normalizedPath, image);

        return image;
    }
}
