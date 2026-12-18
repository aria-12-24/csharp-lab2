Console.WriteLine("Angelica Izon");
Console.WriteLine("Name Reverser");

string again = "";
do
{
    Console.Write("Enter a name: ");
    string name = Console.ReadLine() ?? "";

    char[] nameArray = name.ToCharArray();
    Array.Reverse(nameArray);
    string reversedName = new string(nameArray);
    Console.WriteLine($"Reversed name: {reversedName}");

    Console.Write("Do you want to reverse another name? (y/n): ");
    again = Console.ReadLine() ?? "";
} while (again.ToLower() == "y");