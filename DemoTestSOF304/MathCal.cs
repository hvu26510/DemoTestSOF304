using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace DemoTestSOF304
{
    public class MathCal
    {
        public int SumOddNumber(int n)
        {
            int sum = 0;
            if (n< 1) return 0;
            for(int i = 1;i<=n; i += 2)
            {
                sum += i;
            }
            return sum;
        }
    
    }
}
