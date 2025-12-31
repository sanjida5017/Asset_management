using System;
using System.ComponentModel.DataAnnotations;

namespace AssetManagement.Attributes
{
    public class NoFutureDateAttribute : ValidationAttribute
    {
        public NoFutureDateAttribute()
        {
            ErrorMessage = "Date cannot be in the future.";
        }

        public override bool IsValid(object? value)
        {
            if (value is DateTime dateTime)
            {
                return dateTime.Date <= DateTime.Now.Date;
            }
            return true;
        }
    }
}