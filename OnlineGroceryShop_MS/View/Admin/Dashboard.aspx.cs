using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OnlineGroceryShop_MS.View.Admin
{
    public partial class Dashboard : System.Web.UI.Page
    {
        Models.Functions conn;
        protected void Page_Load(object sender, EventArgs e)
        {
            conn = new Models.Functions();
            
            if (!IsPostBack)   // <-- PostBack တုန်းမှာ Dropdown ပြန် Bind မဖြစ်အောင်
            {
                getProducts();
                getCategories();
                getSumSell();
                getSellersNum();
                getSeller();
                getSumSellBySeller();
                getCategoriesAmount();
            }

        }

        
        private void getSeller()
        {
            string Query = "SELECT SellerId, SellerName FROM SellerTbl";
            cbSeller.DataSource = conn.getData(Query);
            cbSeller.DataTextField = "SellerName";
            cbSeller.DataValueField = "SellerId";
            cbSeller.DataBind();
           // cbSeller.Items.Insert(0, new ListItem("-- Select Seller --", "0"));
        }

        private void getCategoriesAmount()
        {
            string Query = "SELECT * FROM CategoryTbl";
            var dt = conn.getData(Query);

            pdPerCat.DataSource = dt;
            pdPerCat.DataTextField = "CatName";   // user ကိုပြမယ့် field
            pdPerCat.DataValueField = "CatId";    // database ထဲသိမ်းမယ့် field
            pdPerCat.DataBind();
        }
        private void getProducts()
        {   
            string Query = "SELECT Count(*) FROM ProductTbl";
            pdNum.InnerText = conn.getData(Query).Rows[0][0].ToString();
            // pdCat.DataValueField = conn.getData(Query).Columns["CatId"].ToString();
            // pdNum.DataSource = conn.getData(Query);
            pdNum.DataBind();
        }

        private void getCategories()
        {
            string Query = "SELECT Count(*) FROM CategoryTbl";
            catNum.InnerText = conn.getData(Query).Rows[0][0].ToString();
            catNum.DataBind();
        }

        private void getSumSell()
        {
            string Query = "SELECT Sum(Amount) FROM BillTbl";
            finance.InnerText = "MMK " + conn.getData(Query).Rows[0][0].ToString();
            finance.DataBind();
        }

        private void getSellersNum()
        {
            string Query = "SELECT Count(*) FROM SellerTbl";
            sellersNum.InnerText = conn.getData(Query).Rows[0][0].ToString();
            sellersNum.DataBind();
        }

        //string sellerId = cbSeller.DataValueField;
        
        private void getSumSellBySeller()
        {
            if (cbSeller.SelectedValue != "0")
            {
                string Query = "SELECT ISNULL(SUM(Amount),0) FROM BillTbl WHERE Seller = " + cbSeller.SelectedValue;
                totalSell.InnerText = "MMK " + conn.getData(Query).Rows[0][0].ToString();
            }
            else
            {
                totalSell.InnerText = "Please select a seller";
            }
        }

        protected void cbSeller_SelectedIndexChanged(object sender, EventArgs e)
        {
            getSumSellBySeller();
        }

        
        private void getProductPerCategory()
        {
            string Query = "SELECT Count(*) FROM ProductTbl WHERE ProductCat = " + pdPerCat.SelectedValue;
            catAmount.InnerText = conn.getData(Query).Rows[0][0].ToString();
        }
        protected void pdPerCat_SelectedIndexChanged(object sender, EventArgs e)
        {
            getProductPerCategory();
        }
    }
}