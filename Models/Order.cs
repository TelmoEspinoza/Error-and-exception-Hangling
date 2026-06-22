using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace sample23.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }

        public int ClientId { get; set; }
        public Client? Client { get; set; }
        [Column(TypeName ="decimal(12,2)")]
        public decimal Total { get; set; }

        public List<Item> Items  { get; set; } = new List<Item>();
    }
}