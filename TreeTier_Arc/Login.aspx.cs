using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace TreeTier_Arc
{
    public partial class Login : System.Web.UI.Page
    {
        BClass Objb = new BClass();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            Objb.InsertData(username, password);
            Response.Write("Succesfully Inserted");

        }
    }
}