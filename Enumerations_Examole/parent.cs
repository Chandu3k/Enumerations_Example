using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enumerations_Examole
{
    enum Days
    {
        Sunday,
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday
    };
    internal class parent
    {
     
        public void Display()
        {
            int WeekStart = Convert.ToInt32(Days.Monday);
            Console.WriteLine("The value of Monday is: " + WeekStart);
            int WeekEnd = Convert.ToInt32(Days.Sunday);
            Console.WriteLine("The value of Sunday is: " + WeekEnd);

            string day1 = Convert.ToString(Days.Monday);
            Console.WriteLine("The value of Monday is: " + day1);

            string day2 = Convert.ToString(Days.Tuesday);
            Console.WriteLine("The value of Tuesday is: " + day2);
        }

    }
}
