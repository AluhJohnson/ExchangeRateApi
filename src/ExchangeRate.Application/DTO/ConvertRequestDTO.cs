using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exchangeate.Application.DTO
{
    public class ConvertRequestDTO
    {
        public string BaseCurrency { get; set; }
        public decimal Amount { get; set; }
    }
}
