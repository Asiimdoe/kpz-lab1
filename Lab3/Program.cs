using ClassLibrary1;
using static System.Console;
string testt = "weeell weeell";

WriteLine(testt.WordCount('e'));
WriteLine(testt.Invert());

int[] test = { 3, 4, 5, 3, 4 };
string[] test2 = { "33", "33", "22" };
double[] test3 = { 3.1, 31.2, 5.3, 3.3, 3.1, 3.1 };

WriteLine(test.Countt(3));
WriteLine();
WriteLine(test2.Countt("33"));
WriteLine();
WriteLine(test3.Countt(3.3));
WriteLine("---");
foreach (var item in test2)
{
    WriteLine(item);
}

test2.Unique(out test2);
test.Unique(out test);
WriteLine();

foreach (var item in test2)
{
    WriteLine(item);
}
foreach (var item in test)
{
    WriteLine(item);
}

WriteLine();

ExtendedDictionary<int, string, double> dictionary =  new ExtendedDictionary<int, string, double>();
dictionary.Add(1, "aa", 3.2);
WriteLine(dictionary.ContainsKey(1));
WriteLine(dictionary.ContainsValue("aa",3.2));