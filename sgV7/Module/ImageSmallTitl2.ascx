<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ImageSmallTitl2.ascx.cs" Inherits="Module_ImageSmallTitl2" %>


<style>
    .carousel-control.left {
        background-image: none !important
    }

    .carousel-control.right {
        background-image: none !important
    }
</style>

<div class="carousel slide demo" id="slideTitleImage">
    <div class="carousel-inner ">
        <div class="item active">
            <div id="content-slider" class="content-slider row">
                <ul style="display: flex; text-align: center; list-style: none;">
                    <asp:Repeater ID="rpImageSmall" runat="server">

                        <ItemTemplate>
                            <li class="col-lg-2 col-xs-4 col-sm-3 c">




                                <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                                    <asp:Image ID="Image1" runat="server" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>'></asp:Image>
                                </asp:HyperLink>


                                <br>
                                <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
        <%#Eval("Title")%>
                                </asp:HyperLink>



                            </li>
                        </ItemTemplate>

                    </asp:Repeater>
                </ul>
            </div>
        </div>

    </div>

</div>
