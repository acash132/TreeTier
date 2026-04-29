using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;

namespace TreeTier_Arc
{
    public class BClass
    {
        DClass objDAL = new DClass();

        public int InsertData(string username, string password)
        {
            return objDAL.InsertData(username, password);
        }

        public DataTable GetUsers()
        {
            return objDAL.GetUsers();
        }
    }
}