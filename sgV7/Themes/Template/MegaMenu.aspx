<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MegaMenu.aspx.cs" Inherits="Themes_Template_MegaMenu" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1, user-scalable=no" />
    <title></title>
    <link href="../Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <script src="../Public/scripts-main/jquery-1.11.1.js"></script>
    <script src="../Public/bootstrap/scripts/bootstrap.rtl.min.js"></script>
    <link href="../ModuleCss/MegaMenu.css" rel="stylesheet" />
</head>

<body>
    <form id="form1" runat="server">
        <div class="container">
            <nav class="navbar navbar-default">
                <div class="navbar-header">
                    <button class="navbar-toggle" type="button" data-toggle="collapse" data-target=".js-navbar-collapse" >
                        <span class="sr-only">Toggle navigation</span>
                        <span class="icon-bar"></span>
                        <span class="icon-bar"></span>
                        <span class="icon-bar"></span>
                    </button>
                </div>

                <div class="collapse navbar-collapse js-navbar-collapse">
                    <ul class="nav navbar-nav">
                        <li class="dropdown mega-dropdown">
                            <a href="#" class="dropdown-toggle" data-toggle="dropdown">Men <span class="caret"></span></a>
                            <ul class="dropdown-menu mega-dropdown-menu">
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
                        </li>
                   
                        
                    </ul>

                </div>
                <!-- /.nav-collapse -->
            </nav>
        </div>
        <script type="text/javascript">
            $(document).ready(function () {
                $(".dropdown").hover(
                    function () {
                        $('.dropdown-menu', this).not('.in .dropdown-menu').stop(true, true).slideDown("400");
                        $(this).toggleClass('open');
                    },
                    function () {
                        $('.dropdown-menu', this).not('.in .dropdown-menu').stop(true, true).slideUp("400");
                        $(this).toggleClass('open');
                    }
                );
            });
        </script>
    </form>
</body>
</html>