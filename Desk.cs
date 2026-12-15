namespace LibrarySystem
{
    public class Desk
    {
        public static void CheckOut(CheckoutSystem system, int catalogNumber, Member member)
        {
            try
            {
                system.CheckOut(catalogNumber, member);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public static void CheckOut(CheckoutSystem system, string title, Member member)
        {
            LibraryItem found = null;
            foreach (LibraryItem item in system.GetCatalog())
            {
                if (item.Title.ToLower() == title.ToLower())
                {
                    found = item;
                    break;
                }
            }

            if (found == null)
            {
                Console.WriteLine($"No title called {title}.");
                return;
            }

            try
            {
                system.CheckOut(found.CatalogNumber, member);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
