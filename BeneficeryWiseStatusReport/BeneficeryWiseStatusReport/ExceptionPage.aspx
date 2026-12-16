<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="ExceptionPage.aspx.vb" Inherits="ExceptionPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <title>ERROR</title>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <table style="width: 100%;">
        <tr>
            <td style="width: 90%; font-size: 18px; font-weight: bold; color: #61399d; text-decoration: underline;
                vertical-align: middle;">
                OOPs !! An Exception has occurred!
                <br />
                <asp:Image ID="Image1" runat="server" ImageUrl="~/images/err.jpeg" />
            </td>
        </tr>
    </table>
    <hr />
    <table style="width: 100%;">
        <tr>
            <td style="color:#7f0037; padding-left:10px;">Exception Details :</td>
        </tr>
        <tr>
            <td style="padding-left:10px;">
                <asp:Label ID="lblErr" runat="server" Text="Error Details..."></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="text-align:center;">
                <asp:Button ID="btnBack" runat="server" Text="Back to Home Page" ForeColor="#ffffff" BackColor="#7f0037" Font-Bold="true"  />
            </td>
        </tr>
    </table>
    
</asp:Content>

