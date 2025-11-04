using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public class Program
{
    public static void Main()
        
    {
        var results = Unravel("a[b|c]d[e|f]");  //it calls the "Unravel" function with "a[b|c.."
        foreach (var s in results)              //it prints each result on a new line
            Console.WriteLine(s);
    }
    public static string[] Unravel(string input)        //take a single string (like a[b|c..)
    {                                      //return an array of strings(string[])containing all combinations
        //Regular expression to find all [...] groups
        var pattern = @"\[[^\[\]]*\]";
        var matches = Regex.Matches(input, pattern);
        
        //Start with one combination - the original input

        var combination = new List<string> { input};
        //loop
        //For each [...] group found
        foreach (Match match in matches)
        {
            var options = match.Value.Trim('[', ']').Split('|');
            var newCombination = new List<string>();

            //Replace the first [...] occurrence in each current combination

            foreach (var combo in combination)
            {
                foreach (var option in options)
                {
                    newCombination.Add(combo.Replace(match.Value, option));
                }
            }
            combination = newCombination;
        }
        //sort alphabetically and return
        combination.Sort();
        return combination.ToArray();
    }
}