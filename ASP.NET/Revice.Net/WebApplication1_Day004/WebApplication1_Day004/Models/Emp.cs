using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1_Day004.Models
{
    [Table("Emp")]
    public class Emp
    {
        // [Column("No", TypeName="int")]
        [Key] // for PRimary key and identity without this project will not wotk.
        public int no { get; set; } 
        public string name { get; set; }    
        public string address { get; set; }
    }
}
