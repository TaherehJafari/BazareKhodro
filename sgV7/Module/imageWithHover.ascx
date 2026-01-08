<%@ Control Language="C#" AutoEventWireup="true" CodeFile="imageWithHover.ascx.cs" Inherits="Module_imageWithHover" %>

<asp:Repeater ID="rpImage" runat="server">
    <ItemTemplate>
        <li>
            <div class="portfolio-item">
                <img ID="Image1" runat="server" src='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+ Eval("Image")) %>' class="img-responsive img-wrapper" AlternateText='<%#Eval("Title") %>' />
                <div class="portfolio-caption">
                    <h4> <%#Eval("Title")%></h4>
                    <a href='<%#Eval("Adress") %>'><i class="glyphicon glyphicon-link"></i></a>
                </div>
            </div>
        </li>
    </ItemTemplate>

</asp:Repeater>
