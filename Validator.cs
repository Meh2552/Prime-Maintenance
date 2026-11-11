using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace PrimeMaintenance
{
    public class Validator
    {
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

        public bool validateCharacters(string input)
        {
            String pattern = @"^[a-zA-Z0-9-_.]+$";
            return Regex.IsMatch(input, pattern);
        }

        public bool validateCharacters(string input, string pattern)
        {
            return Regex.IsMatch(input, pattern);
        }
    }
}
