<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CampaignBenefitChart.aspx.cs" Inherits="Admin_CampaignBenefitChart" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="../Themes/Admin/Js/jquery.min.js"></script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <span style="color: #fff">سال</span>
            <asp:DropDownList ID="drpYears" AutoPostBack="True" runat="server" OnSelectedIndexChanged="drpYears_SelectedIndexChanged"></asp:DropDownList><br /><br />
            <asp:Chart ID="chBenefit" runat="server" Width="650px">
                <Series>
                    <asp:Series Name="BPrices" YValueType="Int64">
                    </asp:Series>
                </Series>
                <ChartAreas>
                    <asp:ChartArea Name="ChartArea1">
                    </asp:ChartArea>
                </ChartAreas>
            </asp:Chart>
        </div>
    </form>
</body>
</html>
