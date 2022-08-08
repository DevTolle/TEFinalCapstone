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
    }
}
