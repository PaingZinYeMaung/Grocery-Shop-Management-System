using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OnlineGroceryShop_MS.View.Admin
{
    public partial class Sellers : System.Web.UI.Page
    {
        Models.Functions conn;
        protected void Page_Load(object sender, EventArgs e)
        {
            conn = new Models.Functions();
            ShowSellers();
        }
        //add this method
        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }
        private void ShowSellers()
        {
            string Query = "SELECT * FROM SellerTbl";
            SellerGV.DataSource = conn.getData(Query);
            SellerGV.DataBind();
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (slName.Value == "" || slEmail.Value == "" || slPassword.Value == "" || slPhone.Value == "" || slAddress.Value == "")
                {
                    errorMsg.Text = "Missing Data!";
                }
                else
                {
                    string sName = slName.Value;
                    string sEmail = slEmail.Value;
                    string sPassword = slPassword.Value;
                    string sPhone = slPhone.Value;
                    string sAddress = slAddress.Value;

                    string Query = "INSERT INTO SellerTbl VALUES('{0}','{1}','{2}','{3}','{4}' )";
                    Query = string.Format(Query, sName, sEmail, sPassword, sPhone, sAddress);
                    conn.SetData(Query);
                    ShowSellers();
                    errorMsg.Text = "Seller Successful Added!";
                }

            }catch(Exception ex)
            {
                errorMsg.Text = ex.Message;
            }
        }

        int Key = 0;
        protected void SellerGV_SelectedIndexChanged(object sender, EventArgs e)
        {
            slName.Value = SellerGV.SelectedRow.Cells[2].Text;
            slEmail.Value = SellerGV.SelectedRow.Cells[3].Text;
            slPassword.Value = SellerGV.SelectedRow.Cells[4].Text;
            slPhone.Value = SellerGV.SelectedRow.Cells[5].Text;
            slAddress.Value = SellerGV.SelectedRow.Cells[6].Text;
            if(slName.Value == "")
            {
                Key = 0;
            }
            else
            {
                Key = Convert.ToInt32(SellerGV.SelectedRow.Cells[1].Text);
            }


        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (slName.Value == "" || slEmail.Value == "" || slPassword.Value == "" || slPhone.Value == "" || slAddress.Value == "")
                {
                    errorMsg.Text = "Missing Data!";
                }
                else
                {
                    int sId = Convert.ToInt32(SellerGV.SelectedRow.Cells[1].Text);
                    string sName = slName.Value;
                    string sEmail = slEmail.Value;
                    string sPassword = slPassword.Value;
                    string sPhone = slPhone.Value;
                    string sAddress = slAddress.Value;

                    string Query = "UPDATE SellerTbl SET SellerName = '{0}', SellerEmail = '{1}', SellerPassword = '{2}', SellerPhone = '{3}', SellerAddress = '{4}' WHERE SellerId = '{5}'";
                    Query = string.Format(Query, sName, sEmail, sPassword, sPhone, sAddress, sId);
                    conn.SetData(Query);
                    ShowSellers();
                    errorMsg.Text = "Seller Successful Updated!";
           
                }

            }
            catch (Exception ex)
            {
                errorMsg.Text = ex.Message;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (slPassword.Value == "")
                {
                    errorMsg.Text = "Missing Data!";
                }
                else
                {
                    int sId = Convert.ToInt32(SellerGV.SelectedRow.Cells[1].Text);
                    string sName = slName.Value;
                   

                    string Query = "DELETE FROM SellerTbl WHERE SellerId= '{0}'";
                    Query = string.Format(Query, sId);
                    conn.SetData(Query);
                    ShowSellers();
                    errorMsg.Text = "Seller Successful Deleted!";

                }

            }
            catch (Exception ex)
            {
                errorMsg.Text = ex.Message;
            }
        }
    }
}