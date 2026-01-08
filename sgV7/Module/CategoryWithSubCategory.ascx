<%@ Control Language="C#" AutoEventWireup="true" CodeFile="CategoryWithSubCategory.ascx.cs" Inherits="Module_CategoryWithSubCategory" %>

<link href='<%= ResolveUrl("~/Themes/Public/bootstrap/css/treegrid.css")%>' rel="stylesheet" />
<div class="Menutree">
<asp:PlaceHolder ID="Plctree" runat="server">

</asp:PlaceHolder>
</div>

<script type="text/javascript">


    !function ($) {

        // Le left-menu sign
        /* for older jquery version
        $('.Menutree ul.nav li.parent > a > span.sign').click(function () {
            $(this).find('i:first').toggleClass("icon-minus");
        }); */

        $(document).on("click", ".Menutree ul.nav li.parent > a > span.sign", function () {
           $(this).find('i:first').toggleClass("glyphicon glyphicon glyphicon-minus");
        });

        // Open Le current menu
        $(".Menutree ul.nav li.parent.active > a > span.sign").find('i:first').addClass("glyphicon glyphicon-minus");
       $(".Menutree ul.nav li.current").parents('ul.children').addClass("in");

    }(window.jQuery);



</script>
<%--این ماژول نمایش دسته بندی به صورت درخت می باشد--%>


