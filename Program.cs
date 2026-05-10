namespace Assignment_4._1
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Data.phoneBook.Add("John Smith", new Person() { FirstName = "John", LastName = "Smith", MobilePhone = 8675309, Address = "1542 Demolish Lane"});
            Data.phoneBook.Add("Jane Smith", new Person() { FirstName = "Jane", LastName = "Smith", MobilePhone = 8675310, Address = "1542 Demolish Lane" });
            Application.Run(new Form1());
        }
    }
}