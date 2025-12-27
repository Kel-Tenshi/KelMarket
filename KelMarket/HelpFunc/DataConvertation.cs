using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KelMarket.HelpFunc
{
    public static class GameProfileHelper
    {
        /// <summary>
        /// 1. Возвращает ObservableCollection со списком всех уникальных жанров
        /// из коллекции профилей игр.
        /// </summary>
        /// <param name="profiles">Коллекция профилей игр.</param>
        public static ObservableCollection<string> GetUniqueGenres(IEnumerable<GameProfile> profiles)
        {
            if (profiles == null)
            {
                return new ObservableCollection<string>();
            }

            var uniqueGenresQuery = profiles
                .Where(p => p.Genre != null)
                .SelectMany(p => p.Genre)
                .Distinct();

            return new ObservableCollection<string>(uniqueGenresQuery);
        }

        /// <summary>
        /// Превращает строку "Genre1 , genre2 ,..." в ObservableCollection жанров.
        /// Лишние пробелы удаляются, пустые жанры вида "" пропускаются.
        /// </summary>
        /// <param name="genreString">Строка с жанрами, разделенными запятой.</param>
        public static ObservableCollection<string> ParseGenresFromString(string genreString)
        {
            if (string.IsNullOrWhiteSpace(genreString))
            {
                return new ObservableCollection<string>();
            }

            var parsedGenresQuery = genreString
                .Split(',')
                .Select(g => g.Trim())
                .Where(g => !string.IsNullOrWhiteSpace(g));

            return new ObservableCollection<string>(parsedGenresQuery);
        }
    }
}
