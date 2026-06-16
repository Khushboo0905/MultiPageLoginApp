<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="MultiPageLoginApp.Home" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <h2>Home Page</h2>
Welcome:
<asp:Label ID="lblUser" runat="server">
</asp:Label>
<br /><br />
<asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="Profile.aspx">
Profile </asp:HyperLink>
<br /><br />
<asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl="Dashboard.aspx">
Dashboard
</asp:HyperLink>
<br /><br />
<asp:Button ID="btnLogout" runat="server" Text="Logout" OnClick="btnLogout_Click"/>
         </form>
</body>
</html>
