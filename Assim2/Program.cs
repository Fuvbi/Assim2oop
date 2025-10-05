using System.Globalization;

namespace Assim2
{


   





    internal class Program
    {
        #region Q_2

        public static Point Getpoint()
        {
            double x;
            double y;

            Console.Write("Enter X  coordinate: ");
            while (!double.TryParse(Console.ReadLine(), out x))
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
                Console.Write("Enter X coordinate: ");
            }

            Console.Write("Enter Y coordinate: ");
            while (!double.TryParse(Console.ReadLine(), out y))
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
                Console.Write("Enter Y coordinate: ");
            }

            return new Point(x, y);
        }


        #endregion




        static void Main(string[] args)
        {

            #region Q_1
            //Person[] people = new Person[3];
            //people[0] = new Person(20,"Ahmed");
            //people[1] = new Person(25, "Mohamed");
            //people[2] = new Person(30, "Aly");

            //for (int i = 0; i < people.Length; i++) {

            //    Console.WriteLine(people[i].ToString());
            //}


            #endregion

            #region Q_2

            //Point p1 = Getpoint();
            //Point P2 = Getpoint();

            //double Ruslet =p1.CalculateDistanceTo(P2);
            //Console.WriteLine($"The distance between the points is: {Ruslet}");






            #endregion

            #region Q_3

            //Person2[] person2s = new Person2[3];
            //for (int i = 0; i < person2s.Length; i++)
            //{
            //    Console.WriteLine($"Enter details for person #{i + 1}");

            //    Console.Write("Enter Name: ");
            //    string? name = Console.ReadLine();

            //    Console.Write("Enter Age: ");
            //     int.TryParse(Console.ReadLine(),out int age);

            //    person2s[i] = new Person2( name,age);

            //}
            //Person2 old =person2s[0];
            //for (int i = 0; i < person2s.Length; i++)
            //{
            //    if(old.Age < person2s[i].Age)
            //    {
            //        old = person2s[i];
            //    }
            //}
            //Console.WriteLine($"// Oldest Person \\\\");
            //Console.WriteLine($"Name: {old.Name}");
            //Console.WriteLine($"Age: {old.Age}");
            #endregion

            #region Q_4

            //Rectangle rect = new Rectangle();
            //rect.Width = 10.5;
            //rect.Height = 5.0;
            //rect.DisplayInfo();



            #endregion




        }
    }
}
