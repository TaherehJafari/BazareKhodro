<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="Voteresults.aspx.cs" Inherits="Voteresults" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">
  <div class="menu_cont" style="background-color:white">
    <div align="center" class="chart">
     <asp:Chart ID="Chart1" runat="server"  >
            <Series  >
                <asp:Series Name="Series1" XValueMember="Name"    YValueMembers="Count"   ></asp:Series>
            </Series>
            <ChartAreas>
                <asp:ChartArea  Name="ChartArea1">
                    <AxisX Title="<%$Resources:Resource, Survey %>"></AxisX>
                    <AxisY Title="<%$Resources:Resource, NumberofVotes %>"></AxisY>

                </asp:ChartArea>
            </ChartAreas>
        </asp:Chart>
     </div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
</asp:Content>
<%--<asp:content id="Content4" contentplaceholderid="ContentPlaceHolder3" runat="Server">
<div class="menu_cont" style="background-color:white">
    <div align="center" class="chart">
     <asp:Chart ID="Chart1Holder3" runat="server"  >
            <Series  >
                <asp:Series Name="Series1" XValueMember="Name"    YValueMembers="Count"   ></asp:Series>
            </Series>
            <ChartAreas>
                <asp:ChartArea  Name="ChartArea1">
                    <AxisX Title="<%$Resources:Resource, Survey %>"></AxisX>
                    <AxisY Title="<%$Resources:Resource, NumberofVotes %>"></AxisY>

                </asp:ChartArea>
            </ChartAreas>
        </asp:Chart>
     </div>
    </div>
</asp:content>--%>
