using Microsoft.VisualBasic;

namespace C__Basics_Session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01
            //Book book = new Book();
            //Console.WriteLine(book.password);//error: because password is private (invisable in class Program)

            #endregion

            #region Q02
            //Book book = new Book();
            //Console.WriteLine(book.copiesInStock); //ok: because copiesInStock is internal (visable in class Program)
            #endregion

            #region Q03
            //Book book = new Book();
            //Console.WriteLine(book.Title); //ok: because Title is public (visable in class Program)
            #endregion

            #region Q04
            //Book book = new Book();
            //Console.WriteLine(book.BookGenre); //Science 

            #endregion

            #region Q05

            // Book book = new Book();
            //foreach(Genre genre in Enum.GetValues(typeof(Genre)))
            // {
            //     Console.WriteLine($"{genre} : {(int)genre}");
            // }
            #endregion

            #region Q06
            //int genreNumber = 1;
            //Console.WriteLine((Genre)genreNumber);  // NonFication        
            #endregion

            #region Q07
            //Genre genre = Genre.Fiction;
            //Console.WriteLine(genre.ToString()); // Fiction
            #endregion

            #region Q08

            //string genreText = "Science";
            //Genre genreValue = (Genre)Enum.Parse(typeof(Genre), genreText);
            //Console.WriteLine(genreValue); // Science
            //Console.WriteLine(genreValue.GetType()); // C__Basics_Session05.Genre

            #endregion

            #region Q09

            //string genreText = "Mystery";
            //if (Enum.TryParse<Genre>(genreText, out Genre genre))
            //{
            //    Console.WriteLine(genre);
            //}
            //else
            //{
            //    Console.WriteLine("Unknown genre");
            //}

            #endregion

            #region Session Task
            Member member = new Member();
            bool isParsed;
            do
            {
                Console.Write("Enter Id: ");
                isParsed = int.TryParse(Console.ReadLine(),out member.Id);
            }
            while (!isParsed);
          
            Console.WriteLine("-----------------------------------");

            Console.Write("Enter Name: ");
            member.Name = Console.ReadLine();

            Console.WriteLine("-----------------------------------");
            do
            {
                Console.Write("Enter Age: ");
                isParsed = int.TryParse(Console.ReadLine(), out member.age);
            }
            while (!isParsed);
            Console.WriteLine("-----------------------------------");
            do
            {
                Console.WriteLine("Choose Gender: \n1. Male\n2. Female");
                Console.Write("Choice: ");
                isParsed = Enum.TryParse<Gender>(Console.ReadLine(), out member.Gender);

            }
            while (!isParsed||!Enum.IsDefined<Gender>(member.Gender));

            Console.WriteLine("-----------------------------------");
            do
            {
                Console.WriteLine("Choose Membership Type: \n1. Standard\n2. Premium");
                Console.Write("Choice: ");
                isParsed = Enum.TryParse<Membership>(Console.ReadLine(), out member.membershipType);

            }
            while (!isParsed || !Enum.IsDefined<Membership>(member.membershipType));
            Console.WriteLine("-----------------------------------");

            Console.Clear();
            Console.WriteLine("====== Member Data ======");

            Console.WriteLine($"Id: {member.Id}\nName: {member.Name}\nAge: {member.age}\nGender: {member.Gender}\nMembership: {member.membershipType}"); 

            #endregion
        }
    }
}
