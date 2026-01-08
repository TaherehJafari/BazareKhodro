<%@ Control Language="C#" AutoEventWireup="true" CodeFile="MenuResponsiveWithCenterLogo.ascx.cs" Inherits="Module_MenuResponsiveWithCenterLogo" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="uc1" TagName="Image" %>

<link href='<%=ResolveUrl("~/Themes/Public/bootstrap/css/jquery.smartmenus.bootstrap.css")%>' rel="stylesheet" />


<%--ماژول نمایش منو و زیرمنوها در سطح های متعدد به صورت ریسپانسیو است--%>
                <div class="navbar navbar-default" role="navigation">
                    <div class="navbar-header">
                        <button type="button" class="navbar-toggle" data-toggle="collapse" data-target=".navbar-collapse">
                            <span class="sr-only">Toggle navigation</span>
                            <span class="icon-bar"></span>
                            <span class="icon-bar"></span>
                            <span class="icon-bar"></span>
                        </button>
                        <a class="navbar-brand" href="#">
                            <uc1:Image runat="server" PublicId="5" ID="Image" />
                        </a>
                    </div>
                    <div class="navbar-collapse collapse">
                        <!-- right nav -->
                        <ul runat="server" id="UlRight" class="nav navbar-nav navbar-right col-md-5 col-sm-5 nav1">
                         
                        </ul>

                        <!-- left nav -->
                        <ul runat="server" id="UlLeft"  class="nav navbar-nav navbar-right col-md-5 col-md-push-2 col-sm-5 col-sm-push-2 ma-logo">
                          
                        </ul>

                    </div>
                    <!--/.nav-collapse -->
                </div>
<script src='<%= ResolveUrl("~/Themes/Public/bootstrap/scripts/jquery.smartmenus.js")%>' type="text/javascript"></script>
<script src='<%= ResolveUrl("~/Themes/Public/bootstrap/scripts/jquery.smartmenus.bootstrap.js")%>' type="text/javascript"></script>

