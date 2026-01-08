<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CampaignPieChart.aspx.cs" Inherits="Admin_CampaignPieChart" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Chart ID="MembersChart" runat="server"
                Height="300px" Width="400px">
                <Titles>
                    <asp:Title ShadowOffset="3" Name="درصد عضویت به نسبت مشاهده سایت" />
                </Titles>
                <Legends>
                    <asp:Legend Alignment="Center" Docking="Bottom"
                        IsTextAutoFit="False" Name="Default"
                        LegendStyle="Row" />
                </Legends>
                <Series>
                    <asp:Series Name="Default" />
                </Series>
                <ChartAreas>
                    <asp:ChartArea Name="ChartArea1"
                        BorderWidth="0" />
                </ChartAreas>
            </asp:Chart>
        </div>
    </form>
</body>
</html>
