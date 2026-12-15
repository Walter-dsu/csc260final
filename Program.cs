using LibrarySystem;

class Program
{
    static void Main(string[] args)
    {
        var system = new CheckoutSystem(6);
        var cleanCode = new Book("Clean Code", 1001, "Robert C. Martin");
        var dune = new Audiobook("Dune", 1002, "Scott Brick");
        var hobbit = new Book("The Hobbit", 1003, "J.R.R. Tolkien");
        var t1 = new Book("Temp Title A", 2001, "A. Author");
        var t2 = new Book("Temp Title B", 2002, "B. Author");
        var t3 = new Book("Temp Title C", 2003, "C. Author");

        Console.WriteLine("----");
        system.Add(cleanCode);
        system.Add(dune);
        system.Add(hobbit);
        system.Add(t1);
        system.Add(t2);
        system.Add(t3);

        var alice = new Student("Alice", 5001);
        var prof = new Faculty("Dr. Patel", 5002);
        var bob = new Student("Bob", 5003);

        Console.WriteLine("----");
        Desk.CheckOut(system, 1001, alice);
        Desk.CheckOut(system, "Dune", prof);
        Desk.CheckOut(system, 1002, alice);
        Desk.CheckOut(system, 1003, alice);

        Console.WriteLine("----");
        system.CheckOut(2001, bob);
        system.CheckOut(2002, bob);
        system.CheckOut(2003, bob);
        try
        {
            system.CheckOut(1001, bob); // bob already holds 3, student limit is 3
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        Console.WriteLine("----");
        system.Return(2001, 0, bob);
        system.CheckOut(1001, bob);

        Console.WriteLine("----");
        system.Return(1001, 5); // 5 days late, book fee 25 cents a day
        system.Return(1002, 0);

        Console.WriteLine("----");
        system.Show();

        Console.WriteLine("----");
        Console.WriteLine(alice.Describe());
        Console.WriteLine(prof.Describe());
        Console.WriteLine(bob.Describe());
    }
}
