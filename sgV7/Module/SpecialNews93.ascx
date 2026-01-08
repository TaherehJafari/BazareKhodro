<%@ Control Language="C#" AutoEventWireup="true" CodeFile="SpecialNews93.ascx.cs" Inherits="Module_SpecialNews93" %>

<style>
    .carousel {
        margin-bottom: 0;
        padding: 0 40px 0px 40px;
    }

    .carousel-control {
        left: -12px;
    }

        .carousel-control.right {
            right: -12px;
        }

    .carousel-indicators {
        right: 50%;
        top: auto;
        bottom: 0px;
        margin-right: -19px;
    }

        .carousel-indicators li {
            background: #c0c0c0;
        }

        .carousel-indicators .active {
            background: #333333;
        }

    .carousel-control.right {
        background-image: none;
    }

    .carousel-control {
        top: 34%;
        width: 4%;
        font-size: 35px;
        color: #333;
        height: 0;
    }
    .middle-title{
        background-color: #454545;
        padding: 5px 8px 5px 5px;
        color: #5d9dd4;
        font-size:15px;
        border-radius: 0px 0px 20px 0;
        border-top: 1px solid #ccc;
    }
    .carousel .thumbnail{
        padding:0;
        border-radius:25px 0;
        border: 1px solid #afafaf;
    }
    .carousel .carousel-inner img{
        border-radius: 25px 0 0 0;
        height: 200px;
        width: 100%;
    }
    .lbl-left{
		display: block;
		text-align: left;
	}
</style>

<div id="myCarousel" class="carousel slide">
    <div class="carousel-inner">
        <asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
            <ItemTemplate>
                <%# (Container.ItemIndex + 4) % 4 == 0 ? "<div class=\"item"+(Container.ItemIndex==0?" active":"")+"\">" : string.Empty %>
                <%# (Container.ItemIndex + 4) % 4 == 0 ? "<div class=\"row\">" : string.Empty %>
                <div class="col-md-3">
                    <asp:HyperLink runat="server" ID="Url" CssClass="thumbnail">
                        <asp:Image ID="Image1" CssClass="img-responsive" runat="server" ImageUrl='<%#"~/Upload/News/large/"+ Eval("Image") %>'></asp:Image>
                        <div class="middle-title">
                            <span class="title"><%#Eval("Title")%> </span>
                            <asp:Label runat="server" ClientIDMode="Static" ID="LblDate" CssClass="lbl-left" Text='<%#Eval("CreatDate")%> '></asp:Label>
                        </div>
                    </asp:HyperLink>
                </div>
                <%# (Container.ItemIndex + 4) % 4 == 3 || Top==Container.ItemIndex+1 ? "</div></div>" : string.Empty %>
            </ItemTemplate>
        </asp:Repeater>
    </div>
    <a class="right carousel-control" href="#myCarousel" data-slide="prev">‹</a>
    <a class="left carousel-control" href="#myCarousel" data-slide="next">›</a>
</div>

<script>
    $(document).ready(function () {
        $('#myCarousel').carousel({
            interval: 10000
        })
    });
</script>
