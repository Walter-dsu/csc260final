namespace LibrarySystem
{
    public class Book : LibraryItem
    {
        public string Author;

        public Book(string title, int catalogNumber, string author)
            : base(title, catalogNumber, 21)
        {
            Author = string.IsNullOrWhiteSpace(author) ? "Unknown" : author;
            Console.WriteLine($"New book: {Describe()}");
        }

        // books cost 25 cents a day
        public override decimal GetLateFeePerDay()
        {
            return 0.25m;
        }

        public override string Describe()
        {
            return base.Describe() + $" Book by {Author}.";
        }
    }

    public class Audiobook : LibraryItem
    {
        public string Narrator;

        public Audiobook(string title, int catalogNumber, string narrator)
            : base(title, catalogNumber, 14)
        {
            Narrator = string.IsNullOrWhiteSpace(narrator) ? "Unknown" : narrator;
            Console.WriteLine($"New audiobook: {Describe()}");
        }

        // audiobooks cost 50 cents a day
        public override decimal GetLateFeePerDay()
        {
            return 0.50m;
        }

        public override string Describe()
        {
            return base.Describe() + $" Audiobook read by {Narrator}.";
        }
    }
}
