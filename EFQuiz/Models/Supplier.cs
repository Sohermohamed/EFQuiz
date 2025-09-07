using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFQuiz.Models
{
   public class Supplier
    {
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string SupplierAddress { get; set; }
        public ICollection<TapeDVD> CopiesId { get; set; }= new HashSet<TapeDVD>();
    }
}
