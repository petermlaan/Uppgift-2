
namespace Personal;

internal class Program
{
    static void Main(string[] args)
    {
        bool run = true;
        while (run)
        {
            // Main menu
            Console.Clear();
            Console.WriteLine("Huvudmeny");
            Console.WriteLine("");
            Console.WriteLine("0. Avsluta");
            Console.WriteLine("1. Prisinformation");
            Console.WriteLine("2. Gruppris");
            Console.WriteLine("3. Upprepa 10 ggr");
            Console.WriteLine("4. Tredje ordet");
            Console.WriteLine();
            Console.Write("> ");

            string? read = Console.ReadLine();
            switch (read)
            {
                case "0":  // Exit
                    run = false;
                    Console.WriteLine("Programmet avslutas...\n");
                    break;
                case "1": // price info
                    Console.Write("Ålder: ");
                    int age = 0;
                    if (!int.TryParse(Console.ReadLine(), out age) || age < 0)
                    {
                        Error("Ålder måste vara ett heltal större än eller lika med noll.");
                        WaitForUser();
                        break;
                    }
                    if (age > 64)
                        Console.WriteLine("Pensionärspris: 90 kr");
                    else if (age > 19)
                        Console.WriteLine("Standardpris: 120 kr");
                    else
                        Console.WriteLine("Ungdomspris: 80 kr");
                    WaitForUser();
                    break;
                case "2": // group price
                    Console.Write("Antal personer: ");
                    int no = 0;
                    if (!int.TryParse(Console.ReadLine(), out no) || no < 0)
                    {
                        Error("Antal personer måste vara ett heltal större än eller lika med noll.");
                        WaitForUser();
                        break;
                    }
                    int price = 0;
                    for (int i = 0; i < no; i++)
                    {
                        Console.Write("Ålder: ");
                        int age2 = 0;
                        if (!int.TryParse(Console.ReadLine(), out age2) || age2 < 0)
                        {
                            Error("Ålder måste vara ett heltal större än eller lika med noll.");
                            break;
                        }
                        if (age2 > 64)
                            price += 90;
                        else if (age2 > 19)
                            price += 120;
                        else
                            price += 80;
                    }
                    if (price > 0)
                        Console.WriteLine("Gruppris: " + price);
                    WaitForUser();
                    break;
                case "3": // ouput 10 times
                    Console.Write("Skriv en text: ");
                    string text = Console.ReadLine() ?? "";
                    for (int i = 1; i < 11; i++)
                        Console.Write(i + ". " + text + " ");
                    Console.WriteLine();
                    WaitForUser();
                    break;
                case "4": // word split
                    Console.Write("Skriv tre eller fler ord: ");
                    string text2 = Console.ReadLine() ?? "";
                    var words = text2.Split(' ').Where(w => w.Length > 0);
                    if (words.Count() < 3)
                    {
                        Error("Minst tre ord.");
                        WaitForUser();
                        break;
                    }
                    Console.WriteLine(words.ElementAt(2));
                    WaitForUser();
                    break;
                default: // Incorrect choice
                    Error("Felaktigt val. Välj en siffra mellan 0 och 3.");
                    WaitForUser();
                    break;
            }
        }
    }

    /// <summary>
    /// Writes the error message to the console.
    /// </summary>
    /// <param name="message">The error message to be displayed.</param>
    static void Error(string message)
    {
        Console.WriteLine(message + "\n");
    }

    /// <summary>
    /// Writes a prompt to the console and waits for the user to press any key.
    /// </summary>
    static void WaitForUser()
    {
        Console.WriteLine("Tryck på valfri tangent för att fortsätta...");
        Console.ReadKey();
    }
}

