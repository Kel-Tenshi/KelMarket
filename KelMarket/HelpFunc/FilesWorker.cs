using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;

namespace KelMarket.HelpFunc
{
    /// <summary>
    /// Статичный класс-помощник для чтения и записи данных в JSON файлы.
    /// Использует System.Text.Json.
    /// Корректно обрабатывает относительные (от .exe) и абсолютные пути.
    /// </summary>
    public static class JsonHelper
    {
        private static readonly JsonSerializerOptions _options = new()
        {
            WriteIndented = true
        };


        /// <summary>
        /// Преобразует относительный путь в абсолютный (относительно .exe).
        /// Если путь уже абсолютный, возвращает его без изменений.
        /// </summary>
        /// <param name="filePath">Абсолютный или относительный путь к файлу.</param>
        /// <returns>Абсолютный путь к файлу.</returns>
        public static string ResolvePath(string filePath)
        {
            if (Path.IsPathRooted(filePath))
            {
                return filePath;
            }

            return Path.Combine(AppContext.BaseDirectory, filePath);
        }

        /// <summary>
        /// Записывает (сериализует) словарь Dictionary<string, string> в JSON файл.
        /// </summary>
        /// <param name="filePath">Путь к файлу (абсолютный или относительный).</param>
        /// <param name="data">Словарь для записи.</param>
        public static void WriteDictionary(string filePath, Dictionary<string, string> data)
        {
            try
            {
                string absolutePath = ResolvePath(filePath);

                string directory = Path.GetDirectoryName(absolutePath)!;
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                string jsonString = JsonSerializer.Serialize(data, _options);
                File.WriteAllText(absolutePath, jsonString, Encoding.UTF8);
            }
            catch (Exception ex)
            {

            }
        }

        /// <summary>
        /// Читает (десериализует) JSON файл в словарь Dictionary<string, string>.
        /// </summary>
        /// <param name="filePath">Путь к файлу (абсолютный или относительный).</param>
        /// <returns>Прочитанный словарь. Возвращает пустой словарь, если файл не найден или в случае ошибки.</returns>
        public static Dictionary<string, string> ReadDictionary(string filePath)
        {
            try
            {
                string absolutePath = ResolvePath(filePath);

                if (!File.Exists(absolutePath))
                {
                    return new Dictionary<string, string>();
                    
                }

                string jsonString = File.ReadAllText(absolutePath, Encoding.UTF8);

                if (string.IsNullOrWhiteSpace(jsonString))
                {
                    MessageBox.Show("Файла пуст!");
                    return new Dictionary<string, string>();
                }

                var data = JsonSerializer.Deserialize<Dictionary<string, string>>(jsonString);
                return data ?? new Dictionary<string, string>();
            }
            catch (Exception ex)
            {
                return new Dictionary<string, string>();
            }
        }


        /// <summary>
        /// Записывает (сериализует) список List<string> в JSON файл.
        /// </summary>
        /// <param name="filePath">Путь к файлу (абсолютный или относительный).</param>
        /// <param name="data">Список для записи.</param>
        public static void WriteList(string filePath, List<string> data)
        {
            try
            {
                string absolutePath = ResolvePath(filePath);

                string directory = Path.GetDirectoryName(absolutePath)!;
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                string jsonString = JsonSerializer.Serialize(data, _options);
                File.WriteAllText(absolutePath, jsonString, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[JsonHelper] Ошибка записи списка в {filePath}: {ex.Message}");
            }
        }

        /// <summary>
        /// Читает (десериализует) JSON файл в список List<string>.
        /// </summary>
        /// <param name="filePath">Путь к файлу (абсолютный или относительный).</param>
        /// <returns>Прочитанный список. Возвращает пустой список, если файл не найден или в случае ошибки.</returns>
        public static List<string> ReadList(string filePath)
        {
            try
            {
                string absolutePath = ResolvePath(filePath);

                if (!File.Exists(absolutePath))
                {
                    return new List<string>();
                }

                string jsonString = File.ReadAllText(absolutePath, Encoding.UTF8);

                if (string.IsNullOrWhiteSpace(jsonString))
                {
                    return new List<string>();
                }

                var data = JsonSerializer.Deserialize<List<string>>(jsonString);
                return data ?? new List<string>();
            }
            catch (Exception ex)
            {
                return new List<string>();
            }
        }
    }

}
