using BE.TodoAppNTier.Dtos.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.TodoAppNTier.Dtos.WorkDtos
{
    public class WorkUpdateDto :IDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Id is Reguired")]
        public int Id { get; set; }
        [Required(ErrorMessage = " Definition reguireddir")]

        public string Definition { get; set; }
        public bool IsCompleted { get; set; }
    }
}
