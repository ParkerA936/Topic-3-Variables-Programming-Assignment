namespace Topic_3_Variables_Programming_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Console.WriteLine();
            //Parker
            //Part 1
            string  courseName;
            int roomNuber;
            double price;

            courseName = "Computer Science";
            roomNuber = 29;
            price = 2.99;

            Console.WriteLine("This is room #" + roomNuber + ".");
            Console.WriteLine();
            Console.WriteLine("The price is $" + price + ".");
            Console.WriteLine();
            Console.WriteLine("I am learning a bit about " + courseName + "!");
            Console.WriteLine();

            //Part 2 
            string fullName;
            int graduationYear;

            fullName = "Parker Arnett";
            graduationYear = 2027;

            Console.WriteLine("My name is " +fullName + " and I'll graduate in " + graduationYear + ".");
            Console.WriteLine();
            //Part 3

            const double Pi = 3.14159;
            double radius;

            radius = 10.0;
            double area;
            area= Pi * radius * radius;

            Console.WriteLine("The area of a circle is " +area+  "."  );
            Console.WriteLine();

            //Part 4
            // Mr.Aldworth room is 20ft wide, 25ft long, and 10ft tall what is the volume of the room.

            int width;
            int length;
            int height;

            width = 20;
            length = 25;
            height = 10;

            int volume;

            volume = width * length * height;

            Console.WriteLine("The volume of Mr.Aldworth's classroom is " +volume+ "ft.");



        }
    }
}
