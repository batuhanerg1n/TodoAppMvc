using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.TodoApp.NTier.Entities.Domains
{
    public class Work : BaseEntitiy
    {
        
        public string Definition { get; set; }
        public bool IsCompleted { get; set; }
    }
}
