using ClassLibrary1;
using static System.Console;

string text = "weeell weeell";

WriteLine("WordCount('e'): " + text.WordCount('e'));
WriteLine("Invert: " + text.Invert());

int[] nums = { 3, 4, 5, 3, 4 };
string[] strings = { "33", "33", "22" };
double[] doubles = { 3.1, 31.2, 5.3, 3.3, 3.1, 3.1 };

WriteLine("Count 3: " + nums.Countt(3));
WriteLine("Count 33: " + strings.Countt("33"));
WriteLine("Count 3.3: " + doubles.Countt(3.3));
WriteLine("---");

PrintArray("Strings before Unique:", strings);

strings.Unique(out strings);
nums.Unique(out nums);
WriteLine();

PrintArray("Unique strings:", strings);
PrintArray("Unique ints:", nums);

WriteLine();

ExtendedDictionary<int, string, double> dictionary = new ExtendedDictionary<int, string, double>();
dictionary.Add(1, "aa", 3.2);
WriteLine("ContainsKey(1): " + dictionary.ContainsKey(1));
WriteLine("ContainsValue: " + dictionary.ContainsValue("aa", 3.2));

void PrintArray<T>(string title, T[] arr)
{
    WriteLine(title);
    foreach (var item in arr)
    {
        WriteLine(item);
    }
}