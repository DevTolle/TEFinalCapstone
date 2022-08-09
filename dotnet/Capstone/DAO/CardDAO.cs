using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Capstone.Models;
using System.Data.SqlClient;

namespace Capstone.DAO
{
    public class CardDAO : ICardDAO
    {
        private readonly string connStr = "Server=.\\SQLEXPRESS;Database=final_capstone;Trusted_Connection=True;";
        private string getCardCmd = "SELECT c.question, c.answer, c.deck_id FROM card c WHERE c.card_id = @id";
        private string getAllCardsForUser = "select d.deck_id, c.question, c.answer FROM card c INNER JOIN deck d ON d.deck_id = c.deck_id WHERE d.user_id = @id";
        public List<Card> GetCardByDeck(int deckId)
        {
            throw new NotImplementedException();
        }

        public Card GetCardById(int cardId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                Card result = new Card();
                SqlCommand cmd = new SqlCommand(getCardCmd, conn);
                cmd.Parameters.AddWithValue("@id", cardId);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    result.Question = Convert.ToString(reader["question"]);
                    result.Answer = Convert.ToString(reader["answer"]);
                    result.DeckID = Convert.ToInt32(reader["deck_id"]);
                    break;
                }
                return result;
            }
        }

        public List<Card> GetAllCardsForUser(int userID)
        {
            List<Card> cards = new List<Card>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(getAllCardsForUser, conn);
                cmd.Parameters.AddWithValue("@id", userID);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Card result = new Card();
                    result.Question = Convert.ToString(reader["question"]);
                    result.Answer = Convert.ToString(reader["answer"]);
                    result.DeckID = Convert.ToInt32(reader["deck_id"]);
                    result.UserID = userID;
                    cards.Add(result);
                }
                return cards;
            }
        }
    }
}
