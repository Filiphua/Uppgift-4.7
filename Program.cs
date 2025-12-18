using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("Skriv en eller fler tecken");
        string input = Console.ReadLine();
        string jämförlse2 = input.ToLower();
        Console.WriteLine("Skriv två tecken");
        string tecken = Console.ReadLine();
        string jämförelse = tecken.ToLower();
        if (tecken.Length != 2)
        {
            Console.WriteLine("Skriv in 2 tecken");
        }
        else if (jämförlse2.Contains(jämförelse[0]) && jämförlse2.Contains(jämförelse[1]))
        {
            Console.WriteLine("De två tecken finns i första sträng");
        }
        else if (jämförlse2.Contains(jämförelse[0]) || jämförlse2.Contains(jämförelse[1]))
        {
            Console.WriteLine("Endast ett av tecken finns i första sträng");
        }
        else
            Console.WriteLine("De tecken finns inte med i första sträng");

    }
}