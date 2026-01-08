<%@ Control Language="C#" AutoEventWireup="true" CodeFile="MenuWithDescription.ascx.cs" Inherits="Module_MenuWithDescription" %>

<link href='<%=ResolveUrl("~/Themes/ModuleCss/MegaMenu.css")%>' rel="stylesheet" />
<%--   <script src="../Themes/Public/scripts-main/jquery-1.11.1.js"></script>--%>

<nav class="navbar-default">
    <div class="navbar-header">
        <button class="navbar-toggle" type="button" data-toggle="collapse" data-target=".js-navbar-collapse">
            <span class="sr-only">Toggle navigation</span>
            <span class="icon-bar"></span>
            <span class="icon-bar"></span>
            <span class="icon-bar"></span>
        </button>
    </div>

    <div class="collapse navbar-collapse js-navbar-collapse">

        <asp:PlaceHolder ID="VMenu" runat="server"></asp:PlaceHolder>

        <%--               <li class="dropdown mega-dropdown">
                            <a href="#" class="dropdown-toggle" data-toggle="dropdown">Men <span class="caret"></span></a>
                            <ul class="dropdown-menu mega-dropdown-menu" style="display: none;">
                                <li class="col-sm-4">
                                    <ul>
                                        <li><a href="#">Action</a>
                                        </li>
                                        <li><a href="#">Another action</a></li>
                                        <li><a href="#">Something else here</a></li>
                                    </ul>
                                </li>
                                <li class="col-sm-8">
                                    test text
                                </li>
                            </ul>
                        </li>--%>
    </div>
    <!-- /.nav-collapse -->
</nav>

<script type="text/javascript">
    var windowWidth = $(window).width(); windowWidth > 768 && $(document).ready(function () { $(".dropdown").hover(function () { $(".dropdown-menu", this).not(".in .dropdown-menu").stop(!0, !0).slideDown("400"), $(this).toggleClass("open") }, function () { $(".dropdown-menu", this).not(".in .dropdown-menu").stop(!0, !0).slideUp("400"), $(this).toggleClass("open") }) });
</script>



