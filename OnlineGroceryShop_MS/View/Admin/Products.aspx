
<%@ Page Title="" Language="C#" MasterPageFile="~/View/Admin/AdminMaster.Master" AutoEventWireup="true" CodeBehind="Products.aspx.cs" Inherits="OnlineGroceryShop_MS.View.Admin.Products" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MyBody" runat="server">
    <div class="container-fluid">
        <div class="row">
            <div class="col-md-4"></div>
            <div class="col-md-8"><img src="../../Asset/Images/VF.png" style="height: 80px;"/>
                <h4 class="text-primary">Manage Products</h4>
            </div>
        </div>
        <div class="row">
            <div class="col-md-4">
                <h2 class="text-primary">Product Details</h2>
                    <div class="mb-3">
                        <label for="pdName" class="form-label">Product Name</label>
                        <input type="text" class="form-control" id="pdName" runat="server">         
                      </div>
                    <div class="mb-3">
                        <label for="pdCategory" class="form-label">Product Category</label>
                        <!-- 
                        <input type="text" class="form-control" id="pdCategory" runat="server">         
                            -->
                        <asp:DropDownList ID="pdCat" runat="server" class="form-control"></asp:DropDownList>
                      </div>
                    <div class="mb-3">
                        <label for="pdPrice" class="form-label">Product Price</label>
                        <input type="text" class="form-control" id="pdPrice" runat="server">         
                      </div>
                <div class="mb-3">
                    <label for="pdQuantity" class="form-label">Product Quantity</label>
                    <input type="text" class="form-control" id="pdQuantity" runat="server">         
                  </div> 
                <div class="mb-3">
                    <label for="pdExpDate" class="form-label">Expiration Date</label>
                    <input type="date" class="form-control" id="pdExpDate" runat="server">        
                  </div> 
                <asp:Label ID="errorMsg" runat="server" Text="" class="text-info"></asp:Label><br />
                <asp:Button ID="btnUpdate" runat="server" Text=" Update " class="btn btn-success" OnClick="btnUpdate_Click"/>
                <asp:Button ID="btnSave" runat="server" Text=" Save " class="btn btn-primary" OnClick="btnSave_Click"/>
                <asp:Button ID="btnDelete" runat="server" Text=" Delete " class="btn btn-danger" OnClick="btnDelete_Click"/>
            </div>

            <div class="col-md-8">
                <!-- Table Here -->
                <asp:GridView ID="ProductGV" runat="server" AutoGenerateSelectButton="True" class="table table-hover" OnSelectedIndexChanged="ProductGV_SelectedIndexChanged">
                </asp:GridView>
            </div>
        </div>

    </div>
</asp:Content>
