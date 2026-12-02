using CSharpLib.Utils;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharpLib.Extensions
{
    public static class IEnumerableExtensions
    {
        /// <summary>
        /// Returns an enumerable of lists where the individual lists are split by 
        /// a line in the original input for which splitFunction returns true.
        /// </summary>
        public static IEnumerable<List<T>> ChunkBy<T>(this IEnumerable<T> items, Func<T, bool> splitFunction)
        {
            var chunk = new List<T>();
            foreach (var item in items)
            {
                if (splitFunction(item))
                {
                    if (chunk.Count > 0)
                    {
                        yield return chunk;
                    }
                    chunk = new List<T>();
                }
                else
                {
                    chunk.Add(item);
                }
            }
            if (chunk.Count > 0)
            {
                yield return chunk;
            }
        }

        // Least Common Multiple (LCM) is the smallest number that is a multiple of all numbers.
        public static long Lcm(this IEnumerable<long> values)
        {
            var lcm = values.First();
            foreach (var value in values)
            {
                lcm = MathUtils.Lcm(lcm, value);
            }
            return lcm;
        }

        /// <summary>
        /// Given e.g. (['#', '.', '#', '.', '.'], t = '#') returns 20 (binary 10100)
        /// </summary>
        public static int FromBits(this IEnumerable<char> chars, char t = '1')
        {
            var s = new string([.. chars.Select(c => c == t ? '1' : '0')]);
            return Convert.ToInt32(s, 2);
        }

        /// <summary>
        /// Given e.g. [2, 8] returns 20 (binary 10100)
        /// </summary>
        public static int FromBits(this IEnumerable<int> ints)
        {
            var result = 0;
            ints.ToList().ForEach(i => result = result.WithBitSet(i));
            return result;
        }

    }
}
