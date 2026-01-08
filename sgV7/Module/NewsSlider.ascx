<%@ Control Language="C#" AutoEventWireup="true" CodeFile="NewsSlider.ascx.cs" Inherits="Module_NewsSlider" %>

<style>
    .NewsSlider .carousel {
        margin-bottom: 0;
        padding: 0 40px 0px 40px;
    }

    .NewsSlider .carousel-control {
        left: -12px;
    }

        .NewsSlider .carousel-control.right {
            right: -12px;
        }

    .NewsSlider .carousel-indicators {
        right: 50%;
        top: auto;
        bottom: 0px;
        margin-right: -19px;
    }

        .NewsSlider .carousel-indicators li {
            background: #c0c0c0;
        }

        .NewsSlider .carousel-indicators .active {
            background: #333333;
        }

    .NewsSlider .carousel-control.right {
        background-image: none;
    }

    .NewsSlider .carousel-control {
        top: 34%;
        width: 4%;
        font-size: 35px;
        color: #333;
        height: 0;
    }

    .NewsSlider .middle-title {
        background-color: #454545;
        padding: 5px 8px 5px 5px;
        font-size: 15px;
        /*border-radius: 0px 0px 20px 0;*/
        border-top: 1px solid #ccc;
    }

    .NewsSlider .carousel .thumbnail {
        padding: 0;
        /*border-radius: 25px 0;*/
        border: 1px solid #afafaf;
        background: #454545;
        color: #fff;
    }

    .NewsSlider .carousel .carousel-inner img {
        /*border-radius: 25px 0 0 0;*/
        max-height: 200px;
        width: 100%;
    }

    .NewsSlider .lbl-left {
        display: block;
        text-align: left;
    }
     .carousel .item{
        border-bottom:0;
    }
</style>

<div class="NewsSlider">
    <div id="myCarouselNews" class="carousel slide">
        <div class="carousel-inner">
            <asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
                <ItemTemplate>

                    <%# (Container.ItemIndex + ColumCount) % ColumCount == 0 && Mode==2 ? "<div class=\"item"+(Container.ItemIndex==0?" active":"")+"\">" : string.Empty %>
                    <%# (Container.ItemIndex + ColumCount) % ColumCount == 0 ? "<div class=\"row\">" : string.Empty %>
                    <div runat="server" class='<%# "col-md-"+ColumCss+" col-sm-"+ColumCss+" col-xs-6 mb-15" %>'>
                        <asp:HyperLink runat="server" ID="Url" CssClass="thumbnail news-slider-h">
                            <asp:Image ID="Image1" CssClass="img-responsive" runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/News/large/"+ Eval("Image")) %>'></asp:Image>
                            <div class="middle-title">
                                <span class="title"><%#Eval("Title")%> </span>
                                <asp:Label runat="server" ClientIDMode="Static" ID="LblDate" CssClass="lbl-left" Text='<%#Eval("CreatDate")%> '></asp:Label>
                            </div>
                        </asp:HyperLink>
                    </div>
                    <%# (Container.ItemIndex + ColumCount) % ColumCount == ColumCount-1 || count==Container.ItemIndex+1 ? "</div>" : string.Empty %>
                    <%# ((Container.ItemIndex + ColumCount) % ColumCount == ColumCount-1|| count==Container.ItemIndex+1) && Mode==2 ? "</div>" : string.Empty %>
                </ItemTemplate>
            </asp:Repeater>
        </div>
        <a class="right carousel-control" href="#myCarouselNews" data-slide="prev">‹</a>
        <a class="left carousel-control" href="#myCarouselNews" data-slide="next">›</a>
    </div>
</div>
<script src='<%= ResolveUrl("../Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>

<script type="text/javascript">
    $(document).ready(function () {
        jQuery(function (n) { n(".carousel .item .row .news-slider-h").responsiveEqualHeightGrid() });
    });
</script>




<script>
    $(document).ready(function () {
        $('#myCarouselNews').carousel({
            interval: 10000
        })
    });
</script>
