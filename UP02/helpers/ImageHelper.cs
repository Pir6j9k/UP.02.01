
using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace UP02.helpers
{
    public static class ImageHelper
    {
        private static readonly string ImagesPath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");

        public static ImageSource LoadImage(string photo)
        {
            string imagePath = null;

            try
            {
                if (!string.IsNullOrWhiteSpace(photo))
                {
                    photo = photo.Trim();

                    if (Path.IsPathRooted(photo))
                    {
                        imagePath = photo;
                    }
                    else
                    {
                        string fileName = photo.Replace('/', '\\');

                        if (fileName.StartsWith("images\\", StringComparison.OrdinalIgnoreCase))
                            fileName = fileName.Substring(7);

                        imagePath = Path.Combine(ImagesPath, fileName);
                    }
                }

                if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath))
                {
                    imagePath = Path.Combine(ImagesPath, "picture.png");
                }

                if (!File.Exists(imagePath))
                {
                    MessageBox.Show("Файл изображения не найден:\n" + imagePath);
                    return null;
                }

                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                bitmap.Freeze();

                return bitmap;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить изображение:\n" + imagePath +
                    "\n\nОшибка: " + ex.Message);

                return null;
            }
        }
    }
}
