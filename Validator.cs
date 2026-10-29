using System;
using System.Collections.Generic;
using System.Text;

namespace PrimeMaintenance
{
    public class Validator
    {
        private MainSystem sys;

        public Validator(MainSystem system)
        {
            this.sys = system;
        }

        public string readString(string input)
        {
            if (input == null || input.Trim().Length == 0)
            {
                return null;
            }
            else
            {
                return input.Trim();
            }
        }

        public String readStringNoEnd(string input)
        {
            if (input == null || input.TrimEnd().Length == 0)
            {
                return null;
            }
            else
            {
                return input.TrimEnd();
            }
        }

        public int readInt(object input)
        {
            int result;
            try
            {
                result = Convert.ToInt32(input);
                return result;
            }
            catch (Exception e)
            {
                return -1;
            }
        }

        public double readDouble(object input)
        {
            double result;
            try
            {
                result = Convert.ToDouble(input);
                return result;
            }
            catch (Exception e)
            {
                return -1;
            }
        }

        public decimal readDecimal(object input)
        {
            decimal result;
            try
            {
                result = Convert.ToDecimal(input);
                return result;
            }
            catch (Exception e)
            {
                return -1;
            }
        }

    }
}
