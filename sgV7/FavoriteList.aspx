<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="FavoriteList.aspx.cs" Inherits="FavoriteList" %>

<%@ Register Src="~/Module/CheckLoginUser.ascx" TagPrefix="custom" TagName="CheckLoginUser" %>
<%@ Register Src="~/Module/PagingControl.ascx" TagName="PagingControl" TagPrefix="uc1" %>


<asp:content id="Content1" contentplaceholderid="head" runat="Server">
     <link href='<%= ResolveUrl("~/Themes/ModuleCss/Form.css")%>' rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>

    <style>
        .fix-h {
            min-height: 0px !important;
        }
    </style>
    <script>
        function ConfirmDelete() {

            return confirm('آیا برای حذف مطمئن هستید؟ ');

        }
        
        
    </script>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">
  
  <div>
   <%--<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>--%>
      <%--<asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
          <Triggers>
                    
                    <asp:AsyncPostBackTrigger ControlID="ddlType" EventName="SelectedIndexChanged" />
                </Triggers>
       <ContentTemplate>--%>
          <asp:PlaceHolder ID="PlaceHolderMain"  runat="server">    
                <h3 style="margin-right:15px;">لیست علاقه مندی ها</h3>
                <asp:Panel style="padding: 23px;" runat="server">
                    نوع علاقه مندی :<asp:DropDownList id="ddlType" AutoPostBack="True"  OnSelectedIndexChanged="ddlType_SelectedIndexChanged" runat="server"></asp:DropDownList>
                </asp:Panel>
                    <asp:Repeater id="rpFavoriteList" runat="server" OnItemCommand ="rpFavoriteListitemcommand" >
                        <HeaderTemplate>
                               <div class="row" style="background-color: #eef9f980;margin-top: 15px;min-height:0px;padding: 5px 5px 5px 5px;">
                                   <div style="text-align:center" class="col-xs-6 col-md-4">تصویر</div>
                                   <div style="text-align:center" class="col-xs-6 col-md-4">عنوان</div>
                                   <div style="text-align:center" class="col-xs-6 col-md-2">نوع</div>
                                   <div class="col-xs-6 col-md-1"></div>
                                   <div class="col-xs-6 col-md-1"></div>
                                   </div>
                
                          </HeaderTemplate>
                         <ItemTemplate>
                          <div class="row" style="background-color: #eef9f980;margin-top: 15px;min-height:0px;padding: 10px 10px 10px 10px;">
                          <div class="col-xs-6 col-md-4">
                          <a href=<%#(Eval("Type").ToString()=="Product")?  Page.GetRouteUrl("ProductDetail", new { Name = Encrypt.EncodeText(Eval("Title").ToString()), ProductId = Eval("TableId").ToString() }):GetRouteUrl("BlogPosts", new { Title =Encrypt.EncodeText(Eval("Title").ToString()), Id = Eval("TableId").ToString() }) %>  target="_blank">
                          <img width="25%" alt='<%# Eval("Title").ToString() %>' src=<%# Eval("Type").ToString()=="Product"?"Upload/Image/Small/"+Eval("Image").ToString():"Upload/BlogPosts/Large/"+Eval("Image").ToString() %> />

                          </a>
                          </div>
                          <div class="col-xs-6 col-md-4"><a href=<%#(Eval("Type").ToString()=="Product")?  Page.GetRouteUrl("ProductDetail", new { Name = Encrypt.EncodeText(Eval("Title").ToString()), ProductId = Eval("TableId").ToString() }):GetRouteUrl("BlogPosts", new { Title =Encrypt.EncodeText(Eval("Title").ToString()), Id = Eval("TableId").ToString() }) %>><span><%# Eval("Title").ToString() %></span> </a></div>
                          <div class="col-xs-6 col-md-2"><%# Eval("Type").ToString()=="Product"?"محصول":"پست مطلب" %></div>
                          <div class="col-xs-6 col-md-1">
                              <a class="btn btn-info" href=<%#(Eval("Type").ToString()=="Product")?  Page.GetRouteUrl("ProductDetail", new { Name = Encrypt.EncodeText(Eval("Title").ToString()), ProductId = Eval("TableId").ToString() }):GetRouteUrl("BlogPosts", new { Title =Encrypt.EncodeText(Eval("Title").ToString()), Id = Eval("TableId").ToString() }) %>>مشاهده</a></div>
                          <div class="col-xs-6 col-md-1"> 
                            <asp:ImageButton ID="imgBtnDelete" CommandName="DeleteRow" OnClientClick="javascript:return ConfirmDelete(this)" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png"
                                                                ToolTip="حذف علاقه مندی" AlternateText="حذف علاقه مندی" data-toggle="tooltip" data-original-title="Default tooltip"
                                                                CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server"/>

                        </div>
                        </div>
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                  </div></div>
                        </ItemTemplate>
                    </asp:Repeater>
                      <div class="col-md-12 noPad mb-15 text-center" style="margin-top:20px">
                                <uc1:PagingControl ID="PagingControl1" runat="server" PageSize="12" />
                            </div>
         </asp:PlaceHolder>
          <asp:PlaceHolder ID="plcLoginUser" Visible="false" runat="server">
                      <div class="Form-pg container fullPage">
                         <div class="form-build col-md-12 col-sm-12 col-xs-12">
                            <div class="main col-md-12 col-sm-12 col-xs-12">
                               <div class="formbtn col-md-12 col-sm-12 col-xs-12 noPad">
                                  <custom:CheckLoginUser runat="server" id="CheckLoginUser" />
                                 </div>
                             </div>
                         </div>
                     </div>
          </asp:PlaceHolder>
    <%-- </ContentTemplate>
    </asp:UpdatePanel>--%>
    </div>
</asp:content>


