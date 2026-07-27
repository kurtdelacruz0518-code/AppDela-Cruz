using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppDela_Cruz
{
    public class InvalidGradeException : Exception
    {
        public InvalidGradeException(double grade)
            : base($"Invalid grade entered: {grade}. Grades must be between 0 and 100.")
        {
        }
    }
}
