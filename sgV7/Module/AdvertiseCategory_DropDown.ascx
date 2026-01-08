<%@ Control Language="C#" AutoEventWireup="true" CodeFile="AdvertiseCategory_DropDown.ascx.cs" Inherits="Module_AdvertiseCategory_DropDown" %>
<script src="../Themes/Public/scripts-main/respond.min.js"></script>
<script src="../Themes/Public/scripts-main/html5shiv.min.js"></script>

<style type="text/css">
    /*.container {
    margin-top: 5%;
}
.scrollable-dropdown {
    height: auto;
    max-height: 450px; 
    overflow-x: hidden;
}*/
    .tab {
        float: right;
        border: 1px solid #ccc;
        background-color: #f1f1f1;
        /*width: 30%;*/
        /*height: 300px;*/
        height: 33.6875rem;
    }

        .tab button {
            display: block;
            background-color: inherit;
            color: black;
            padding: 5px 10px;
            width: 100%;
            border: none;
            outline: none;
            text-align: right;
            cursor: pointer;
            font-size: 14px;
        }

            .tab button:hover {
                background-color: #ddd;
            }

            .tab button.active {
                background-color: #ccc;
            }

    .tabcontent {
        float: right;
        /*width: 70%;*/
        /*height: 300px;*/
        height: 33.6875rem;
        padding: 0px 12px;
        border: 1px solid #ccc !important;
        background: #fff;
        width: 100%;
        border-left: none;
        display: none;
        padding: 0;
        overflow: auto;
    }

    .clearfix::after {
        content: "";
        clear: both;
        display: table;
    }

    .dropdown-menu.search-menu {
        width: 100%;
        background-color: transparent;
        border: 0px !important;
        -webkit-box-shadow: 0 0px 0px rgba(0,0,0,.175);
        box-shadow: 0 0px 0px rgba(0,0,0,.175);
        padding: 0;
        margin: 0;
    }

    .open > .dropdown-menu.search-menu {
        display: -webkit-box;
        display: -webkit-flex;
        display: -ms-flexbox;
        display: flex;
        flex-wrap: wrap;
    }

    .all-adv {
        border-radius: 0 4px 4px 0;
        border-left: 0;
        background: #dadada;
    }

    .equal-height {
        display: flex;
        flex-direction: column;
    }

    .pdrl-5 {
        padding: 0 5px;
    }

        .pdrl-5 h4 {
            font-size: 14px;
            color: #222;
            line-height: 1.5em;
        }

        .pdrl-5 p {
            margin-bottom: 5px;
        }

    .tabcontent a {
        color: #999;
    }
</style>
<div class="dropdown">
    <button class="btn btn-default dropdown-toggle col-md-3 col-sm-3 col-xs-4 all-adv" type="button" data-toggle="dropdown">
        همه آگهی ها
           <span class="caret"></span>
    </button>
    <asp:PlaceHolder ID="pAdvCategory" runat="server"></asp:PlaceHolder>
    <div class="col-md-9 col-sm-9 col-xs-8 input-group noPad">
        <input type="hidden" name="search_param" value="all" id="search_param" />
        <input type="text" class="form-control" name="x" runat="server" id="txtSearch" placeholder="جستجو در همه آگهی ها" />
        <span class="input-group-btn">
            <button class="btn btn-primary" type="button" onclick="SearchClick(this)" style="padding: 5.5px 12px;">
                <span class="glyphicon glyphicon-search"></span>
            </button>
        </span>
    </div>
    <div class="clearfix"></div>
</div>
<script>
    function SearchClick(btn)
    {
        window.location.href = "AdvertiseList.aspx?ST=" + btn.parentElement.previousElementSibling.value;
    }
    function openCity(evt, CategoryTabId, uniqKey) {
        var i, tabcontent, tablinks;
        tabcontent = document.getElementsByClassName("cls_" + uniqKey);
        for (i = 0; i < tabcontent.length; i++) {
            tabcontent[i].style.display = "none";
            if (tabcontent[i].id == CategoryTabId && tabcontent[i].children.length > 0) {
                tabcontent[i].style.display = "block";
                evt.currentTarget.className += " active";
            }
        }
        tablinks = document.getElementsByClassName("cls2_" + uniqKey);
        for (i = 0; i < tablinks.length; i++) {
            tablinks[i].className = tablinks[i].className.replace("active", "");
        }
        if (document.getElementById(CategoryTabId).children.length > 0) {
            document.getElementById(CategoryTabId).style.display = "block";
            evt.currentTarget.className += " active";
        }
    }

    function gotoPage(URL) {
        window.location.href = URL;
    }

    $(document).ready(function () {
        $("button").click(function () {
            $("h1, h2, p").addClass("blue");
            $("div").addClass("important");
        });
    });
</script>
<%--<script>
    $(document).ready(function () {
        if ($('.tabcontent').css("display", "block;")) {
            $('.bg-color').css("background-color", "#fff");

        }
        else if ($('.tabcontent').css("display", "none;")) {
            $('.bg-color').css("background-color", "transparent");
        }
        });
</script>--%>
