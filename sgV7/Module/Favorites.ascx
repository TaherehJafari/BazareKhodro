<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Favorites.ascx.cs" Inherits="Module_Favorites" %>
<%@ Register Src="~/Module/CheckLoginUser.ascx" TagPrefix="uc1" TagName="CheckLoginUser" %>
<meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
<%--<link href='<%= ResolveUrl("~/Themes/ModuleCss/Form.css")%>' rel="stylesheet" />--%>
<%--<script src="../Themes/Admin/Module/jquery-1.8.2.min.js"></script>--%>
<asp:Literal ID="ltScript" runat="server" Visible="false"></asp:Literal>

 <%--<asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional" class="div-heart">
      
      <ContentTemplate>--%>
        <%--  class="heart fas fa-heart"--%>
     
<i title="افزودن به علاقه مندی ها" id="favorite"   onclick="AddFavorite(<%=TableId %>,<%=TableType %>,<%=UserId %>,this);" class="<%= (TableType==7)?"heartPost far fa-heart ":"heart far fa-heart " %>" ></i>
 

 <asp:HiddenField  ClientIDMode="Static" ID="HiddenField1" runat="server" />
        
<a id="btnmodal" type="button" class="btn btn-info btn-lg" data-toggle="modal"  href="#lost" style="display:none;" data-target="#myModal"></a>


<div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
    <div class="modal-dialog modal-lg">
        <div id="LoadingChair" style="display: none" class="loading">
            <img src="/Themes/Concert/images/loading.gif" />
            <p>در حال بارگزاری</p>
        </div>
        <div class="modal-content">

            <div class="modal-header">
                 <button type="button" class="close" data-dismiss="modal">&times;</button>
            </div>
           
            <div class="modal-body">

                    <div class="Form-pg container fullPage">
                         <div class="form-build col-md-9 col-sm-12 col-xs-12">
                             <div class="main col-md-12 col-sm-12 col-xs-12">
                             <div class="formbtn col-md-12 col-sm-12 col-xs-12 noPad">
                                 <uc1:CheckLoginUser runat="server" ID="CheckLoginUser" />
                               
                            
                                 </div>
                                 </div>
                         </div>
                     </div>           
               

            </div>
             <div class="modal-footer">
            </div>

        </div>
        <!-- /.modal-content -->
    </div>
    <!-- /.modal-dialog -->
</div>

<%--</ContentTemplate>
     </asp:UpdatePanel>--%>


 