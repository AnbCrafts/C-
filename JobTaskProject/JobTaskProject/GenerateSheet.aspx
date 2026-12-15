<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="GenerateSheet.aspx.vb" Inherits="JobTaskProject.GenerateSheet" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Scheme Trip Beneficiary Wise Status Report</title>
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <style>
        body {
            min-height: 100vh;
            margin: 0;
            background: linear-gradient(135deg, #f3f6fb 0%, #e4ebf5 100%);
            font-family: "Segoe UI", Tahoma, Geneva, Verdana, sans-serif;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 24px;
        }

        .report-card {
            width: 100%;
            max-width: 540px;
            background: #ffffff;
            border-radius: 12px;
            box-shadow: 0 12px 30px rgba(15, 35, 66, 0.10);
            border: 1px solid #e2e8f0;
            overflow: hidden;
        }

        .report-card-header {
            background: linear-gradient(135deg, #1d4ed8 0%, #1e40af 100%);
            color: #ffffff;
            padding: 20px 24px;
        }

        .report-card-header h3 {
            margin: 0;
            font-size: 1.2rem;
            font-weight: 600;
            letter-spacing: 0.2px;
        }

        .report-card-header p {
            margin: 6px 0 0;
            font-size: 0.875rem;
            color: rgba(255, 255, 255, 0.85);
        }

        .report-card-body {
            padding: 24px;
        }

        .btn-generate {
            background-color: #16a34a;
            border: none;
            color: #ffffff;
            font-weight: 600;
            padding: 10px 22px;
            border-radius: 8px;
            font-size: 0.95rem;
            cursor: pointer;
            transition: background-color 0.2s ease, transform 0.1s ease, box-shadow 0.2s ease;
            box-shadow: 0 4px 12px rgba(22, 163, 74, 0.25);
        }

        .btn-generate:hover {
            background-color: #15803d;
        }

        .btn-generate:active {
            transform: translateY(1px);
        }

        .status-msg {
            display: block;
            margin-top: 16px;
            font-size: 0.9rem;
            font-weight: 500;
            color: #dc2626;
        }

        .status-msg:not(:empty) {
            background-color: #fef2f2;
            border: 1px solid #fecaca;
            border-radius: 6px;
            padding: 10px 12px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server" class="w-100 d-flex justify-content-center">
        <div class="report-card">
            <div class="report-card-header">
                <h3>Scheme Trip Beneficiary Wise Status Report</h3>
                <p>Export the latest beneficiary-wise report as an Excel (.xls) file.</p>
            </div>
            <div class="report-card-body">
                <asp:Button ID="btnGenerate" runat="server" Text="Generate Excel" CssClass="btn-generate" OnClick="btnGenerate_Click" />
                <asp:Label ID="lblMessage" runat="server" CssClass="status-msg"></asp:Label>
            </div>
        </div>
    </form>
</body>
</html>