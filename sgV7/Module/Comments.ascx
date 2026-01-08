<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Comments.ascx.cs" Inherits="Module_Comments" %>
<%@ Register Src="~/Module/Like.ascx" TagPrefix="uc1" TagName="Like" %>
<script src="/Themes/Public/scripts-main/Validations.js"></script>

<script>
    $().ready(function () {
        $.ajax({
            dataType: "json",
            type: "POST",
            url: "/WebService/WebService.asmx/GetSession",
            contentType: "application/json; charset=utf-8",
            success: function (response) {
                if (response.d.Name.length > 0) {
                    $("#txtName").val(response.d.Name);
                    $("#txtEmail").html(response.d.Email)
                    //$("#txtName").focus();
                }
                return;
            }, error: function (e) {
                alert(JSON.parse(e.responseText).Message)
            }
        });
    });


    function Response(id) {
        var i = {
            CommentId: id,
        };

        $.ajax({
            dataType: "json",
            type: "POST",
            url: "/WebService/WebService.asmx/Response",
            data: JSON.stringify(i),
            contentType: "application/json; charset=utf-8",
            success: function (response) {
                $("#ParentID").val(response.d.ID);
                $("#lblName").html(response.d.Name)
                $("#txtName").focus();

                return;
            }
            , error: function (e) {
                alert(JSON.parse(e.responseText).Message)
            }
        });
    }
    function SaveCommnt(tableId, typetable, userId, adminId, isshowdescription) {

        var Private = $('#<%= chIsPrivate.ClientID %>').is(':checked');
       

        if ($("#txtName").val().length == 0 && (isshowdescription.toString()=='0'))
            $("#txtName").css("border", "1px solid red");
        else
            $("#txtName").css("border", "1px solid #ccc");
       
      

       if (!$.trim($("#txtTextComment").val()) )
            $("#txtTextComment").css("border", "1px solid red");
        else
            $("#txtTextComment").css("border", "1px solid #ccc");

       var emailCheck = ValidateEmail($("#txtEmail").val());

        if (!Boolean(emailCheck) && (isshowdescription.toString() == '0'))
            $("#txtEmail").css("border", "1px solid red");
        else
            $("#txtEmail").css("border", "1px solid #ccc");
        if ((Boolean(emailCheck) || (isshowdescription.toString() == '1')) && (($("#txtName").val().length > 0) || (isshowdescription.toString() == '1') )&& ($("#txtTextComment").val().length > 0) ) {
        
           var i = {
                CommentId: $("#ParentID").val(),
                TableId: tableId,
                TypeTable: typetable,
                UserId: userId,
                AdminId: adminId,
                Name: $("#txtName").val(),
                Email: $("#txtEmail").val(),
                CommentText: $("#txtTextComment").val(),
                IsPrivate: Private

        };

         $.ajax({
                dataType: "json",
                type: "POST",
                url: '<%: this.ResolveClientUrl("~/WebService/WebService.asmx/CommentSave") %>',
                data: JSON.stringify(i),
                contentType: "application/json; charset=utf-8",
                success: function (response) {

                    //$("#CommentMsg").text('نظر شما با موفقیت ثبت شد');
                    alert('نظر شما با موفقیت ثبت شد');
                    $("#txtName").val('')
                    $("#txtEmail").val('')
                    $("#txtTextComment").val('')
                    $("#ParentID").val(0);
                    //  location.reload();
                    $('#thisdiv').load(location.href + ' #my');//برای اینکه رفرش کردن باعت نشود thiddivدوبار تکرار شود دیو  my  تعریف شد

                    return;
                }




                , error: function (e) {
                    alert(JSON.parse(e.responseText).Message)
                }
            });
        }

    }


</script>

