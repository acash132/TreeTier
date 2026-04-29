using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TreeTier_Arc
{
    public class DClass
    {
        public int InsertData(string username, string password)
        {
            // Implement the logic to insert data into the database
            // Return 1 for success, 0 for failure
            int i = 0;
            
           SqlConnection con = new SqlConnection("Server=DESKTOP-B1PDELG;Initial Catalog=UsersDB;Trusted_Connection=true");
            con.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO UsersData1 (Username, Password) VALUES (@Username, @Password)", con);
                        cmd.Parameters.AddWithValue("@Username", username);
                                    cmd.Parameters.AddWithValue("@Password", password);
            
             cmd.ExecuteNonQuery();
            con.Close();


            return i; // Placeholder return value
        }
    }
}
