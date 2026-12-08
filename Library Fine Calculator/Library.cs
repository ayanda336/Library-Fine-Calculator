using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryFines;

public interface IFineRule { decimal Calculate(int daysLate); }

public class DailyFine : IFineRule
{
    // R2 for each late day
    public decimal Calculate(int daysLate) => Math.Max(0, daysLate) * 2m;
}

public abstract class Item
{
    public string Title { get; }
    protected Item(string title) => Title = title;
}

public class Book : Item
{
    public Book(string title) : base(title) { }
}

public class Member
{
    public string Name { get; }
    public Member(string name) => Name = name;
}

public class Loan
{
    public required Book Book { get; init; }
    public required Member Member { get; init; }
    public DateOnly DueDate { get; init; }
}

public class Library
{
    private readonly IFineRule _rule;
    public List<Book> Books { get; } = new();
    public List<Member> Members { get; } = new();
    public List<Loan> Loans { get; } = new();

    public Library(IFineRule rule) => _rule = rule;

    public void Borrow(string title, string name, DateOnly today)
    {
        var book = Books.FirstOrDefault(b => b.Title == title)
            ?? throw new InvalidOperationException("Book not found.");
        var member = Members.FirstOrDefault(m => m.Name == name)
            ?? throw new InvalidOperationException("Member not found.");
        if (Loans.Any(l => l.Book == book))
            throw new InvalidOperationException("Book is already borrowed.");
        Loans.Add(new Loan { Book = book, Member = member, DueDate = today.AddDays(14) });
    }

    public decimal Return(string title, DateOnly today)
    {
        var loan = Loans.FirstOrDefault(l => l.Book.Title == title)
            ?? throw new InvalidOperationException("That book is not on loan.");
        Loans.Remove(loan);
        return _rule.Calculate(today.DayNumber - loan.DueDate.DayNumber);
    }
}
