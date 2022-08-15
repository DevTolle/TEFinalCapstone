using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Capstone.Models;

namespace Capstone.DAO
{
    public interface ICardDAO
    {
        public Card GetCardById(int cardId);
        public List<Card> GetCardsByDeck(int deckId);
        public List<Card> GetAllCardsForUser(int userID);
        public bool CreateCard(Card data);
        public Card UpdateCard(Card data, int id);
        public bool DeleteCard(int cardId);
    }
}