<%--<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>--%>
<asp:UpdatePanel ID="UpdatePanel" runat="server">
    <ContentTemplate>
        <div id="thisdiv" class="col-md-8 col-md-offset-2 panel panel-primary noPad" style="margin-top: 20px; overflow: hidden">
            <div id="my">
                <div class="alert alert-info" role="alert"><asp:Label ID="lblTitle" runat="server"></asp:Label></div>
                <div class="panel-heading"><%=Resources.Resource.Comment %></div>
                <asp:Repeater ID="RepeaterMaseter" runat="server" OnItemDataBound="RepeaterMaseter_ItemDataBound">
                    <ItemTemplate>
                        <div class="media" style="width: 100%">
                            <asp:Label ID="lblAdminId" runat="server" Visible="false" Text='<%# Eval("AdminId") %>'></asp:Label>
                            <div id="divBody" runat="server" class="media-body" style="border: 1px solid #ddd; margin: 0 10px 10px; border-radius: 5px; padding: 5px;">
                                <div id="divHeader" runat="server" style="background: rgba(0, 0, 0, 0.05); padding: 5px; border-radius: 8px; margin-top: 3px;">
                                    <h5 class="media-heading"><%#Eval("Name").ToString()+":" %>
                                        <input class="btn btn-xs" style="background-color: #cbc8c833; color: #2196f3;" onclick='<%# "Response(" +Eval("Id") + ");" %>' id="btnCommentClick" type="button" value="<%=Resources.Resource.ReplyToComment %>" />
                                        <label style="font-size: 11px;" class="badge pull-left"><%#Eval("CreateDate","{0: dddd, dd MMMM yyyy - HH:mm}"+" - "+Eval("time").ToString()) %></label>
                                </div>
                                </h5>
                            <div>
                                <%#Eval("Text") %>
                            </div>
                                <div class="pull-left">
                                    <asp:PlaceHolder ID="plcLike" runat="server"></asp:PlaceHolder>
                                </div>
                                <asp:Label ID="lblId" runat="server" Visible="false" Text='<%# Eval("Id") %>'></asp:Label>
                                <asp:Repeater ID="RepeaterSlave" OnItemDataBound="RepeaterSlave_ItemDataBound" runat="server">
                                    <ItemTemplate>
                                        <div class="media" style="width: 100%">
                                            <asp:Label ID="lblAdminId" runat="server" Visible="false" Text='<%# Eval("AdminId") %>'></asp:Label>
                                            <asp:Label ID="lblId" runat="server" Visible="false" Text='<%# Eval("Id") %>'></asp:Label>
                                            <div id="divBody" runat="server" class="media-body" style="border: 1px solid #ddd; margin: 12px 26px 0 0; border-radius: 5px;">
                                                <div id="divHeader" runat="server" style="background: rgba(0, 0, 0, 0.05); padding: 5px; border-radius: 8px; margin-top: 3px;">
                                                    <h5 class="media-heading"><%#Eval("Name").ToString()+" : " %>
                                                        <label style="font-size: 11px;" class="badge pull-left"><%#Eval("CreateDate","{0: dddd, dd MMMM yyyy - HH:mm}"+" - "+Eval("time").ToString()) %></label>
                                                    </h5>
                                                </div>
                                                <div>
                                                    <%#Eval("Text") %>
                                                </div>
                                                <div class="pull-left">
                                                    <asp:PlaceHolder ID="plcLike" runat="server"></asp:PlaceHolder>

                                                </div>


                                            </div>
                                        </div>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                        </div>

                        <hr />
                    </ItemTemplate>
                </asp:Repeater>
                <%--  <hr />--%>



                <input type="hidden" id="ParentID" name="user" value="0" />
                <div class="panel-body" style="overflow: hidden; clear: both">
                    <div class="form-horizontal">
                        <div class="form-group" style="overflow: hidden">
                            <div class="col-sm-2 col-md-2"></div>
                            <div class="col-sm-10 col-md-10">
                                <asp:Label ID="lblName3" runat="server" Text=""></asp:Label>
                                <span id="lblName"></span>
                            </div>
                        </div>
                         <div class="form-group" id="divmessage" runat="server" visible="false">
                            <span style="width:100%;text-align: center;color: #f0731a;" class="col-sm-2 control-label">ورود مشخصات الزامی نیست،اما در صورت نیاز به دریافت پاسخ ، موبایل یا ایمیل خود را وارد کنید</span>
                           
                        </div>
                        <div class="form-group">
                            <label for="inputEmail3" class="col-sm-2 control-label"><%=Resources.Resource.Name %> :</label>
                            <div class="col-sm-10">
                                <input id="txtName" placeholder="<%=Resources.Resource.Name %>" class="form-control" type="text" />
                            </div>
                        </div>
                        <div class="form-group">
                            <label for="inputEmail3" class="col-sm-2 control-label"><%=Resources.Resource.Email %> :</label>
                            <div class="col-sm-10">
                                <input id="txtEmail" placeholder="<%=Resources.Resource.Email %>" class="form-control" type="text" />
                                <span id="ValidationEmail" style="display: none">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label for="inputPassword3" class="col-sm-2 control-label"><%=Resources.Resource.Text %> :</label>
                            <div class="col-sm-10">
                                <textarea class="form-control" id="txtTextComment" rows="4" cols="50"></textarea>

                            </div>
                        </div>
                          <div class="form-group">
                                <div class="col-sm-10" style="direction:rtl">
                                  <asp:CheckBox ID="chIsPrivate" class="col-sm-2 control-label" runat="server" Visible="false"  />
                                   <label style="text-align: right;margin-right: -20px;display:none" class="col-sm-8 control-label"><%=Resources.Resource.IsPrivate %> </label>
                                  </div>
                              </div>

                        <div class="form-group">
                            <div class="col-sm-offset-2 col-sm-10 text-center">

                                <input id="btnSubmitComment" onclick="SaveCommnt(<%=TableId %>,<%=TypeTable %>,<%=UserId %>,<%=AdminId %>,<%=IsShowDescription==null?0:((bool)IsShowDescription)?1:0 %>)" type="button" style="background-color: #2196f3b3; color: white;" class="btn" value="<%=Resources.Resource.SubmitComment %>" />
                                <span style="color: forestgreen" id="CommentMsg"></span>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>

