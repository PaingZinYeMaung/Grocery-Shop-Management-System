using OnlineGroceryShop_MS.View.Admin;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace OnlineGroceryShop_MS.View.Seller
{
    public partial class Billing : System.Web.UI.Page
    {
        Models.Functions conn;
        DataTable dt = new DataTable();
        int Seller = Login.SKey;

        protected void Page_Load(object sender, EventArgs e)
        {
            conn = new Models.Functions();
            ShowProducts();

            if (!this.IsPostBack)
            {
                DataTable dt = new DataTable();
                dt.Columns.AddRange(new DataColumn[5]{
                    new DataColumn("ID"),
                    new DataColumn("Product"),
                    new DataColumn("Price"),
                    new DataColumn("Quantity"),
                    new DataColumn("Total")
                });
                ViewState["Bill"] = dt;
                this.BindGrid();
            }
        }

        private void InsertBill()
        {
            try
            {
               string Query = "INSERT INTO BillTbl VALUES('{0}','{1}',{2})";
               Query = string.Format(Query, System.DateTime.Today, Seller, Amount);
               conn.SetData(Query);
               errorMsg.Text = "Bill Successfully Inserted!";
            }
            catch (Exception ex)
            {
                errorMsg.Text = ex.Message;
            }
        }
     
        protected void BindGrid()
        {
            //  DataTable dt = new DataTable();
            BillGV.DataSource = (DataTable)ViewState["Bill"];
            BillGV.DataBind();
        }

        public static int Amount;

        //add this method
        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }
        private void ShowProducts()
        {
            string Query = "SELECT ProductId as PId, ProductName as PName, ProductCat as PCategory, ProductPrice as PPrice, ProductQty as PQuantity FROM ProductTbl";
            ProductGV.DataSource = conn.getData(Query);
            ProductGV.DataBind();
        }

        int Key = 0;
        int Stock;
        protected void ProductGV_SelectedIndexChanged(object sender, EventArgs e)
        {
            pdName.Value = ProductGV.SelectedRow.Cells[2].Text;
            pdPrice.Value = ProductGV.SelectedRow.Cells[4].Text;
            Stock = Convert.ToInt32(ProductGV.SelectedRow.Cells[5].Text);
            //errorMsg.Text = "" + Stock;

            // pdExpDate.Value = ProductGV.SelectedRow.Cells[6].Text;
            if (pdName.Value == "")
            {
                Key = 0;
            }
            else
            {
                Key = Convert.ToInt32(ProductGV.SelectedRow.Cells[1].Text);
            }
        }
        
        private void UpdateStock()
        {
            int pId = Convert.ToInt32(ProductGV.SelectedRow.Cells[1].Text);
            int newQty = Convert.ToInt32(ProductGV.SelectedRow.Cells[5].Text) - Convert.ToInt32(pdQty.Value);

            string Query = "UPDATE ProductTbl SET ProductQty = '{0}' WHERE ProductId = {1}";
            Query = string.Format(Query, newQty, pId);
            conn.SetData(Query);
            ShowProducts();
            errorMsg.Text = "Quantity Successful Updated!";
        }


        int GrdTotal = 0;
        protected void btnATB_Click(object sender, EventArgs e)
        {
            int total = Convert.ToInt32(pdQty.Value) * Convert.ToInt32(pdPrice.Value);

            DataTable dt = (DataTable)ViewState["Bill"];
            dt.Rows.Add(BillGV.Rows.Count + 1,
                pdName.Value.Trim(),
                pdPrice.Value.Trim(),
                pdQty.Value.Trim(),
                total
                );

            ViewState["Bill"] = dt;
            this.BindGrid();
            UpdateStock();

            for(int i =0; i <= BillGV.Rows.Count-1; i++)
            {
                GrdTotal = GrdTotal + Int32.Parse(BillGV.Rows[i].Cells[4].Text.ToString());
            }
            Amount = GrdTotal;
           // GrdTotal += Convert.ToInt32(pdQty.Value) * Convert.ToInt32(pdPrice.Value);
            GrdToTbl.InnerText = "MMK " + GrdTotal;
            pdName.Value = string.Empty;
            pdPrice.Value = string.Empty;
            pdQty.Value = string.Empty;
        }

        protected void btnPrintBill_Click(object sender, EventArgs e)
        {
            InsertBill();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            pdName.Value = string.Empty;
            pdPrice.Value = string.Empty;
            pdQty.Value = string.Empty;
        }
    }
}