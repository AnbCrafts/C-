<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="Scheme_Trip_Beneficiary_Wise_Status_Report.aspx.vb" Inherits="Scheme_Trip_Beneficiary_Wise_Status_Report" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>Scheme Trip Beneficiary Wise Status Report</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <ajaxToolkit:ToolkitScriptManager runat="Server" EnablePartialRendering="true" ID="ScriptManager1" />
    <div style="width: 100%;" align="center">
        <table align="center" style="width: 50%; margin: 0px auto; text-align: left; border-collapse: collapse;">
            <tr style="border: thin solid black;">
                <td colspan="2" style="text-align: center;" class="tlheader_1_alt">- Scheme Trip Beneficiary Wise Status Report -
                </td>
            </tr>
            <tr>
                <td colspan="2">&nbsp;
                </td>
            </tr>
            <tr>
                <td colspan="2" style="text-align: center; width: 100%; padding-left: 10px;">
                    <asp:Button ID="btnReport" CssClass="but1" runat="server" Text="Generate" Width="100px" />
                    &nbsp;&nbsp;
                    <asp:Button ID="BtnBack" CssClass="but1" runat="server" Text="Back" Width="100px" PostBackUrl="~/Home.aspx" />
                </td>
            </tr>
            <tr>
                <td colspan="2" style="text-align: left; width: 100%; padding-left: 10px;">
                    <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                        <ContentTemplate>
                            <asp:Label ID="lblValidationMessage" runat="server" ForeColor="Red" Text=""></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>