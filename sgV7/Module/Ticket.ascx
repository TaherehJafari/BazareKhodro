<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Ticket.ascx.cs" Inherits="Module_Ticket" %>
<%@ Register Src="~/Module/Like.ascx" TagPrefix="uc1" TagName="Like" %>
<%@ Register Src="~/Module/TicketAdd.ascx" TagPrefix="uc1" TagName="TicketAdd" %>
<%@ Register Src="~/Module/Login.ascx" TagPrefix="uc1" TagName="Login" %>
<%@ Register Src="~/Module/Registration.ascx" TagPrefix="uc1" TagName="Registration" %>

<script src="/Themes/Public/scripts-main/Validations.js"></script>
<link href='<%=ResolveUrl("~/Themes/Public/Paging/TicketFrequently.css")%>' rel="stylesheet" />
<style>
    h1 {
        font-size: 17px !important;
        margin-top: 2px;
    }
</style>
<script type="text/javascript">
    function postRefId(refIdValue) {
        var form = document.createElement("form");
        form.setAttribute("method", "POST");
        form.setAttribute("action", "https://bpm.shaparak.ir/pgwchannel/startpay.mellat");
        form.setAttribute("target", "_self");
        var hiddenField = document.createElement("input");
        hiddenField.setAttribute("name", "RefId");
        hiddenField.setAttribute("value", refIdValue);
        form.appendChild(hiddenField);
        document.body.appendChild(form);
        form.submit();
        document.body.removeChild(form);
    }

    function postTejId(ordValue, paiceValue, merchantId, revertVale) {
        var form = document.createElement("form");
        form.setAttribute("method", "POST");
        form.setAttribute("action", "https://pg.tejaratbank.net/paymentGateway/page");
        form.setAttribute("target", "_self");
        var hiddenField = document.createElement("input");
        hiddenField.setAttribute("name", "amount");
        hiddenField.setAttribute("value", ordValue);

        var hiddenFieldUrl = document.createElement("input");
        hiddenFieldUrl.setAttribute("name", "paymentId");
        hiddenFieldUrl.setAttribute("value", paiceValue);

        var hiddenFieldUrl = document.createElement("input");
        hiddenFieldUrl.setAttribute("name", "merchantId");
        hiddenFieldUrl.setAttribute("value", merchantId);

        var hiddenFieldUrl = document.createElement("input");
        hiddenFieldUrl.setAttribute("name", "revertURL");
        hiddenFieldUrl.setAttribute("value", revertVale);

        form.appendChild(hiddenField);
        form.appendChild(hiddenFieldUrl);
        document.body.appendChild(form);
        form.submit();
        document.body.removeChild(form);
    }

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
                }
                return;
            }
            , error: function (e) {
                alert(JSON.parse(e.responseText).Message)
            }
        });
    });

    function CloseOpration() {
        $("#<%= divTicketAdd.ClientID %>").css("display", "none");
    }

    <%--function fResponse(Id) {
        let module = await import('/modules/my-module.js');
        $("#<%= divTicketAdd.ClientID %>").css("display", "inline");
        document.getElementById("#<%= divTicketAdd.ClientID %>").scrollIntoView();
    }--%>
</script>
<style>
    .TicketAdd-pg {
        background-color: #eee;
        width: 100%;
        padding: 15px;
        margin-bottom: 15px;
        border-radius: 10px;
    }
