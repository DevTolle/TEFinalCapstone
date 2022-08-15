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
        private string getCardCmd = "SELECT c.question, c.answer, c.deck_id, c.keywords FROM card c WHERE c.card_id = @id";
        private string getAllCardsForUser = "SELECT d.deck_id, c.question, c.answer FROM card c INNER JOIN deck d ON d.deck_id = c.deck_id WHERE d.user_id = @id";
        private string getCardsByDeck = "SELECT c.question, c.answer, c.card_id FROM card c WHERE c.deck_id = @id";
        private string createCardCmd = "INSERT INTO card (question, answer, deck_id, keywords) VALUES (@question, @answer, @id, @keywords)";
        private string updateCardCmd = "UPDATE card SET question = @question, answer = @answer, keywords = @keywords WHERE card_id = @id";
        private string deleteCardCmd = "DELETE FROM card WHERE card_id = @id";
        public List<Card> GetCardsByDeck(int deckId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                List<Card> results = new List<Card>();
                SqlCommand cmd = new SqlCommand(getCardsByDeck, conn);
                cmd.Parameters.AddWithValue("id", deckId);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Card card = new Card();
                    card.DeckID = deckId;
                    card.Question = Convert.ToString(reader["question"]);
                    card.Answer = Convert.ToString(reader["answer"]);
                    card.CardId = Convert.ToInt32(reader["card_id"]);
                    results.Add(card);
                }
                return results;
            }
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
                    result.Keywords = Convert.ToString(reader["keywords"]);     ////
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
        public bool CreateCard(Card data)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(createCardCmd, conn);
                cmd.Parameters.AddWithValue("@question", data.Question);
                cmd.Parameters.AddWithValue("@answer", data.Answer);
                cmd.Parameters.AddWithValue("@id", data.DeckID);
                cmd.Parameters.AddWithValue("@keywords", data.Keywords);
                int created = cmd.ExecuteNonQuery();
                if (created > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        public Card UpdateCard(Card data, int id)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(updateCardCmd, conn);
                cmd.Parameters.AddWithValue("@question", data.Question);
                cmd.Parameters.AddWithValue("@answer", data.Answer);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@keywords", data.Keywords);
                int changed = cmd.ExecuteNonQuery();
                if (changed > 0)
                {
                    return data;
                }
                else
                {
                    return new Card();
                }
            }
        }
        public bool DeleteCard(int cardId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(deleteCardCmd, conn);
                cmd.Parameters.AddWithValue("@id", cardId);
                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    return true;


                }
                return false;
            }
        }
    }
}
