<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Link.ascx.cs" Inherits="Module_Link" %>

<asp:Repeater ID="RpLink" runat="server" OnItemCreated="RpLink_ItemCreated">
    <ItemTemplate>
        <div class="link">
            <asp:HyperLink runat="server" ID="Url" Target="_blank">   
                <asp:Image runat="server" CssClass="img-link" AlternateText='<%#Eval("Title") %>' Visible='<%# Eval("Image").ToString() == "" ? false : true%>'    ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Links/Small/"+ Eval("Image")) %>' >
                </asp:Image>
                <span class="link-title"><%#Eval("Title")%></span>
            </asp:HyperLink>
        </div>
    </ItemTemplate>

</asp:Repeater>
