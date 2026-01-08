<%@ Control Language="C#" AutoEventWireup="true" CodeFile="SpecialNews100.ascx.cs" Inherits="Module_SpecialNews100" %>

<%--ماژول اخبار برای سایت دیزاین سپاهان گستر است--%>
<asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
    <ItemTemplate>
        <div class="middle col-md-3">
            <asp:HyperLink runat="server" ID="Url">
                <div class="middle_titleP">
                    <div class="middle_title_img">
                        <asp:Image ID="Image1" runat="server" ImageUrl='<%#"~/Upload/News/Large/"+ Eval("Image") %>' CssClass="news-web" AlternateText='<%#Eval("Title")%> '></asp:Image>
                    </div>
                    <div class="middle_title_text">
                        <h4 class="title"><%#Eval("Title")%> </h4>
                    </div>
                    <div class="middle_title_sum">
                        <span class="title-sum"><%#Eval("Summary")%> </span>
                    </div>
                </div>
            </asp:HyperLink>
        </div>
    </ItemTemplate>
</asp:Repeater>
