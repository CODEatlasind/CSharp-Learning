internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        Console.WriteLine("Enter a command (hello/goodbye):");
        // Read user input into a nullable string as it can be null if the user just presses Enter
        string? selection = Console.ReadLine();
        // It can be null if the user just presses Enter, so we use the null-conditional operator to safely call ToLower() on it
        switch (selection?.ToLower())
        {
            case "hello":
                Console.WriteLine("Hello!");
                break;
            case "goodbye":
                Console.WriteLine("Goodbye!");
                break;
            default:
                Console.WriteLine("Invalid command.");
                break;
        }
    }
}