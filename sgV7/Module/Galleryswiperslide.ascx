<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Galleryswiperslide.ascx.cs" Inherits="Module_Galleryswiperslide" %>

<%--نمایش گالری تصاویر به صورت اسلایدی است --%>
<asp:PlaceHolder ID="PlcImage" runat="server">
    <asp:Repeater ID="RpImage" runat="server">
        <ItemTemplate>

            <div class="swiper-slide">

                <img runat="server" class="img-responsive"  title='<%#Eval("Title")%>' src='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/large/"+ Eval("Image")) %>' />

            </div>
        </ItemTemplate>
    </asp:Repeater>




</asp:PlaceHolder>








