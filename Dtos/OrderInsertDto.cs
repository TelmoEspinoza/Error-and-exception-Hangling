using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace sample23.Dtos
{
    public class OrderInsertDto
    {
        public int ClientId { get; set; }
        public List<ItemInsertDto> Items { get; set; }= new List<ItemInsertDto>();
    }
}