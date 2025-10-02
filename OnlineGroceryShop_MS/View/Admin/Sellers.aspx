<%@ Page Title="" Language="C#" MasterPageFile="~/View/Admin/AdminMaster.Master" AutoEventWireup="true" CodeBehind="Sellers.aspx.cs" Inherits="OnlineGroceryShop_MS.View.Admin.Sellers" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MyBody" runat="server">
     <div class="container-fluid">
     <div class="row">
         <div class="col-md-4"></div>
         <div class="col-md-8"><img src="../../Asset/Images/VF.png" style="height: 70px;"/>
             <h4 class="text-primary">Manage Sellers</h4>
         </div>
     </div>
     <div class="row">
         <div class="col-md-4">
             <h2 class="text-primary">Seller Details</h2>
                 <div class="mb-3">
                     <label for="slName" class="form-label">Seller Name</label>
                     <input type="text" class="form-control" id="slName" runat="server">         
                   </div>
                 <div class="mb-3">
                     <label for="slEmail" class="form-label">Seller Email</label>
                     <input type="email" class="form-control" id="slEmail" runat="server">         
                   </div>
                 <div class="mb-3">
                     <label for="slPassword" class="form-label">Seller Password</label>
                     <input type="text" class="form-control" id="slPassword" runat="server">         
                   </div>
             <div class="mb-3">
                 <label for="slPhone" class="form-label">Seller Phone</label>
                 <input type="text" class="form-control" id="slPhone" runat="server">         
               </div> 
             <div class="mb-3">
                 <label for="slAddress" class="form-label">Seller Address</label>
                 <input type="text" class="form-control" id="slAddress" runat="server">        
               </div> 
             <asp:Label ID="errorMsg" runat="server" Text="" class="text-info"></asp:Label><br /><br />
             <asp:Button ID="btnUpdate" runat="server" Text=" Update " class="btn btn-success" OnClick="btnUpdate_Click"/>
             <asp:Button ID="btnSave" runat="server" Text=" Save " class="btn btn-primary" OnClick="btnSave_Click"/>
             <asp:Button ID="btnDelete" runat="server" Text=" Delete " class="btn btn-danger" OnClick="btnDelete_Click"/>
         </div>

         <div class="col-md-8">
             <!-- Table Here -->
             <asp:GridView ID="SellerGV" runat="server" class="table table-hover" AutoGenerateSelectButton="True" OnSelectedIndexChanged="SellerGV_SelectedIndexChanged"></asp:GridView>
             <!-- / Table Here -->
         </div>
     </div>

 </div>
</asp:Content>
