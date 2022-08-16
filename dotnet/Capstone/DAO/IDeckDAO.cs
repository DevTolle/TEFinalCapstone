using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Capstone.Models;

namespace Capstone.DAO
{
    public interface IDeckDAO
    {
        public Deck GetDeckById(int deckId);
        public List<Deck> GetAllDecksByCurrentUser(int userId);
        public bool createDeck(string deckName, int userID);
        public bool updateDeck(Deck updated);

    }
}
