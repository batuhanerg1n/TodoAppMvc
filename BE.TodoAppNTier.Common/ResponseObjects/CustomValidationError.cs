using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.TodoAppNTier.Common.ResponseObjects
{
    public class CustomValidationError
    {
        public string ErrorMesage { get; set; }
        public string PropertyName { get; set; }
    }
}
