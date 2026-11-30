using System;
using System.Collections.Generic;
using System.Text;

namespace BO157Items.Tools
{
    public static class LocalCollectionExtensions
    {
        public static T GetAndRemoveRandomElement<T>(this IList<T> list)
        {
            if (list.IsReadOnly)
                return default;

            var idx = Random.Range(0, list.Count);
            var elem = list[idx];
            list.RemoveAt(idx);

            return elem;
        }

        public static List<T> MaxBy<T>(this IEnumerable<T> enumerable, Func<T, int> getValue)
        {
            var res = new List<T>();
            var maxVal = (int?)null;
            foreach(var e in enumerable)
            {
                var valHere = getValue(e);
                if (maxVal == null || valHere > maxVal.GetValueOrDefault())
                {
                    maxVal = valHere;
                    res.Clear();
                    res.Add(e);
                }
                else if (maxVal == valHere)
                    res.Add(e);

            }

            return res;
        }

        public static List<T> MinBy<T>(this IEnumerable<T> enumerable, Func<T, int> getValue)
        {
            var res = new List<T>();
            var minVal = (int?)null;
            foreach (var e in enumerable)
            {
                var valHere = getValue(e);
                if (minVal == null || valHere < minVal.GetValueOrDefault())
                {
                    minVal = valHere;
                    res.Clear();
                    res.Add(e);
                }
                else if (minVal == valHere)
                    res.Add(e);

            }

            return res;
        }
    }
}
