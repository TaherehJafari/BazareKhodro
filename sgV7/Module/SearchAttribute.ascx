<%@ Control Language="C#" AutoEventWireup="true" CodeFile="SearchAttribute.ascx.cs" Inherits="Module_SearchAttribute" %>
<div class="LiteralDivRight" runat="server" id="divSearchAttribute">
    <asp:Repeater ID="repProductDetail" runat="server" OnItemDataBound="repProductDetail_ItemDataBound">
        <HeaderTemplate>
        </HeaderTemplate>
        <ItemTemplate>
            <div class="CategoryTypeLiteralDiv">
                <div class="product_titlesearch"><span><%#Eval("Title")%></span></div>
                <asp:HiddenField runat="server" ID="hfAttribute" Value='<%#Eval("Id")%>' />
                <asp:CheckBoxList CssClass="CategoryTypeLiteralDiv_ch" runat="server" ID="chboxValueList"></asp:CheckBoxList>
                <div class="details">
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
    <div id="divsearch" runat="server">
        <asp:Button runat="server" CssClass="divsearch" ID="btnsearch" Text="<%$Resources:Resource, Search %>"  OnClick="btnsearch_Click" CommandName="Search" />
    </div>
</div>
