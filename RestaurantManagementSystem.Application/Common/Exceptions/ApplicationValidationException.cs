using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementSystem.Application.Common.Exceptions
{
    public class ApplicationValidationException : Exception
    {
        public ApplicationValidationException(Dictionary<string, string[]> errors)
            : base("One or more validation errors occurred.")
        {
            Errors = errors;
        }

        public Dictionary<string, string[]> Errors { get; }
    }
}
