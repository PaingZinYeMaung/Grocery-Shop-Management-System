using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OnlineGroceryShop_MS.View
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            conn = new Models.Functions();
        }
        public static string SEmail = "";
        public static int SKey;
        //add this method
        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        Models.Functions conn;
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (adminRadio.Checked)
            {
                if(Email.Value == "admin@gmail.com" && Password.Value == "ADMIN")
                {
                    Response.Redirect("Admin/Sellers.aspx");
                }
                else
                {
                    infoMsg.Text = "Invalid Admin!";
                }
            }
            else
            {
                string Query = "SELECT SellerId, SellerName, SellerEmail, SellerPassword FROM SellerTbl WHERE SellerEmail = '{0}' AND SellerPassword = '{1}' ";
                Query = string.Format(Query, Email.Value, Password.Value);
                DataTable dt = conn.getData(Query);
                if(dt.Rows.Count == 0)
                {
                    infoMsg.Text = "Invalid User!";
                }
                else
                {
                    SEmail = Email.Value;
                    SKey = Convert.ToInt32(dt.Rows[0][0].ToString());
                    Response.Redirect("Seller/Billing.aspx");
                }
            }
        }
    }
}