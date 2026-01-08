<%@ Control Language="C#" AutoEventWireup="true" CodeFile="MenuMultipurpose.ascx.cs" Inherits="Module_MenuMultipurpose" %>
<link href='<%=ResolveUrl("../Themes/Public/bootsnav-master/css/bootsnav.css")%>' rel="stylesheet" />
<%--<script src='<%=/* ResolveUrl("~/Themes/Public/scripts-main/jquery-3.3.1.js")*/%>' type="text/javascript"></script>--%>

<%--<script src='<%= ResolveUrl("~/Themes/Public/bootsnav-master/js/bootsnav.js")%>' type="text/javascript"></script>--%>

<div class="me1" style="position: relative">
    <nav id="navid" class="navbar navbar-default navbar-mobile bootsnav">
        <!-- Start Header Navigation -->
        <div class="navbar-header">
            <button type="button" class="navbar-toggle" data-toggle="collapse" data-target="#navbar-menu">
                <i class="fa fa-bars"></i>
            </button>
        </div>
        <!-- End Header Navigation -->

        <div class="collapse navbar-collapse" id="navbar-menu">
           
            <asp:PlaceHolder ID="VMenu" runat="server"></asp:PlaceHolder>
         
        </div>
    </nav>
</div>