</style>
<asp:UpdatePanel ID="UpdatePanel" runat="server">
    <ContentTemplate>
        <h1>
            <asp:Label runat="server" ID="lblSectionTitle" Visible="false"></asp:Label>
        </h1>
        <div class="media col-md-12 noPad">
            <div class="col-md-12 noPad scroll-wrapper">
                <table class="table table-bordered">
                    <thead style="background-color: #7987a2; color: #fff; text-shadow: 1px 1px 1px #000; font-size: 15px;">
                        <tr>
                            <th>
                                <asp:Label runat="server" ID="Label1" Text="<%$Resources:Resource, CreateDate %>"></asp:Label></th>
                            <th>
                                <asp:Label runat="server" ID="Label7" Text="<%$Resources:Resource, Title %>"></asp:Label></th>
                            <th>
                                <asp:Label runat="server" ID="Label9" Text="<%$Resources:Resource, Part %>"></asp:Label></th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr>
                            <td>
                                <asp:Label runat="server" ID="lblDate"></asp:Label></td>
                            <td>
                                <h1>
                                    <asp:Label runat="server" ID="lblSubject"></asp:Label></h1>
                            </td>
                            <td>
                                <asp:Label runat="server" ID="lblSection"></asp:Label></td>
                        </tr>
                    </tbody>
                </table>
            </div>
            <div class="col-md-12 page-content noPad">
                <h3 class="answer-title">پاسخ ها
                </h3>
                <div id="divBody" runat="server">
                    <asp:HiddenField ID="hfId" runat="server" />
                    <%--<input class="btn btn-xs" style="background-color: #80808033; color: #dc0909; border: 1px solid #dc0909;" onclick="fResponse();"
                            id="btnCommentClick" type="button" value="<%=Resources.Resource.Reply %>" />--%>
                    <div class="col-md-12 col-sm-12 col-xs-12 body-comment noPad" style="border-top: 0px">
                        <div class="col-md-1 col-sm-1 col-xs-2 noPad">
                            <img src="../Themes/Public/Paging/images/user.jpg" class="img-responsive user-img" />
                        </div>
                        <div class="col-md-11 col-sm-11 col-xs-10">
                            <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                                <strong>
                                    <asp:Label ID="lblFullName" runat="server"></asp:Label>
                                </strong>
                                <span class="badge-span">کاربر</span>
                            </div>
                            <div class="col-md-12 col-sm-12 col-xs-12 noPad like-comment">
                                <asp:PlaceHolder ID="plcLike" runat="server"></asp:PlaceHolder>
                                <div class="comment-reply">
                                    <i class="fa fa-reply" aria-hidden="true"></i>
                                    <asp:Button ID="btnMainReply" OnClick="btnMainReply_Click" runat="server" Text="پاسخ دادن" />
                                </div>
                            </div>
                            <div id="TicketDetailMessage" class="col-md-12 col-sm-12 col-xs-12 noPad TicketDetailMessage">
                                <span>
                                    <asp:Label ID="txtTickContent" runat="server"></asp:Label></span>
                            </div>
                            <div id="divAudio" class="col-md-12 col-sm-12 col-xs-12 divAudio" runat="server">
                                <div class="TicketDetailMainLable">فایل صوتی </div>
                                <div class="TicketDetailMainValue">
                                    <audio runat="server" id="auVoice" controls=""></audio>
                                </div>
                            </div>
                            <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                                <a runat="server" id="aDownload" download class="download">دانلود فایل ضمیمه</a>
                            </div>
                        </div>
                    </div>
                </div>
                <asp:Label ID="lblReceiverUserId" runat="server" Visible="false"></asp:Label>
                <asp:Repeater ID="RepeaterMaseter" runat="server" OnItemDataBound="RepeaterMaseter_ItemDataBound">
                    <ItemTemplate>
                        <div class="media" style="width: 100%">
                            <asp:HiddenField ID="hfId" Value='<%# Eval("Id") %>' runat="server" />
                            <asp:HiddenField ID="hfReceiverUserId" Value='<%# Eval("ReceiverUserId") %>' runat="server" />
                            <div id="divBody" runat="server" class="col-md-11 col-md-12 col-xs-12 noPad pull-left">
                                <div class="col-md-12 col-sm-12 col-xs-12 body-comment noPad">
                                    <div class="col-md-1 col-sm-1 col-xs-2 noPad">
                                        <asp:Image ID="imgUser" runat="server" CssClass="img-responsive user-img" ImageUrl="../Themes/Public/Paging/images/user.jpg" />
                                        <asp:Image ID="imgAdmin" runat="server" CssClass="img-responsive manager-img" ImageUrl="~/Themes/Public/Paging/images/manager.jpeg" />
                                    </div>
                                    <div class="col-md-11 col-sm-11 col-xs-10">
                                        <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                                            <strong>
                                                <%# Eval("Name").ToString() == string.Empty ? (Eval("ReceiverUserId").ToString() == "0" ? "" : "مدیریت") : Eval("Name").ToString() %> 
                                            </strong>
                                            <span style='<%# Eval("Name").ToString()==string.Empty ? (Eval("ReceiverUserId").ToString() ==  "0" ? "display:inline;": "display:none;") : "display:inline;" %>' class="badge-span">کاربر</span>
                                        </div>
                                        <div class="col-md-12 col-sm-12 col-xs-12 noPad like-comment">
                                            <asp:PlaceHolder ID="plcLike" runat="server"></asp:PlaceHolder>
                                            <div class="date-comment">
                                                <i class="fa fa-calendar-alt"></i>
                                                <%#Eval("CreateDate","{0: dddd, dd MMMM yyyy - HH:mm}") %>
                                            </div>
                                            <div class="comment-reply" runat="server" visible='<%# Convert.ToBoolean(Eval("admRepDisplay")) %>'>
                                                <i class="fa fa-reply" aria-hidden="true"></i>
                                                <asp:Button ID="btnReply" OnClick="btnReply_Click" runat="server" Text="پاسخ" />
                                            </div>
                                        </div>
                                        <div class="col-md-12 col-sm-12 col-xs-12 noPad TicketDetailMessage" runat="server" visible='<%# Convert.ToBoolean(Eval("admRepDisplay")) %>'>
                                            <%#Eval("TickContent") %>
                                        </div>
                                        <div id="divAudio" visible='<%#Convert.ToBoolean(Eval("HasFile")) %>' class="col-md-12 col-sm-12 col-xs-12 divAudio" runat="server">
                                            <div class="col-md-12 col-sm-12 col-xs-12 noPad" runat="server" visible='<%# Convert.ToBoolean(Eval("admRepDisplay")) %>'>
                                                <div class="TicketDetailMainLable">فایل صوتی </div>
                                                <div class="TicketDetailMainValue">
                                                    <audio runat="server" id="auVoice" src='<%#"../Upload/FileUpload/Ticket/" + Eval("AudioName").ToString() %>' controls=""></audio>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-md-12 col-sm-12 col-xs-12 noPad" runat="server" visible='<%# Convert.ToBoolean(Eval("admRepDisplay")) %>'>
                                            <a visible='<%#(Eval("FileName") != DBNull.Value && Eval("FileName").ToString() != string.Empty) ? true : false %>' runat="server"
                                                id="aDownload" download class="download" href='<%#"~/Upload/FileUpload/Ticket/"+Eval("FileName").ToString() %>'>دانلود فایل ضمیمه
                                            </a>
                                        </div>
                                        <div class="col-md-12 col-sm-8 col-xs-12 noPad" runat="server" id="divPay" visible='<%# !Convert.ToBoolean(Eval("admRepDisplay")) %>'>
                                            <asp:HiddenField ID="HiddenField1" Value='<%#Eval("Id")%>' runat="server" />
                                            <asp:HiddenField ID="hfPTypeId" Value='<%#Eval("PriceId")%>' runat="server" />
                                            <div class="col-md-12 col-sm-12 col-xs-12 noPad" style="color: red; padding-bottom: 10px">
                                                مشاهده پاسخ نیازمند پرداخت هزینه به مبلغ 
                                        <asp:Label ID="lblPrice" runat="server" Text='<%# SplitMoney(Eval("Price").ToString())%> '></asp:Label>
                                                <asp:Label ID="lblPUnit" runat="server" Text='<%#Eval("PriceName")%>'></asp:Label>
                                                میباشد
                                            </div>
                                            <div class="form-inline" runat="server" id="divBank" visible='<%# (Eval("ReceiverUserId") != DBNull.Value && Session["UserId"] != null && Convert.ToInt32(Eval("ReceiverUserId")) != 0 && (Eval("ReceiverUserId").ToString() ==Session["UserId"].ToString()))? true:false %>'>
                                                انتخاب بانک :
                                        <asp:DropDownList ID="drpPayment" runat="server" DataTextField="Text" DataValueField="Id" CssClass="form-control form-group" Font-Size="13px" Style="min-width: 19%;">
                                        </asp:DropDownList>
                                                <asp:Button ID="btnPay" OnClick="btnPay_Click" CssClass="btn btn-success" runat="server" Text="پرداخت" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <asp:Repeater ID="RepeaterSlave" OnItemDataBound="RepeaterSlave_ItemDataBound" runat="server">
                                <ItemTemplate>
                                    <asp:HiddenField ID="hfReceiverUserId" Value='<%# Eval("ReceiverUserId") %>' runat="server" />
                                    <asp:HiddenField ID="hfDId" runat="server" Value='<%# Eval("Id") %>' />
                                    <div id="divBody" runat="server" class="col-md-10 col-sm-12 col-xs-12 noPad pull-left">
                                        <div class="col-md-12 col-sm-12 col-xs-12 body-comment noPad">
                                            <div class="col-md-1 col-sm-1 col-xs-2 noPad">
                                                <asp:Image ID="imgUser" runat="server" CssClass="img-responsive user-img" ImageUrl="../Themes/Public/Paging/images/user.jpg" />
                                                <asp:Image ID="imgAdmin" runat="server" CssClass="img-responsive manager-img" ImageUrl="../Themes/Public/Paging/images/manager.jpeg" />
                                            </div>
                                            <div class="col-md-11 col-sm-11 col-xs-10">
                                                <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                                                    <strong>
                                                        <%#Eval("Name").ToString()==string.Empty ? (Eval("ReceiverUserId").ToString() ==  "0" ? "" : "مدیریت") : Eval("Name").ToString() %>
                                                    </strong>
                                                    <span style='<%# Eval("Name").ToString()==string.Empty ? (Eval("ReceiverUserId").ToString() ==  "0" ? "display:inline;": "display:none;") : "display:inline;" %>' class="badge-span">کاربر</span>
                                                </div>
                                                <div class="col-md-12 col-sm-12 col-xs-12 noPad like-comment">
                                                    <asp:PlaceHolder ID="plcLike" runat="server"></asp:PlaceHolder>
                                                    <div class="date-comment">
                                                        <i class="fa fa-calendar-alt"></i>
                                                        <%#Eval("CreateDate","{0: dddd, dd MMMM yyyy - HH:mm}") %>
                                                    </div>
                                                    <div class="comment-reply" runat="server" visible='<%# Convert.ToBoolean(Eval("admRepDisplay")) %>'>
                                                        <i class="fa fa-reply" aria-hidden="true"></i>
                                                        <asp:Button ID="btnReply" OnClick="btnReply_Click" runat="server" Text="پاسخ" />
                                                    </div>
                                                </div>
                                                <div class="col-md-12 col-sm-12 col-xs-12 noPad TicketDetailMessage" runat="server" visible='<%# Convert.ToBoolean(Eval("admRepDisplay")) %>'>
                                                    <%#Eval("TickContent") %>
                                                </div>
                                                <div id="divAudio" visible='<%#Convert.ToBoolean(Eval("HasFile")) %>' class="col-md-12 col-sm-12 col-xs-12 divAudio" runat="server">
                                                    <div class="col-md-12 col-sm-12 col-xs-12 noPad" runat="server" visible='<%# Convert.ToBoolean(Eval("admRepDisplay")) %>'>
                                                        <div class="TicketDetailMainLable">فایل صوتی </div>
                                                        <div class="TicketDetailMainValue">
                                                            <audio runat="server" id="auVoice" src='<%#"../Upload/FileUpload/Ticket/" + Eval("AudioName").ToString() %>' controls=""></audio>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="col-md-12 col-sm-12 col-xs-12 noPad" visible='<%# Convert.ToBoolean(Eval("admRepDisplay")) %>'>
                                                    <a visible='<%#(Eval("FileName") != DBNull.Value && Eval("FileName").ToString() != string.Empty) ? true : false %>' runat="server"
                                                        id="aDownload" class="download" href='<%#"~/Upload/FileUpload/Ticket/"+Eval("FileName").ToString() %>'>دانلود فایل ضمیمه
                                                    </a>
                                                </div>
                                                <div class="col-md-12 col-sm-8 col-xs-12 noPad" runat="server" id="divPay" visible='<%# !Convert.ToBoolean(Eval("admRepDisplay")) %>'>
                                                    <asp:HiddenField ID="hfId" Value='<%#Eval("Id")%>' runat="server" />
                                                    <asp:HiddenField ID="hfPTypeId" Value='<%#Eval("PriceId")%>' runat="server" />
                                                    <div class="col-md-12 col-sm-12 col-xs-12 noPad" style="color: red; padding-bottom: 10px">
                                                        مشاهده پاسخ نیازمند پرداخت هزینه به مبلغ 
                                        <asp:Label ID="lblPrice" runat="server" Text='<%# SplitMoney(Eval("Price").ToString())%> '></asp:Label>
                                                        <asp:Label ID="lblPUnit" runat="server" Text='<%#Eval("PriceName")%>'></asp:Label>
                                                        میباشد
                                                    </div>
                                                    <div class="form-inline" runat="server" id="divBank" visible=<%# ((Eval("ReceiverUserId") != DBNull.Value) && (Session["UserId"] != null) && (Convert.ToInt32(Eval("ReceiverUserId")) != 0 )&& (Eval("ReceiverUserId").ToString() ==  Session["UserId"].ToString().Split('~')[0] ))? true:false %>>
                                                        انتخاب بانک :
                                        <asp:DropDownList ID="drpPayment" runat="server" DataTextField="Text" DataValueField="Id" CssClass="form-control form-group" Font-Size="13px" Style="min-width: 19%;">
                                        </asp:DropDownList>
                                                        <asp:Button ID="btnPay" OnClick="btnPay_Click" CssClass="btn btn-success" runat="server" Text="پرداخت" />
                                                    </div>
                                                </div>

                                            </div>
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>

                        </div>

                    </ItemTemplate>
                </asp:Repeater>

            </div>

            <%-- <div id="divBody" runat="server" class="media-body" style="border: 1px solid #ddd; border-radius: 5px; padding: 5px;">
                <div id="divHeader" runat="server" style="background: #9ee0d0; padding: 5px; border-radius: 5px;  border: 1px solid #ccc;">
                    <h5 class="media-heading">
                        <asp:Label ID="lblFullName" runat="server"></asp:Label>
                        <asp:HiddenField ID="hfId" runat="server" />
                        <input class="btn btn-xs" style="background-color: #80808033; color: #dc0909; border: 1px solid #dc0909;" onclick="fResponse();"
                            id="btnCommentClick" type="button" value="<%=Resources.Resource.Reply %>" />
                        <asp:Label ID="lblDate" runat="server" Style="font-size: 11px;" CssClass="badge pull-left"></asp:Label>
                    </h5>
                </div>
                <div class="panel-body col-md-12">
                    <div class="col-md-12 noPad" runat="server" id="dvSection">
                        <span><%=Resources.Resource.Part %> :</span>
                        <span>
                            <asp:Label ID="txtSectionNam" runat="server"></asp:Label></span>
                    </div>
                    <div class="col-md-12 noPad">
                        <span><%=Resources.Resource.Subject %>:</span>
                        <span>
                            <asp:Label ID="txtSubject" runat="server"></asp:Label>
                        </span>
                    </div>
                    <div id="TicketDetailMessage" class="col-md-12 noPad">
                        <span><%=Resources.Resource.Text %> :</span>
                        <span>
                            <asp:Label ID="txtTickContent" runat="server"></asp:Label></span>
                    </div>
                    <div class="col-md-12 noPad" style="position: absolute; left: 5px; top: 10px;">
                        <a runat="server" id="aDownload" download class="TicketDetailbtn pull-left" title="دانلود فایل"></a>
                    </div>
                    <div id="divAudio" class="col-md-12 noPad" runat="server">
                        <div class="TicketDetailMainLable">فایل صوتی </div>
                        <div class="TicketDetailMainValue">
                            <audio runat="server" id="auVoice" controls=""></audio>
                        </div>
                    </div>
                </div>
                <div class="pull-left">
                    <asp:PlaceHolder ID="plcLike" runat="server"></asp:PlaceHolder>
                </div>
            </div>--%>
            <%--<asp:Repeater ID="RepeaterSlave" OnItemDataBound="RepeaterSlave_ItemDataBound" runat="server">
                <ItemTemplate>
                    <div class="media col-md-12 noPad">
                        <asp:Label ID="lblReceiverUserId" runat="server" Visible="false" Text='<%# Eval("ReceiverUserId") %>'></asp:Label>
                        <asp:Label ID="lblId" runat="server" Visible="false" Text='<%# Eval("Id") %>'></asp:Label>
                        <div id="divBody" runat="server" class="media-body"
                            style="border: 1px solid #ddd; border-radius: 5px;">
                            <div id="divHeader" runat="server" style="background: #9ee0d0; padding: 5px; border-radius: 5px;  border: 1px solid #ccc;">
                                <h5 class="media-heading"><%#Eval("Name").ToString()+" : " %>
                                    <label style="font-size: 11px;" class="badge pull-left"><%#Eval("CreateDate","{0: dddd, dd MMMM yyyy - HH:mm}") %></label>
                                </h5>
                            </div>
                            <div style="padding: 10px;" id="divRep" runat="server" visible='<%# Convert.ToBoolean(Eval("admRepDisplay")) %>'>
                                <div class="col-md-12 noPad">
                                    <%#Eval("TickContent") %>
                                </div>
                                <div id="divAudio" runat="server" visible='<%# Convert.ToBoolean(Eval("HasFile")) %>'>
                                    <div class="TicketDetailMainLable">فایل صوتی </div>
                                    <div class="TicketDetailMainValue">
                                        <audio controls="" src='../Upload/FileUpload/Ticket/<%#Eval("AudioName")%>'></audio>
                                    </div>
                                </div>
                                <div class="pull-left">
                                    <asp:PlaceHolder ID="plcLike" runat="server"></asp:PlaceHolder>
                                </div>
                            </div>
                            <div class="panel-body col-md-12" runat="server" id="divPay" visible='<%# !Convert.ToBoolean(Eval("admRepDisplay")) %>'>
                                <asp:HiddenField ID="hfId" Value='<%#Eval("Id")%>' runat="server" />
                                <asp:HiddenField ID="hfPTypeId" Value='<%#Eval("PriceId")%>' runat="server" />
                                <div class="col-md-12 noPad">
                                    مشاهده پاسخ نیازمند پرداخت هزینه به مبلغ 
                                        <asp:Label ID="lblPrice" runat="server" Text='<%#Eval("Price")%> '></asp:Label>
                                    <asp:Label ID="lblPUnit" runat="server" Text='<%#Eval("PriceName")%>'></asp:Label>
                                    میباشد
                                </div>
                                <div class="form-inline" runat="server" id="divBank" visible='<%# (Eval("ReceiverUserId") != DBNull.Value && Convert.ToInt32(Eval("ReceiverUserId")) != 0 && (Eval("ReceiverUserId").ToString() == Session["UserId"].ToString()))? true:false %>'>
                                    انتخاب بانک :
                                        <asp:DropDownList ID="drpPayment" runat="server" DataTextField="Text" DataValueField="BankId" CssClass="form-control form-group" Font-Size="13px" Style="min-width: 19%;">
                                        </asp:DropDownList>
                                    <asp:Button ID="btnPay" OnClick="btnPay_Click" CssClass="btn btn-success" runat="server" Text="پرداخت" />
                                </div>
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>--%>
            <asp:Label ID="lblError" runat="server" Text="" CssClass="errororder"></asp:Label>
            <div id="divTicketAdd" runat="server" class="col-md-12 col-sm-12 col-xs-12 noPad TicketAddBottom">
                <uc1:TicketAdd runat="server" ID="ucTicketAdd" />
            </div>
    </ContentTemplate>
</asp:UpdatePanel>
