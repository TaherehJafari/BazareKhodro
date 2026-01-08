<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ImageWithFigureSingle.ascx.cs" Inherits="Module_ImageWithFigureSingle" %>

<figure class='<%#fClass.Length==0?"":fClass %>' aria-hidden='<%# AreaHidden %>'>
    <div id="divtop" runat="server" visible="false"  ></div>
    <asp:Image ID="Image2" runat="server" Style='<%#"aspect-ratio: "+width+" / "+height+";"  %>' loading="lazy" Width='<%# Unit.Parse(width)  %>' ToolTip=' <%#Eval("Title")%>' 
         AlternateText='<%#Eval("Title") %>'></asp:Image>
   

</figure>





