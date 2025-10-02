<%@ Page Title="" Language="C#" MasterPageFile="~/View/Admin/AdminMaster.Master" AutoEventWireup="true" CodeBehind="Categories.aspx.cs" Inherits="OnlineGroceryShop_MS.View.Admin.Categories" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MyBody" runat="server">
    <div class="container-fluid">
    <div class="row">
        <div class="col-md-4">
           
        </div>
        <div class="col-md-8"><img src="../../Asset/Images/VF.png" style="height: 80px;"/>
            <h4 class="text-primary">Manage Categories</h4>
        </div>
    </div>


    <div class="row">
        <div class="col-md-4">
            <h2 class="text-primary">Category Details</h2>
                <div class="mb-3">
                    <label for="cgName" class="form-label">Category Name</label>
                    <input type="text" class="form-control" id="cName" runat="server">         
                  </div>
                <div class="mb-3">
                    <label for="cgRemarks" class="form-label">Category Remarks</label>
                    <input type="text" class="form-control" id="cRemarks" runat="server">         
                 </div>
            <br /><br /><br />
             <asp:Label ID="errorMsg" runat="server" Text="" class="text-info"></asp:Label><br /><br />
            <asp:Button ID="btnUpdate" runat="server" Text=" Update " class="btn btn-success" OnClick="btnUpdate_Click"/>
            <asp:Button ID="btnSave" runat="server" Text=" Save " class="btn btn-primary" OnClick="btnSave_Click"/>
            <asp:Button ID="btnDelete" runat="server" Text=" Delete " class="btn btn-danger" OnClick="btnDelete_Click"/>
        </div>

        <div class="col-md-8">
            <!-- Table Here -->
            <asp:GridView ID="CatGV" runat="server" AutoGenerateSelectButton="True" class="table table-hover" OnSelectedIndexChanged="CatGV_SelectedIndexChanged"></asp:GridView>
            <!-- /Table Here -->
        </div>
    </div>

</div>
</asp:Content>
