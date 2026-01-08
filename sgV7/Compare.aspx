<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="Compare.aspx.cs" Inherits="Compare" %>


<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <link href='<%=ResolveUrl("~/Themes/Public/Paging/Compare.css")%>' rel="stylesheet" />
    <link href='<%=ResolveUrl("~/Themes/Public/bootstrap/css/equal-height-columns.css")%>' rel="stylesheet" />
    <%--<script src='<%= ResolveUrl("Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>--%>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">
    <div class="compare-pg container-fluid fullPage">
        <asp:HiddenField ID="HfCompareId" ClientIDMode="Static" runat="server" />
       <%-- <input type="text" id="showValue" />--%>
        <div id="divProductItem"  ClientIDMode="Static" runat="server" class="row row-eq-height div-shdo" data-spy="affix" data-offset-top="197">
           
          
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 noPad mt-300">
            <h4 class="compare-title"><%=Resources.Resource.ViewProduct %></h4>
             <div id="DivProductDetail" ClientIDMode="Static" runat="server" class="col-md-12 col-sm-12 col-xs-12">
           
        </div>
         <div class="modal fade" id="myModal" role="dialog">
            <div class="modal-dialog modal-lg">  
                <!-- Modal content-->
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                        <h4 class="modal-title"><%=Resources.Resource.MoreProducts %></h4>
                    </div>
                    <div id="DivProductList" class="modal-body row">
                       
                    
                    </div>
                   <%-- <div class="modal-footer">
                        <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
                    </div>--%>
                </div>     
            </div>
          </div>        
    </div>



     <%-- <script type="text/javascript">
          $(document).ready(function () { $(".list-compare-product").responsiveEqualHeightGrid() });
    </script>--%>
 <script>
     var data = [];
     i = 0;
     $('.product-remove').each(function () {
         data[i] = $(this).data('url');
         i++;
     });

     data.reverse();
     $('#HfCompareId').val(data);
     //$('#showValue').val(data);

    

     $(".product-remove").click(function () {

         var data = [];
         i = 0;
         var Id = $(this).data('url');
         $('.product-remove').each(function () {
             if ($(this).data('url') != Id) {
                 data[i] = $(this).data('url');
                 i++;
             }
         });
         
         window.location = "../Compare/" + data;
         
        
     });
     function AddTo(ProductId)
     {
        
         var data = $('#HfCompareId').val() + ',' + ProductId;


         $('#HfCompareId').val(data);
         //$('#showValue').val(data);
         AddTocomare(data);
         window.location = "../Compare/" + data;
        
     }
     function AddTocomare(data) {

         $.ajax({
             dataType: "json",
             type: "POST",
             url: "/WebService/WebService.asmx/AddToCompareList",
             data: '{"ProductId":"' + data + '"}',
             contentType: "application/json; charset=utf-8",
             success: function (response) {
                 if (response.d.length > 0)
                     $('#divProductItem').html(response.d);



             }
             , error: function (e) {
                 alert(JSON.parse(e.responseText).Message)
             }
         });

     }


     //$("#SimilarProduct").click(function () {
     //    alert('hi')
     //});
     

     function AddToCompareList(CategoryId, Product) {
               
         $.ajax({
             dataType: "json",
             type: "POST",
             url: "/WebService/WebService.asmx/AddToListCompare",
             
             data: '{"CategoryId":"' + CategoryId + '","Product":"' + Product + '"}',
             contentType: "application/json; charset=utf-8",
             success: function (response) {
                 if (response.d.length > 0)
                     $('#DivProductList').html(response.d);



             }
             , error: function (e) {
                 alert(JSON.parse(e.responseText).Message)
             }
         });


     }
</script>
    </div>
</asp:content>

