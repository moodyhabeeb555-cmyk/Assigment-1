namespace Assigment_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" == First Assignment - Mawada Ahmed ==");

            // Question 1

            //#region MyObject-book

            //Book book = new Book(); // Create a book object

            //book.Title = "Computer Science"; // Assigning a book title

            //book.Pages = 1000; // Assigning a book pages

            //Console.WriteLine($"Book title = {book.Title} \nBook pages = {book.Pages}"); // print an object information

            //#endregion

            //***************************

            // Question 2

            //#region BookToString()
            //Book book = new Book() { Title = "Computer Science", Pages = 1000 }; // Create an object book

            //Console.WriteLine(book.ToString()); // Calling tostring of the object book

            //#endregion

            //***************************


            //#region Equals()

            //Book book = new Book() { Title = "Computer Science", Pages = 1000 }; // Create a book object


            //// Calling Equals of the object book comparing the book with itself

            //Console.WriteLine(book.Equals(book)); // Print the result of Equals() == True

            //#endregion

            //***************************

            //#region GetHashCode()

            //Book book = new Book() { Title = "Computer Science", Pages = 1000 }; // Create a book object

            ////Calling GetHashCode of the object book

            //Console.WriteLine(book.GetHashCode()); // Print the Hash code

            //#endregion

            //***************************

            //#region GetType()

            //Book book = new Book() { Title = "Computer Science", Pages = 1000 }; // Create a book object

            ////Calling GetType of the object book

            //Console.WriteLine(book.GetType()); // Print the correct Type of the book

            //#endregion

            //***************************

            // Question 3

            //#region Error Type

            //int pages = "464"; // Error type => compiler-time error : invaild code 
            //// because we declear the int type without a double quotes

            //#endregion

            //***************************

            // Question 4

            //#region Dividing by zero
            //try
            //{
            //    int x = 10; // variable x

            //    int y = 0; // variable y

            //    int z = x / y; // try to divide by Zero
            //}
            //catch (DivideByZeroException ex)
            //{
            //    Console.WriteLine($"caught excaption : {ex.Message}"); // Printing the default excaption message
            //    Console.WriteLine("Cannot divide by Zero");  // Printing the message cannot divide by Zero
            //}

            //finally
            //{
            //    // finally always runs writing Done message
            //    Console.WriteLine("Done"); // printing Done message
            //}

            //#endregion

            //***************************

            // Question 5

            //#region Implicit Casting

            //// Smaller type => Bigger type => no data will be loss

            //int pages = 300; // int variable

            //double pagesAsDouble = pages; // int => double (happens implicitly)

            //Console.WriteLine(pagesAsDouble); // printing the pages value

            //Console.WriteLine(pagesAsDouble.GetType()); // printing the type value

            //#endregion

            //***************************

            // Question 6

            //#region Explcicit casting

            //// Bigger type => Smaller type, possible data loss, need cast

            //double price = 49.99; // variable price

            //int priceAsInt = (int)price; // double => int (Data loss)

            //Console.WriteLine(priceAsInt); // printing the price value after losting  some data (49 only)

            //Console.WriteLine(priceAsInt.GetType()); // printing the type value

            //#endregion

            //***************************

            // Question 7

            //#region Convert Class using ToInt()

            //string pagesText = "464"; // string variable

            //int pagesInt = Convert.ToInt32(pagesText); // Convert it into an Interger variable

            //Console.WriteLine(pagesInt.GetType()); // Print the Type of the variable

            //#endregion

            //***************************

            // Question 8 not with us

            //***************************

            // Question 9

            //#region Convert Class using ToString()

            //int pages = 464; // int variable

            //string pagesString = Convert.ToString(pages); // Convert it into a String variable

            //Console.WriteLine(pagesString); // Print the correct Type of the variable

            //Console.WriteLine(pagesString.GetType()); // Print the correct Type of the variable

            //#endregion

            //***************************

            // ****** All Done ******

        }

    }
}
