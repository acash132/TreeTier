<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="TreeTier_Arc.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login Management</title>
    <link href="Styles.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h2>User Registration</h2>
            <div class="form-group">
                <asp:Label ID="lblUsername" runat="server" Text="Username"></asp:Label>
                <asp:TextBox ID="txtUsername" runat="server" placeholder="Enter username"></asp:TextBox>
            </div>
            <div class="form-group">
                <asp:Label ID="lblPassword" runat="server" Text="Password"></asp:Label>
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" placeholder="Enter password"></asp:TextBox>
            </div>
            <asp:Button ID="btnLogin" runat="server" Text="Submit Data" CssClass="btn-submit" OnClick="btnLogin_Click" />

            <div class="grid-container">
                <h3>Registered Users</h3>
                <asp:GridView ID="gvUsers" runat="server" CssClass="myGrid" AutoGenerateColumns="False">
                    <Columns>
                        <asp:BoundField DataField="Username" HeaderText="User Name" />
                        <asp:BoundField DataField="Password" HeaderText="Password" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </form>
</body>
</html>
