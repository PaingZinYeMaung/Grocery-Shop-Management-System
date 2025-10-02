<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="OnlineGroceryShop_MS.View.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login</title>
    <link rel="stylesheet" href="../Asset/Lib/Bootstrap/css/bootstrap.min.css"/>
</head>
<body>
   
 <form id="form1" runat="server">
     <div>
     </div>
    <div class="container-fluid">
        <div class="row mb-5"></div>
        <div class="row" style="height: 150px;">
          <h1 style="text-align: center;" class="text-gradient">Grocery Shop Management System</h1>
        </div>
        <div class="row">
            <div class="col-md-2"></div>
            <div class="col-md-4 shadow-lg">
                <img src="../Asset/Images/Gs.png" class="img-fluid"/>
            </div>
            <div class="col-md-4 shadow-lg">
                <h3 class="text-primary">Sign In to Your Account</h3>
              
                    <div class="mb-3">
                        <label for="Email" class="form-label">Email Address</label>
                        <input type="email" class="form-control rounded-pill" id="Email" runat="server" required="required"/>         
                      </div>
                      <div class="mb-3">
                        <label for="Password" class="form-label">Password</label>
                        <input type="password" class="form-control rounded-pill" id="Password" runat="server" required="required"/>
                      </div>
                      <div class="mb-3 form-group">
                        <input type="radio" class="form-check-input" id="sellerRadio" name="role" runat="server"/>
                        <label class="form-check-label" for="sellerRadio">Seller</label>
                        <input type="radio" class="form-check-input" id="adminRadio" checked="true" name="role" runat="server"/>                  
                        <label class="form-check-label" for="adminRadio">Admin</label>
                      </div>
                    <div class="mb-3 d-grid ">
                        <asp:Label ID="infoMsg" runat="server" Text="" class="text-danger"></asp:Label><br />
                      <asp:Button ID="btnLogin" runat="server" Text=" Login " class="btn btn-primary btn-block" OnClick="btnLogin_Click"/>
                     <!-- <button type="submit" class="btn btn-primary btn-block">Login</button>  -->                   
                    </div>       
            </div>
        </div>
    </div>
   </form>
</body>
</html>
