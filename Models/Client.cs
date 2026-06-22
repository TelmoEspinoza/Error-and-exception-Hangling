using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace sample23.Models
{
    public class Client
    {
        [Key]
        public int Id { get; set; }
        [Required, MinLength(5,ErrorMessage ="Fulname should ne longer than 5 characters."), MaxLength(100, ErrorMessage ="Fullname should be less than 100 characteres.")]
        public required string Fullname { get; set; }   
    }
}