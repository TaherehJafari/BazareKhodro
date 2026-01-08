<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="CreativeHouseList.aspx.cs" Inherits="CreativeHouseList" %>

<%@ Register Src="~/Module/Concert_ListHall.ascx" TagPrefix="uc1" TagName="Concert_ListHall" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="Hall-pg container fullPage">
        <div class="col-md-12 col-sm-12 col-xs-12  ListHall"> 
            <uc1:Concert_ListHall runat="server" id="Concert_ListHall" HallType="8" />
            </div>
        </div>
</asp:Content>

