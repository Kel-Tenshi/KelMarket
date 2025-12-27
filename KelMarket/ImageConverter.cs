using KelMarket.HelpFunc;
using System;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace KelMarket
{
    public class PathToImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string path = value as string;

            if (string.IsNullOrEmpty(path)) return null;

            try
            {
                var image = new BitmapImage();
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.CreateOptions = BitmapCreateOptions.IgnoreImageCache;

                if (path.StartsWith("/"))
                {
                   
                    string packUri = $"pack://application:,,,/{path.TrimStart('/')}";
                    image.UriSource = new Uri(packUri, UriKind.Absolute);
                }
                else
                {
          
                    if (!File.Exists(path)) return null;
                    image.UriSource = new Uri(Path.GetFullPath(path));
                }

                image.EndInit();
                image.Freeze();
                return image;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}