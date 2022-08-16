using Capstone.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Capstone.DAO
{
    public class DeckDAO : IDeckDAO
    {
        private readonly string connStr = "Server=.\\SQLEXPRESS;Database=final_capstone;Trusted_Connection=True;";
        private string getDeckCmd = "SELECT d.deck_name, d.deck_id, d.user_id FROM deck d WHERE d.deck_id = @id";
        private readonly string getDecksByUser = "SELECT d.deck_name, d.deck_id, d.user_id FROM deck d WHERE d.user_id = @id;";
        private readonly string insertDeckValue = "INSERT INTO deck(deck_name, user_id) VALUES (@deck, @id)";
        private readonly string updateDeckCmd = "UPDATE deck SET deck_name = @name WHERE deck_id = @id";
        public Deck GetDeckById(int id)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                Deck result = new Deck();
                SqlCommand cmd = new SqlCommand(getDeckCmd, conn);
                cmd.Parameters.AddWithValue("id", id);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    result.DeckID = Convert.ToInt32(reader["deck_id"]);
                    result.DeckName = Convert.ToString(reader["deck_name"]);
                    result.UserID = Convert.ToInt32(reader["user_id"]);
                    break;
                }
                return result;
            }
        }

        public List<Deck> GetAllDecksByCurrentUser(int userId)
        {
            List<Deck> decks = new List<Deck>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(getDecksByUser, conn);
                cmd.Parameters.AddWithValue("id", userId);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Deck result = new Deck();
                    result.DeckID = Convert.ToInt32(reader["deck_id"]);
                    result.DeckName = Convert.ToString(reader["deck_name"]);
                    result.UserID = Convert.ToInt32(reader["user_id"]);
                    decks.Add(result);

                }
                return decks;
            }
        }


        public bool createDeck(string deckName, int userID)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(insertDeckValue, conn);
                cmd.Parameters.AddWithValue("id", userID);
                cmd.Parameters.AddWithValue("@deck", deckName);

                int scalar = cmd.ExecuteNonQuery();

                if (scalar > 0)
                {
                    return true;
                }
            }
            return false;
        }

        public bool updateDeck(Deck updated)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(updateDeckCmd, conn);
                cmd.Parameters.AddWithValue("@id", updated.DeckID);
                cmd.Parameters.AddWithValue("@name", updated.DeckName);
                int rowsAffected = cmd.ExecuteNonQuery();
                if(rowsAffected > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
    }
}
