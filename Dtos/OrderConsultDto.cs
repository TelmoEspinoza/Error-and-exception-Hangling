using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace sample23.Dtos
{
    public class OrderConsultDto
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }

        public int ClientId { get; set; }
        public string Client { get; set; } = string.Empty;
        
        public decimal Total { get; set; }

        public List<ItemConsultDto> Items  { get; set; } = new (); 
    }
}