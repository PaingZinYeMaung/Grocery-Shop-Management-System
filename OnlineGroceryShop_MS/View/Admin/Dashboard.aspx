<%@ Page Title="" Language="C#" MasterPageFile="~/View/Admin/AdminMaster.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="OnlineGroceryShop_MS.View.Admin.Dashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MyBody" runat="server">
    <div class="container-fluid"><br />
        <div class="row" style="height: 80px;">
           <!-- <div class="col-md-3"></div>
            <div class="col-md-8">
                <div class="row">
                    <div class="col-1"><img src="../../Asset/Images/Db.png" class="rounded bg-secondary" style="height: 50px; align-items: center;"/></div>
                    <div class="col-8"><h2 class="text-primary">Grocery Shop Dashboard</h2></div>
                </div>
            </div>
            <div class="col-md-1"></div> -->
        </div>
        <div class="row">
            <div class="col-1"></div>
            <div class="col-10">
                <div class="row">
                    <div class="col-md-3 bg-warning rounded">
                        <div class="row">
                            <div class="col-md-2"><img src="../../Asset/Images/es.png" style="height: 30px; width: 30px;"/></div>
                            <div class="col-md-10">
                                <h3 class="text-white">Products</h3>
                                <h2 class="text-white" runat="server" id="pdNum">Num</h2>
                            </div>
                        </div>                        
                    </div>
                    <div class="col-md-1 bg-light">
   
                     </div>
                    <div class="col-md-3 bg-info rounded">
                       <div class="row">
                            <div class="col-md-2"><img src="../../Asset/Images/catAmount.png" style="height: 30px; width: 30px;"/></div>
                            <div class="col-md-10">
                                <h3 class="text-white">Categories</h3>
                                <h2 class="text-white" runat="server" id="catNum">Num</h2>
                            </div>
                        </div> 
                    </div>
                    <div class="col-md-1 bg-light">
   
                     </div>
                    <div class="col-md-3 bg-danger rounded">
                       <div class="row">
                        <div class="col-md-2"><img src="../../Asset/Images/fin.png" style="height: 30px; width: 30px;"/></div>
                        <div class="col-md-10">
                            <h3 class="text-white">Finance</h3>
                            <h2 class="text-white" runat="server" id="finance">Num</h2>
                        </div>
                    </div> 
                    </div>
                    <div class="col-md-1">
   
                    </div>
                </div>
            </div>
            <div class="col-1"></div>           
        </div>

        <div class="row mb-5 mt-5"></div>

        <div class="row">
            <div class="col-1"></div>
            <div class="col-10">
               <div class="row">
                     <div class="col">
                           <div class="mb-2" style="width: 250px;">                   
                               <asp:DropDownList ID="cbSeller" runat="server" class="form-control" OnSelectedIndexChanged="cbSeller_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList>
                             </div>
                     </div>
                     <div class="col">
                         <div class="mb-2" style="width: 250px;">                   
                            <asp:DropDownList ID="pdPerCat" runat="server" class="form-control" AutoPostBack="True" OnSelectedIndexChanged="pdPerCat_SelectedIndexChanged"></asp:DropDownList>
                          </div>
                     </div>
                     <div class="col"></div>
                 </div>
                <div class="row">
                    <div class="col-md-3 bg-danger rounded">
                        <div class="row">
                            <div class="col-md-2"><img src="../../Asset/Images/totalPrice.png" style="height: 30px; width: 30px;"/></div>
                            <div class="col-md-10">
                                
                                <h3 class="text-white">Total Sells</h3>
                                <h1 class="text-white" runat="server" id="totalSell">Num</h1>
                            </div>
                        </div>                        
                    </div>
                    <div class="col-md-1 bg-light">
   
                     </div>
                    <div class="col-md-3 bg-info rounded">
                       <div class="row">
                            <div class="col-md-2"><img src="../../Asset/Images/div_lg.png" style="height: 30px; width: 30px;"/></div>
                            <div class="col-md-10">
                                <h5 class="text-white">Categories Amount</h5>
                                <h1 class="text-white" runat="server" id="catAmount">Num</h1>
                            </div>
                        </div> 
                    </div>
                    <div class="col-md-1 bg-light">
   
                     </div>
                    <div class="col-md-3 bg-warning rounded">
                       <div class="row">
                        <div class="col-md-2"><img src="../../Asset/Images/clerk.png" style="height: 35px; width: 35px;"/></div>
                        <div class="col-md-10">
                            <h3 class="text-white">Sellers</h3>
                            <h1 class="text-white" runat="server" id="sellersNum">Num</h1>
                        </div>
                    </div> 
                    </div>
                    <div class="col-md-1">
   
                    </div>
                </div>
            </div>
            <div class="col-1"></div>           
        </div>

        <div class="row">
            <div class="col-4"></div>
            <div class="col-4">
                <img src="../../Asset/Images/Gs.png" style="height: 250px;"/>
            </div>
            <div class="col-4"></div>
        </div>

    </div>
</asp:Content>
