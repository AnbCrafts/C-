<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Scheme_Trip_Beneficiary_Wise_Status_Report.aspx.vb" Inherits="JobTaskProject.GenerateSheet" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Scheme Trip Beneficiary Wise Status Report</title>
    <style type="text/css">
        body {
            padding: 20px 0 0 0;
            margin: 0px;
            background-color: #F5F1EA;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            font-size: 12px;
            font-weight: bold;
        }

        .tlheader_1_alt {
            padding: 5px;
            border: thin solid #000000;
            font-weight: bold;
            background-color: #FFFFFF;
            font-size: 12pt;
            color: #CC0000;
            text-align: center;
        }

        .but1 {
            background: #6bf748;
            background-image: -webkit-linear-gradient(top, #6bf748, #21610c);
            background-image: -moz-linear-gradient(top, #6bf748, #21610c);
            background-image: -ms-linear-gradient(top, #6bf748, #21610c);
            background-image: -o-linear-gradient(top, #6bf748, #21610c);
            background-image: linear-gradient(to bottom, #6bf748, #21610c);
            -webkit-border-radius: 15px;
            -moz-border-radius: 15px;
            border-radius: 15px;
            font-family: Arial;
            color: #fff;
            font-size: 10pt;
            font-weight: bold;
            padding: 5px 0px 5px 0px;
            border: solid #1f628d 2px;
            text-decoration: none;
            cursor: pointer;
        }

        .but1:hover {
            background: #21610c;
            background-image: -webkit-linear-gradient(top, #21610c, #6bf748);
            background-image: -moz-linear-gradient(top, #21610c, #6bf748);
            background-image: -ms-linear-gradient(top, #21610c, #6bf748);
            background-image: -o-linear-gradient(top, #21610c, #6bf748);
            background-image: linear-gradient(to bottom, #21610c, #6bf748);
            text-decoration: none;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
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
                        <asp:Button ID="btnGenerate" CssClass="but1" runat="server" Text="Generate" Width="100px" OnClick="btnGenerate_Click" />
                        &nbsp;&nbsp;
                        <asp:Button ID="BtnBack" CssClass="but1" runat="server" Text="Back" Width="100px" OnClientClick="if (window.history.length > 1) { window.history.back(); } else { window.location.href = 'Default.aspx'; } return false;" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2" style="text-align: left; width: 100%; padding-left: 10px;">
                        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" Text=""></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>