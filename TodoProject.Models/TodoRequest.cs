using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoProject.Models
{

    public class TodoRequest
    {
        public string TodoName { get; set; } = default!;

        public bool IsCompleted { get; set; } = false;  // setting default value as false
    }
}
