string again;

Console.WriteLine("Angelica Izon");
Console.WriteLine("Word Counter");

do
{
    Console.WriteLine("Enter a sentence:");
    string sentence = Console.ReadLine() ?? "";
    int wordCount = sentence.Split(new char[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;
    Console.WriteLine($"The sentence contains {wordCount} words.");

    Console.WriteLine("Do you want to enter another sentence? (y/n)");
    again = Console.ReadLine() ?? "";
    again = again.ToLower();
} while (again == "y");
