using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Medical_Store_
{
    public static class OTP_generator
    {
        public static  string OTPgenerate()
        {
            String values = "123456789";
            string OTP = "";
            int index;
            Random random = new Random();
            for(int i = 0; i < values.Length-1; i++) 
            { 
                index = random.Next(0,values.Length-1);
                OTP += values[index];
            }
            return OTP;
        }
    }
}
