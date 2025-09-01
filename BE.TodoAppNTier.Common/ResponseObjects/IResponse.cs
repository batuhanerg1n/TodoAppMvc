using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.TodoAppNTier.Common.ResponseObjects
{
    public interface IResponse
    {
        ResponseType ResponseType { get; set; }
        string Message { get; set; }
    }
}
