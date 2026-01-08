<%@ Control Language="C#" AutoEventWireup="true" CodeFile="BlogPosts113.ascx.cs" Inherits="Module_BlogPosts113" %>
<%--نمایش پست مطالب است.که در آن تصویر پست در طرف راست و عنوان ،خلاصه و تایخ ایجاد پست در طرف  دیگر آن قرار میگیرد.--%>
<link href="../Themes/ModuleCss/blogpost113.css" rel="stylesheet" />
<style type="text/css">

    .loading {
    background-color: rgba(0, 0, 0, 0.6);
    height: 100%;
    position: fixed;
    right: 0;
    text-align: center;
    top: 0;
    width: 100%;
}

</style>
 

<asp:Label ID="PlcContact" runat="server" Text=""></asp:Label>
  <div id="loading" class="loading" style="display: none" ><p>درحال بارگذاری</p> </div>  


<script type="text/javascript">






    var pageIndex = 1;
    var pageCount;

    $(window).scroll(function () {



        if ($(window).scrollTop() == $(document).height() - $(window).height() ) {
            GetRecords();
        }
    });

    function getUrlParameter(name) {
        name = name.replace(/[\[]/, '\\[').replace(/[\]]/, '\\]');
        var regex = new RegExp('[\\?&]' + name + '=([^&#]*)');
        var results = regex.exec(location.search);
        return results === null ? '' : decodeURIComponent(results[1].replace(/\+/g, ' '));
    };

    function GetRecords() {
   
        pageIndex++;
        if (pageIndex == 2 || pageIndex <= pageCount) {
            $("#loading").show();
  

            $.ajax({

                type: "POST",
                url: '<%: this.ResolveClientUrl("~/WebService/WebService.asmx/BlogPost") %>',

                data: '{"PageIndex":"' + pageIndex + '","CategoryId":"' + (getUrlParameter("Category")) + '","Top":"' + 8 + '"}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    var arr = JSON.parse(response.d);
                    $('#<%=PlcContact.ClientID%>').append(arr.toString()); 
                
                },
                error: function (error) {
                    console.log(error);
                }
            });
           $("#loading").hide();
        }
    }
</script>