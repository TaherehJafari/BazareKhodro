<%@ Control Language="C#" AutoEventWireup="true" CodeFile="CategoryWithSubCategoryHorizontal.ascx.cs" Inherits="Module_CategoryWithSubCategoryHorizontal" %>

<link href='<%= ResolveUrl("~/Themes/Public/bootstrap/css/treegrid.css")%>' rel="stylesheet" />
<style>    .spnCatHor #menu-group-0 {
        display: block ruby!important;
    }
    
    .spnCatHor .collapse.in {
        display: grid !important;
    }
    .spnCatHor .nav > li, .nav > li > a {
  display: inline-table;
  position: relative;
  padding-right: 14px;
}
</style>
<div class="Menutree">
<asp:PlaceHolder ID="Plctree" runat="server">

</asp:PlaceHolder>
</div>

<script type="text/javascript">


    //!function ($) {

    //    // Le left-menu sign
    //    /* for older jquery version
    //    $('.Menutree ul.nav li.parent > a > span.sign').click(function () {
    //        $(this).find('i:first').toggleClass("icon-minus");
    //    }); */

    //    $(document).on("click", ".Menutree ul.nav li.parent > a > span.sign", function () {
    //       $(this).find('i:first').toggleClass("glyphicon glyphicon glyphicon-minus");
    //    });

    //    // Open Le current menu
    //    $(".Menutree ul.nav li.parent.active > a > span.sign").find('i:first').addClass("glyphicon glyphicon-minus");
    //   $(".Menutree ul.nav li.current").parents('ul.children').addClass("in");

    //}(window.jQuery);

    //$(".listitems").removeClass("col-md-9"); $(".listitems").addClass("col-md-12"); $("#rightside").css("display", "none"); } else { $(".listitems").removeClass("col-md-12"); $(".listitems").addClass("col-md-9"); $("#rightside").css("display", "block");

</script>
<%--این ماژول نمایش دسته بندی به صورت درخت می باشد--%>


