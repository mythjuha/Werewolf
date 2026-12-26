using System.Collections.Generic;
using System.Security.Cryptography;

namespace Werewolf.Extensions
{
    public static class ListExtensions
    {
        //public static void Shuffle<T>(this IList<T> list)
        //{
        //    using RandomNumberGenerator provider = RandomNumberGenerator.Create();
        //    int n = list.Count;
        //    while (n > 1)
        //    {
        //        byte[] box = new byte[1];
        //        do provider.GetBytes(box);
        //        while (!(box[0] < n * (Byte.MaxValue / n)));
        //        int k = (box[0] % n);
        //        n--;
        //        T value = list[k];
        //        list[k] = list[n];
        //        list[n] = value;
        //    }
        //}

        public static void ShuffleList<T>(this IList<T> list)
        {
            int n = list.Count;

            while (n > 1)
            {
                int k = RandomNumberGenerator.GetInt32(n);
                n--;
                T value = list[k];
                list[k] = list[n];
                list[n] = value;
            }
        }
    }
}
