namespace LibrarySystem
{
    public abstract class LibraryItem
    {
        public string Title;
        public int CatalogNumber;
        public bool IsCheckedOut = false;
        private int _daysOverdue;
        private int _loanDays;

        public int DaysOverdue
        {
            get { return _daysOverdue; }
            set
            {
                if (value < 0)
                {
                    _daysOverdue = 0;
                }
                else if (value > 365)
                {
                    _daysOverdue = 365;
                }
                else
                {
                    _daysOverdue = value;
                }
            }
        }

        public LibraryItem(string title, int catalogNumber, int loanDays)
        {
            Title = string.IsNullOrWhiteSpace(title) ? "Untitled" : title;
            CatalogNumber = catalogNumber;
            _loanDays = loanDays < 1 ? 7 : loanDays;
        }

        public abstract decimal GetLateFeePerDay();

        public virtual void Checkout()
        {
            IsCheckedOut = true;
            Console.WriteLine($"Checked out \"{Title}\" for {_loanDays} days.");
        }

        public virtual void Return()
        {
            IsCheckedOut = false;
            Console.WriteLine($"Returned \"{Title}\", late fee ${GetLateFeePerDay() * DaysOverdue:0.00}");
            DaysOverdue = 0;
        }

        public virtual string Describe()
        {
            string loan = IsCheckedOut ? "OUT" : "IN";
            return $"[{loan}] {Title} (#{CatalogNumber})";
        }
    }
}
