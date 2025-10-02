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
    public partial class Categories : System.Web.UI.Page
    {
        Models.Functions conn;
        protected void Page_Load(object sender, EventArgs e)
        {
            conn = new Models.Functions();
            ShowCategory();
        }

        //add this method
        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }
        private void ShowCategory()
        {
            string Query = "SELECT * FROM CategoryTbl";
            CatGV.DataSource = conn.getData(Query);
            CatGV.DataBind();
        }
        int Key = 0;
        protected void CatGV_SelectedIndexChanged(object sender, EventArgs e)
        {
            cName.Value = CatGV.SelectedRow.Cells[2].Text;
            cRemarks.Value = CatGV.SelectedRow.Cells[3].Text;
            if (cName.Value == "")
            {
                Key = 0;
            }
            else
            {
                Key = Convert.ToInt32(CatGV.SelectedRow.Cells[1].Text);
            }

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (cName.Value == "" || cRemarks.Value == "")
                {
                    errorMsg.Text = "Missing Data!";
                }
                else
                {
                   // int cgId = Convert.ToInt32(CatGV.SelectedRow.Cells[1].Text);
                    string cgName = cName.Value;
                    string cgDes = cRemarks.Value;


                    string Query = "INSERT INTO CategoryTbl VALUES('{0}','{1}')";
                    Query = string.Format(Query, cgName, cgDes);
                    conn.SetData(Query);
                    ShowCategory();
                    errorMsg.Text = "Category Successful Added!";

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
                if (cName.Value == "" || cRemarks.Value == "")
                {
                    errorMsg.Text = "Missing Data!";
                }
                else
                {
                    int cId = Convert.ToInt32(CatGV.SelectedRow.Cells[1].Text);
                    string cgName = cName.Value;
                    string cgDes = cRemarks.Value;
         
                    string Query = "UPDATE CategoryTbl SET CatName = '{0}', CatDescription = '{1}' WHERE CatId = '{2}'";
                    Query = string.Format(Query, cgName, cgDes, cId);
                    conn.SetData(Query);
                    ShowCategory();
                    errorMsg.Text = "Category Successful Updated!";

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
                if (cName.Value == "")
                {
                    errorMsg.Text = "Missing Data!";
                }
                else
                {
                    int cId = Convert.ToInt32(CatGV.SelectedRow.Cells[1].Text);
                    string sName = cName.Value;

                    string Query = "DELETE FROM CategoryTbl WHERE CatId= '{0}'";
                    Query = string.Format(Query, cId);
                    conn.SetData(Query);
                    ShowCategory();
                    errorMsg.Text = "Category Successful Deleted!";
                }
            }
            catch (Exception ex)
            {
                errorMsg.Text = ex.Message;
            }
        }
    }
}