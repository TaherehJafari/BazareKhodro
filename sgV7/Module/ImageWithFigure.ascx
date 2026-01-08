<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ImageWithFigure.ascx.cs" Inherits="Module_ImageWithFigure" %>

<%--ماژول نمایش تصویر است--%>
<asp:Repeater ID="rpImage" runat="server" OnItemCreated="rpImage_ItemCreated">
    <ItemTemplate>
        <figure class='<%# Col.Length==0?"col-"+(Container.ItemIndex + 1).ToString():Col  %>' aria-hidden="true" data-ios-item>
        <%--  <div id="divshowImage" runat="server" visible="false" style="background-image: url('Themes/Temp232/images/img16.png');" ></div>--%>

            <div class="image">
                <div class="zoom-image">
                    
                    <asp:Image ID="Image2" runat="server"  Style='<%#(Eval("Description").ToString().Length >0)?"aspect-ratio: "+widthwithDes+" / "+heightwithDes+" ;":"aspect-ratio: "+width+" / "+height+";"  %>' loading="lazy" Width='<%#(Eval("Description").ToString().Length >0)?Unit.Parse(widthwithDes): Unit.Parse(width)  %>'  ToolTip=' <%#Eval("Title")%>' ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("../Upload/Image/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title") %>' ></asp:Image>
                
                </div>
            </div>
            <figcaption class="cpy-14 cpy-alt"><%#Eval("Description")%> </figcaption>
        </figure>
    </ItemTemplate>
</asp:Repeater>


