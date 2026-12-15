namespace LibrarySystem
{
    public abstract class Member
    {
        public string Name;
        public int CardNumber;
        private int _itemsHeld;

        // abstract because each patron type gets a different limit
        public abstract int BorrowLimit { get; }

        public Member(string name, int cardNumber)
        {
            Name = string.IsNullOrWhiteSpace(name) ? "Unnamed Patron" : name;
            CardNumber = cardNumber;
            _itemsHeld = 0;
        }

        public int ItemsHeld
        {
            get { return _itemsHeld; }
            set
            {
                if (value < 0)
                {
                    _itemsHeld = 0;
                }
                else
                {
                    _itemsHeld = value;
                }
            }
        }

        public virtual string Describe()
        {
            return $"{Name} (card #{CardNumber}) holds {ItemsHeld}/{BorrowLimit}";
        }
    }

    public class Student : Member
    {
        public Student(string name, int cardNumber)
            : base(name, cardNumber)
        {
            Console.WriteLine($"New student member: {Name}");
        }

        public override int BorrowLimit
        {
            get { return 3; }
        }
    }

    public class Faculty : Member
    {
        public Faculty(string name, int cardNumber)
            : base(name, cardNumber)
        {
            Console.WriteLine($"New faculty member: {Name}");
        }

        public override int BorrowLimit
        {
            get { return 10; }
        }
    }
}
