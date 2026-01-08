<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ImageSmallTitl.ascx.cs" Inherits="Module_ImageSmallTitl" %>

<%--نمایش تصاویر کنار هم همراه با عنوان آنها در زیرشان است.--%>
<%--<style>
    .img-box{
        width:100%;
    }
</style>--%>
<%=  Mode==2 ? "<div Id=\"MultiSlide"+(BoxId==null?Type.ToString():BoxId.ToString())+"\" class=\"carousel slide\"><div class=\"carousel-inner\">"  : string.Empty %>
<asp:Repeater ID="rpImageSmall" runat="server">
    <ItemTemplate>
        <%--<div class="product-item col-md-3 col-sm-3 col-xs-12">--%>
        <%# (Container.ItemIndex + ColumCount) % ColumCount == 0 && Mode==2 ? "<div class=\"item"+(Container.ItemIndex==0?" active":"")+"\">" : string.Empty %>
        <%# (Container.ItemIndex + ColumCount) % ColumCount == 0 ? "<div class=\"row\">" : string.Empty %>
        <div runat="server" class='<%# "product-item col-md-"+ColumCss+" col-sm-"+ColumCss+" col-xs-6 mb-15" %>'>
            <div class="content-img-box">
                <div class="show_image">
                    <asp:HyperLink ID="HyperLink2" CssClass="linkcss" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                        <asp:Image ID="Image1" runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title") %>' CssClass="img-responsive img-box"></asp:Image>
                    </asp:HyperLink>
                </div>
                <div class="img-box-title">
                    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                        <%#Eval("Title")%>
                    </asp:HyperLink>
                </div>
            </div>
        </div>
        <%# (Container.ItemIndex + ColumCount) % ColumCount == ColumCount-1 || count==Container.ItemIndex+1 ? "</div>" :string.Empty %>
        <%# ((Container.ItemIndex + ColumCount) % ColumCount == ColumCount-1|| count==Container.ItemIndex+1) && Mode==2 ? "</div>" : string.Empty %>
    </ItemTemplate>
</asp:Repeater>
<%=  Mode==2 ? "</div>"+" <a class=\"right carousel-control\" href=\"#MultiSlide"+(BoxId==null?Type.ToString():BoxId.ToString())+"\" data-slide=\"prev\">‹</a><a class=\"left carousel-control\" href=\"#MultiSlide"+(BoxId==null?Type.ToString():BoxId.ToString())+"\" data-slide=\"next\">›</a></div>"  : string.Empty %>

<div id="myCarousel"
    class="carousel slide"
    data-ride="carousel">
    <!-- Wrapper for slides -->
    <div class="carousel-inner">
        <div class="item active"
            style="background-image: url(Themes/Temp222/images/%DA%AF%D8%B2%DB%8C%D9%86%D8%B4-2.jpg)">
            <a
                href="https://n1yazdedu.ir/-/هفته-گزینش-گرامی-باد">
                <div
                    class="carousel-caption">
                    <h3
                        class="carousel-caption-txt">هفته
                                                                                                                گزینش
                                                                                                                گرامی
                                                                                                                باد</h3>
                </div>
            </a>
        </div>
        <div class="item"
            style="background-image: url(Themes/Temp222/images/%DA%AF%D8%B2%DB%8C%D9%86%D8%B4-2.jpg)">
            <a
                href="https://n1yazdedu.ir/-/گزارش-تصویری-بازدید-از-حوزه-امتحانات-نهایی-دی-ماه-و-حوزه-تصحیح-ناحیه-یک">
                <div
                    class="carousel-caption">
                    <h3
                        class="carousel-caption-txt">گزارش
                                                                                                                تصویری
                                                                                                                بازدید
                                                                                                                از حوزه
                                                                                                                امتحانات
                                                                                                                نهایی دی
                                                                                                                ماه و
                                                                                                                حوزه
                                                                                                                تصحیح
                                                                                                                ناحیه یک
                    </h3>
                </div>
            </a>
        </div>

        <!-- Left and right controls -->
        <a class="left carousel-control"
            href="#myCarousel"
            role="button"
            data-slide="prev">
            <span
                class="icon icon-Asset-16"
                aria-hidden="true"></span>
            <span
                class="sr-only">Previous</span>
        </a><a
            class="right carousel-control"
            href="#myCarousel"
            role="button"
            data-slide="next">
            <span
                class="icon icon-Asset-15"
                aria-hidden="true"></span>
            <span
                class="sr-only">Next</span>
        </a>
    </div>
</div>
