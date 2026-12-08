using LibraryFines;

var library = new Library(new DailyFine());

while (true)
{
    Console.WriteLine("\n1 Add book  2 Add member  3 Borrow  4 Return  0 Exit");
    var choice = Console.ReadLine();
    if (choice == "0" || choice is null) break;
    try
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        switch (choice)
        {
            case "1": library.Books.Add(new Book(Ask("Title"))); break;
            case "2": library.Members.Add(new Member(Ask("Name"))); break;
            case "3": library.Borrow(Ask("Title"), Ask("Name"), today); break;
            case "4":
                var title = Ask("Title");
                var days = int.Parse(Ask("Returned how many days from today"));
                Console.WriteLine($"Fine: R{library.Return(title, today.AddDays(days)):0.00}");
                break;
            default: Console.WriteLine("Pick 0 to 4."); break;
        }
    }
    catch (Exception ex) when (ex is InvalidOperationException or FormatException or OverflowException)
    {
        Console.WriteLine(ex.Message);
    }
}

static string Ask(string label)
{
    Console.Write($"{label}: ");
    return Console.ReadLine()?.Trim() ?? "";
}