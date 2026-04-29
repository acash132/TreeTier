using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TreeTier_Arc
{
    public class BClass
    {
        public int InsertData(string username, string password)
        {
            DClass objd = new DClass();
            int result = objd.InsertData(username, password);
            return result;
        }

    }
}
