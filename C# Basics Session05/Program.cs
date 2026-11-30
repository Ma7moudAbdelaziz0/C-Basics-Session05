namespace C__Basics_Session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01
            Book book = new Book();
            Console.WriteLine(book.password);//error: because password is private (invisable in class Program)

            #endregion
        }
    }
}
