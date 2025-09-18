<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ADO.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <style>
        table tr td{
            border :1px solid black;
            background-color:aquamarine;
        }
        body{
            background-color:aliceblue;
        }
    </style>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table align="center">
                <tr>
                    <td>
                        <asp:Label ID="lblUsername" runat="server" Text="Username"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtUsername" runat="server" ></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvun" runat="server" ForeColor="Red" ErrorMessage="Please enter Username" ControlToValidate="txtUsername"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td><asp:Label ID="lblPassword" runat="server" Text="Password"></asp:Label></td>
                    <td><asp:TextBox ID="txtpass" runat="server" ></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvpwd" runat="server" ForeColor="Red" ErrorMessage="PLease enter Password" ControlToValidate="txtpass"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click" />
                    </td>
                    <td><asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" /></td>
                </tr>
                <tr>
                    <td></td>
                    <td><asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" /></td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblduser" runat="server"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lbldpwd" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
            <table align="center">
                <tr>
                    <td>
                        <asp:GridView ID="grdData" runat="server" PageSize="5" AllowPaging="true" PagerSettings-Mode="NextPrevious" OnPageIndexChanging="grdData_PageIndexChanging" ></asp:GridView>
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
