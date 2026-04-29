using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


using System.Data;

namespace TreeTier_Arc
{
    public partial class Login : System.Web.UI.Page
    {
        BClass objBLL = new BClass();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadGrid();
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            objBLL.InsertData(txtUsername.Text, txtPassword.Text);
            txtUsername.Text = "";
            txtPassword.Text = "";
            LoadGrid(); // Refresh grid after insert
        }

        private void LoadGrid()
        {
            DataTable dt = objBLL.GetUsers();
            gvUsers.DataSource = dt;
            gvUsers.DataBind();
        }
    }
}