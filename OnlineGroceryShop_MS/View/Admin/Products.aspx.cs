using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace OnlineGroceryShop_MS.View.Admin
{
    public partial class Products : System.Web.UI.Page
    {
        Models.Functions conn;
        protected void Page_Load(object sender, EventArgs e)
        {
            conn = new Models.Functions();
           // getCategory();
            //ShowProducts();
            if (!IsPostBack)   // <-- PostBack တုန်းမှာ Dropdown ပြန် Bind မဖြစ်အောင်
            {
                getCategory();
                ShowProducts();
            }
        }
        
        

        private void getCategory()
        {
            string Query = "SELECT * FROM CategoryTbl";
            var dt = conn.getData(Query);

            pdCat.DataSource = dt;
            pdCat.DataTextField = "CatName";   // user ကိုပြမယ့် field
            pdCat.DataValueField = "CatId";    // database ထဲသိမ်းမယ့် field
            pdCat.DataBind();
        }
        //add this method
        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }
        private void ShowProducts()
        {
            string Query = "SELECT * FROM ProductTbl";
            ProductGV.DataSource = conn.getData(Query);
            ProductGV.DataBind();
        }
        int Key = 0;
        protected void ProductGV_SelectedIndexChanged(object sender, EventArgs e)
        {
            pdName.Value = ProductGV.SelectedRow.Cells[2].Text;
            pdCat.SelectedValue = ProductGV.SelectedRow.Cells[3].Text; //
            pdPrice.Value = ProductGV.SelectedRow.Cells[4].Text;
            pdQuantity.Value = ProductGV.SelectedRow.Cells[5].Text;
            pdExpDate.Value = ProductGV.SelectedRow.Cells[6].Text;
            if (pdName.Value == "")
            {
                Key = 0;
            }
            else
            {
                Key = Convert.ToInt32(ProductGV.SelectedRow.Cells[1].Text);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (pdName.Value == "" || pdCat.DataTextField == "" || pdPrice.Value == "" || pdQuantity.Value == "")
                {
                    errorMsg.Text = "Missing Data!";
                }
                else
                {
                    string pName = pdName.Value;
                    string pCat = pdCat.SelectedValue;
                    string pPrice = pdPrice.Value;
                    string pQty = pdQuantity.Value;
                    string pExpDate = pdExpDate.Value;

                    string Query = "INSERT INTO ProductTbl VALUES('{0}','{1}',{2},{3},'{4}')";
                    Query = string.Format(Query, pName, pCat, pPrice, pQty, pExpDate);
                    conn.SetData(Query);
                    ShowProducts();
                    errorMsg.Text = "Product Successful Added!";
                }
            }
            catch (Exception ex)
            {
                errorMsg.Text = ex.Message;
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (pdName.Value == "" || pdCat.DataTextField == "" || pdPrice.Value == "" || pdQuantity.Value == "")
                {
                    errorMsg.Text = "Missing Data!";
                }
                else
                {
                    int pId = Convert.ToInt32(ProductGV.SelectedRow.Cells[1].Text);
                    string pName = pdName.Value;
                    string pCat = pdCat.SelectedValue;
                    string pPrice = pdPrice.Value;
                    string pQty = pdQuantity.Value;
                    string pExpDate = pdExpDate.Value;

                    string Query = "UPDATE ProductTbl SET ProductName = '{0}', ProductCat = '{1}', ProductPrice = '{2}', ProductQty = '{3}', ProductExpDate = '{4}' WHERE ProductId = '{5}'";
                    Query = string.Format(Query, pName, pCat, pPrice, pQty, pExpDate, pId);
                    conn.SetData(Query);
                    ShowProducts();
                    errorMsg.Text = "Product Successful Updated!";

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
                if (pdName.Value == "")
                {
                    errorMsg.Text = "Missing Data!";
                }
                else
                {
                    int pId = Convert.ToInt32(ProductGV.SelectedRow.Cells[1].Text);
                    //string pName = pdName.Value;

                    string Query = "DELETE FROM ProductTbl WHERE ProductId= '{0}'";
                    Query = string.Format(Query, pId);
                    conn.SetData(Query);
                    ShowProducts();
                    errorMsg.Text = "Product Successful Deleted!";
                }
            }
            catch (Exception ex)
            {
                errorMsg.Text = ex.Message;
            }
        }
    }
}