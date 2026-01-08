<%@ Control Language="C#" AutoEventWireup="true" CodeFile="MenuSidebarResponsive.ascx.cs" Inherits="Module_MenuSidebarResponsive" %>



<div id="wrapper">
    <div class="overlay"></div>

    <!-- Sidebar -->
    <nav class="navbar navbar-inverse navbar-fixed-top" id="sidebar-wrapper" role="navigation">
        <asp:PlaceHolder ID="VMenu" runat="server"></asp:PlaceHolder>
    </nav>
    <!-- /#sidebar-wrapper -->
    <!-- Page Content -->
    <div id="page-content-wrapper">
        <button type="button" class="hamburger is-closed" data-toggle="offcanvas">
            <span class="hamb-top"></span>
            <span class="hamb-middle"></span>
            <span class="hamb-bottom"></span>
             <span class="text-menu">منو</span>
        </button>

    </div>
    <!-- /#page-content-wrapper -->

</div>


