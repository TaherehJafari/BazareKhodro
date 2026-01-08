<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Bank.aspx.cs" Inherits="Bank" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/Public/Paging/Bank.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <div class="paymentp container bank-pg fullPage">
        <div class="finall text-center col-md-12 col-sm-12 col-xs-12 noPad">
            <img src="/Themes/Public/img/tikBank.png" style="width:32px;" />
            <asp:Label ID="lblMessage" runat="server" Text=" "></asp:Label>
        </div>
        <asp:PlaceHolder ID="PlcDownload" runat="server" Visible="false">
            <asp:Panel ID="Panel2" runat="server" Direction="RightToLeft" GroupingText="<%$Resources:Resource, Download %>" CssClass="download">
                <asp:Repeater ID="rpDownload"
                    OnItemCommand="rpDownload_ItemCommand" runat="server"> 
                    <ItemTemplate>
                        <div class="download-rp" style="position: relative; min-height: 44px; padding: 5px">
                            <div style="display: inline-block; width: 80%;">
                                <%#  Eval("Title") %>
                            </div>
                            <div style="display: inline-block; width: 18%; top: 8px; text-align: left">
                                <asp:Button ID="btnDownload" runat="server" CssClass="dnlink btn btn-success" CommandName="Download" CommandArgument=' <%# Eval("FileName") %>'  Text="<%$Resources:Resource, Download %>"  />
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </asp:Panel>
        </asp:PlaceHolder>
    </div>
</asp:Content>
