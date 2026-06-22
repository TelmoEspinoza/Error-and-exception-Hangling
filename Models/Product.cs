using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace sample23.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        [Required, MinLength(5,ErrorMessage ="Producto description should ne longer than 5 characters."), MaxLength(100, ErrorMessage ="Product description shoul be less than 100 characteres.")]
        public required string Description { get; set; }
        public int stock { get; set; }
        [Column (TypeName ="decimal")]
        public decimal price { get; set; }
    }
}