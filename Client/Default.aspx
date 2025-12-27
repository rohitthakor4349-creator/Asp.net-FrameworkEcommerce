<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="Client_Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style>
        .btn {
            background-color: maroon;
            padding: 10px 20px;
            color: #fff;
            display: inline-block;
            margin-bottom: 20px;
            margin: 10px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>

        <asp:DataList ID="DataList1" OnItemCommand="DataList1_ItemCommand" runat="server">
            <ItemTemplate>
                <asp:LinkButton CommandArgument="" Text="lnkbtn1" runat="server" />
            </ItemTemplate>
        </asp:DataList>
    </div>
    </form>
</body>
</html>
