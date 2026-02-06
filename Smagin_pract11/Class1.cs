using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smagin_pract11
{
    class student
    {
        public string name;
        public double rost;
        public double ves;
        public double edaced;
        public student(double sves)
        {
            ves = sves;
        }
        public void sStudent(double sves)
        {
            ves = sves;
        }
        public void SetEat(double eda)
        {
            if (eda >= 10)
            {
                rost = rost-2;
                ves  = ves+(0.5 * (eda * 1000 - 1800) / 1000);
            }
            else if (eda > 5)
            {
                rost = rost-1;
                ves = ves+(0.7 * (eda * 1000 - 1600) / 1000);
            }
            else
            {
                ves = ves+eda;
            }
        }
        public double GetEat()
        {
            return ves;
        }
    }
}
