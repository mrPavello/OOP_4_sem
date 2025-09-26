using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace University
{
    internal class FioValidationAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            if (value == null) return false;
            string str = value.ToString();
            return str.Length >= 2 && str.Length <= 50 &&
                   Regex.IsMatch(str, @"^[А-Яа-яЁёA-Za-z\- ]+$");
        }

        public override string FormatErrorMessage(string name)
        {
            return $"Поле должно содержать 2-50 букв или дефисов";
        }
    }
}
