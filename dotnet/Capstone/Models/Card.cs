using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Capstone.Models
{
    public class Card
    {
        public string Question { get; set; }
        public string Answer { get; set; }
        public int DeckID { get; set; }
        public int UserID { get; set; }
        public bool isFlipped { get; set; } 
        public int CardId { get; set; }
        public string Keywords { get; set; }
    }
}
