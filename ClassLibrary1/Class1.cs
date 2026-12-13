namespace ClassLibrary1
{
    public static class StringExtension
    {
        public static int WordCount(this string str, char c)
        {
            if (str == null)
                return 0;

            int counter = 0;
            for (int i = 0; i < str.Length; i++)
            {
                if (str[i] == c)
                    counter++;
            }
            return counter;
        }
        public static string Invert(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return "";

            char[] arr = str.ToCharArray();
            Array.Reverse(arr);
            return new string(arr);
        }
    }
    public static class ArrayExtension
    {
        public static int Countt<T>(this T[] list, T value)
        {
            if (list == null)
                return 0;

            int amount = 0;
            for (int i = 0; i < list.Length; i++)
            {
                if (EqualityComparer<T>.Default.Equals(list[i], value))
                    amount++;
            }
            return amount;
        }
        public static void Unique<T>(this T[] list, out T[] list2)
        {
            if (list == null)
            {
                list2 = new T[0];
                return;
            }

            List<T> unique = new List<T>();
            for (int i = 0; i < list.Length; i++)
            {
                if (!unique.Contains(list[i]))
                    unique.Add(list[i]);
            }
            list2 = unique.ToArray();
        }
    }
    public class ExtendedDictionaryElement<T, U, V>
    {
        public T Key { get; set; }
        public U Value1 { get; set; }
        public V Value2 { get; set; }

        public ExtendedDictionaryElement(T key, U value1, V value2)
        {
            Key = key;
            Value1 = value1;
            Value2 = value2;
        }
    }
    public class ExtendedDictionary<T, U, V>
    {
        List<ExtendedDictionaryElement<T, U, V>> elements = new List<ExtendedDictionaryElement<T, U, V>>();

        public int Count
        {
            get { return elements.Count; }
        }

        private int FindIndex(T key)
        {
            for (int i = 0; i < elements.Count; i++)
            {
                if (EqualityComparer<T>.Default.Equals(elements[i].Key, key))
                    return i;
            }
            return -1;
        }

        public void Add(T key, U value1, V value2)
        {
            if (!ContainsKey(key))
                elements.Add(new ExtendedDictionaryElement<T, U, V>(key, value1, value2));
        }

        public void Remove(T key)
        {
            int idx = FindIndex(key);
            if (idx >= 0)
                elements.RemoveAt(idx);
        }

        public bool ContainsKey(T key)
        {
            return FindIndex(key) >= 0;
        }

        public bool ContainsValue(U value1, V value2)
        {
            for (int i = 0; i < elements.Count; i++)
            {
                if (EqualityComparer<U>.Default.Equals(elements[i].Value1, value1) &&
                    EqualityComparer<V>.Default.Equals(elements[i].Value2, value2))
                    return true;
            }

            return false;
        }

        public ExtendedDictionaryElement<T, U, V>? this[T key]
        {
            get
            {
                int idx = FindIndex(key);
                if (idx >= 0)
                    return elements[idx];

                return null;
            }
        }

        public List<ExtendedDictionaryElement<T, U, V>>.Enumerator GetEnumerator()
        {
            return elements.GetEnumerator();
        }
    }
}
