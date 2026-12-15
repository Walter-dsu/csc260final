namespace LibrarySystem
{
    public class CheckoutSystem
    {
        public int ShelfCapacity = 5;
        public int TitlesOnShelf = 0;
        private Dictionary<int, LibraryItem> _catalog = new Dictionary<int, LibraryItem>();

        public CheckoutSystem(int shelfCapacity)
        {
            ShelfCapacity = shelfCapacity;
        }

        public bool Add(LibraryItem item)
        {
            if (TitlesOnShelf >= ShelfCapacity)
            {
                throw new Exception($"Shelf is full ({ShelfCapacity}), cannot add {item.Title}.");
            }

            if (_catalog.ContainsKey(item.CatalogNumber))
            {
                throw new Exception($"Catalog #{item.CatalogNumber} already exists.");
            }

            _catalog[item.CatalogNumber] = item;
            TitlesOnShelf++;
            Console.WriteLine($"Added {item.Title}, {_titlesOnShelf()}/{ShelfCapacity} on shelf.");
            return true;
        }

        public bool CheckOut(int catalogNumber, Member member)
        {
            if (!_catalog.ContainsKey(catalogNumber))
            {
                Console.WriteLine($"No catalog #{catalogNumber} on file.");
                return false;
            }

            LibraryItem item = _catalog[catalogNumber];
            if (item.IsCheckedOut)
            {
                Console.WriteLine($"{item.Title} is already checked out.");
                return false;
            }

            if (member.ItemsHeld >= member.BorrowLimit)
            {
                throw new Exception($"{member.Name} hit their borrow limit of {member.BorrowLimit}.");
            }

            item.Checkout();
            member.ItemsHeld++;
            return true;
        }

        public void Return(int catalogNumber, int daysLate, Member member)
        {
            Return(catalogNumber, daysLate);
            if (member.ItemsHeld > 0)
            {
                member.ItemsHeld--;
            }
        }

        public void Return(int catalogNumber, int daysLate)
        {
            if (!_catalog.ContainsKey(catalogNumber))
            {
                Console.WriteLine($"No catalog #{catalogNumber} on file.");
                return;
            }

            LibraryItem item = _catalog[catalogNumber];
            item.DaysOverdue = daysLate;
            item.Return();
        }

        public List<LibraryItem> GetCatalog()
        {
            return _catalog.Values.ToList();
        }

        public void Show()
        {
            Console.WriteLine($"---- Catalog ({TitlesOnShelf}/{ShelfCapacity}) ----");
            foreach (LibraryItem item in _catalog.Values)
            {
                Console.WriteLine(" * " + item.Describe());
            }
        }

        private int _titlesOnShelf()
        {
            return _catalog.Count;
        }
    }
}
