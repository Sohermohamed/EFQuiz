using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFQuiz.Models
{
   public class Movie
    {
        public int MovieId { get; set; }
        public string Title { get; set; }
        public int Rating { get; set; }
        public ICollection<TapeDVD> Copies { get; set; } = new HashSet<TapeDVD>();

    }
}
