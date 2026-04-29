using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;


namespace TreeTier_Arc
{
    public class DClass
    {
        string connString = "Server=DESKTOP-B1PDELG;Initial Catalog=UsersDB;Trusted_Connection=true";

        public int InsertData(string username, string password)
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                string query = "INSERT INTO UsersData1 (Username, Password) VALUES (@Username, @Password)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);

                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetUsers()
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                string query = "SELECT Username, Password FROM UsersData1";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
