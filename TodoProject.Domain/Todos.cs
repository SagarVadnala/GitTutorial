using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoProject.Domain
{
    public class Todos
    {
        public int TodoId { get; set; }
     
        public string TodoName { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedDate { get; set; }

    }
}
