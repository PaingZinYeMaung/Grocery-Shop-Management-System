<%@ Page Title="" Language="C#" MasterPageFile="~/View/Seller/SellerMaster.Master" AutoEventWireup="true" CodeBehind="Billing.aspx.cs" Inherits="OnlineGroceryShop_MS.View.Seller.Billing" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function PrintPanel() {
            var PGrid = document.getElementById('<%=BillGV.ClientID %>');
            PGrid.border = 0;
            var Pwin = window.open('', 'PrintGrid', 'left=100,top=100,width=1024, height=768,toolbar=0,scrollbars=1, status=0, resizable=1');
            Pwin.document.write(PGrid.outerHTML);
            Pwin.document.close();
            Pwin.focus();
            Pwin.print();
            Pwin.close();
            __doPostBack('<%= btnPrintBill.UniqueID %>', '');
           // return true;
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MyBody" runat="server">
    <div class="container-fluid">
        <div class="row">
            <div class="col-md-5">
                <div class="row">
                    <div class="col"><br />
                        <div class="mb-3">
                            <label for="pdName" class="form-label">Product Name</label>
                            <input type="text" class="form-control" id="pdName" runat="server" required="required">         
                          </div>

                            <div class="mb-3">
                            <label for="pdPrice" class="form-label">Product Price</label>
                            <input type="text" class="form-control" id="pdPrice" runat="server" required="required">         
                          </div>

                            <div class="mb-3">
                            <label for="pdQty" class="form-label">Product Quantity</label>
                            <input type="text" class="form-control" id="pdQty" runat="server" required="required">         
                          </div>
                    </div>
                    <div class="col">
                        <img src="../../Asset/Images/cdy.png" style="height: 100px;"/><br /><br /><br />
                        <asp:Label ID="errorMsg" runat="server" Text="" class="text-info"></asp:Label><br /><br />
                        <asp:Button ID="btnATB" runat="server" Text=" Add To Bill " class="btn btn-warning text-light" OnClick="btnATB_Click"/>
                        <asp:Button ID="btnReset" runat="server" Text=" Reset " class="btn btn-danger" OnClick="btnReset_Click"/>
                    </div>
                </div>

                <div class="row">
                    <div class="col">
                        <asp:GridView ID="ProductGV" runat="server" class="table table-hover" AutoGenerateSelectButton="True" OnSelectedIndexChanged="ProductGV_SelectedIndexChanged"></asp:GridView>
                    </div>
                </div>
            </div>

            <div class="col-md-7">
                <div class="row">
                    <div class="col-3"></div>
                    <div class="col">
                         <h2 class="text-warning pl-2">Client Billing</h2>
                    </div>
                </div>
                <div class="row">
                    <asp:GridView ID="BillGV" runat="server" class="table"></asp:GridView>
                </div>
                <div class="row">
                      <div class="col"></div>
                      <div class="col"><h3 class="text-info" id="GrdToTbl" runat="server"></h3></div>
                      <div class="col d-grid">
                        <asp:Button ID="btnPrintBill" runat="server" Text="Print Bill" cssClass="btn btn-warning text-white btn-block" OnClientClick="PrintPanel()" OnClick="btnPrintBill_Click"  />
                      </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
