using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;

namespace COMP003A.LectureActivity4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int tasknumber = 1;
            // This loop displays a completion message for tasks 1 through 5
            while (tasknumber <= 5)
            {
                Console.WriteLine("Task" + tasknumber + "completed");
                tasknumber++;
            }
            Console.WriteLine();
            int attempt = 1;
            do
            {
                Console.WriteLine("Attempt" + attempt);
                attempt++;
            }
            while (attempt <= 3);
            Console.WriteLine();
            // This loop displays steps 1 through 4.
            for (int i =1; i <= 4; i++)
            {
                Console.WriteLine("Step" + i);
            }
            Console.WriteLine();
            int number = 0;
            while (number <= 6)
            {
                number++;
                // continue is used to skip displaying the value when number equals 4.
                if (number == 4)
                {
                    continue;
                }
                // break is used to exit the loop when number equals 6.
                if (number == 6)
                {
                    break;
                }
                Console.WriteLine(number);
            }
            
            /*
             * The for loop was easy for me to understand because all the information is in one place.
             * 
             * 
             * The while loop with break and continue was were i had to be more careful because the flow of execution based on conditions in the loop.
             * 
             * 
             * 
             * The comments help me understand my loops becuase they explain why certain were made in the code.
             */
        }
    }
}
