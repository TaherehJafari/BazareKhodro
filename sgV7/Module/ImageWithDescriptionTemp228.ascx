<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ImageWithDescriptionTemp228.ascx.cs" Inherits="Module_ImageWithDescriptionTemp228" %>



<asp:Repeater ID="rpImage" runat="server" OnItemCreated="rpImage_ItemCreated">
    <ItemTemplate>
        <div class="home-slider__item">
            <div class="d-md-flex d-grid h-100">
                <div class="home-slider__item--image col-md-7">
                   <asp:Image ID="Image2" runat="server" ToolTip=' <%#Eval("Title")%>' ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title") %>' class='<%#Cssclass %>'></asp:Image>
                </div>
                <div class="home-slider__item--caption col-md-5">
                    <h3 class="home-slider__item--title pe-2"><%#Eval("Title")%></h3>
                      <%#Eval("Description")%>
                   
                </div>
            </div>
        </div>
                
    </ItemTemplate>
</asp:Repeater>


