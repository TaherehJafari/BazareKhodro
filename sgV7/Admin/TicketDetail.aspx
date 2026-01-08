<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TicketDetail.aspx.cs" Inherits="Admin_TicketDetail" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <link href="../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admin/Js/jquery.blockUI.js"></script>
    <link href="../Themes/Public/css/Ticket.css" rel="stylesheet" />
    <script src="../Themes/Admin/Js/Grid.js" type="text/javascript"></script>
    <link href="../Themes/Admintheme/Styles/grd_details.css" rel="stylesheet" />
    <link href="../Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <link href="../Themes/Public/bootsnav-master/css/bootsnav.css" rel="stylesheet" />
    <script src="../Themes/Public/bootsnav-master/js/bootsnav.js"></script>
    <script src="../Themes/Public/scripts-main/jquery-2.2.0.min.js"></script>
    <link href="../Themes/Public/Paging/TicketAdd.css" rel="stylesheet" />
    <title></title>
	<style>
	#lblTickContent{
	width:100%!important}
	.TicketDetailMainValue{line-height: 1.5;text-align: justify;} </style>
    <script>
        let log = console.log.bind(console),
            id = val => document.getElementById(val),
            ul = id('ul'),
            gUMbtn = $("#gUMbtn"),
            stream,
            recorder,
            counter = 1,
            chunks,
            media;

        $(document).ready(function () {
            let mv = id('mediaVideo'),
                mediaOptions = {
                    audio: {
                        tag: 'audio',
                        type: 'audio/ogg',
                        ext: '.ogg',
                        gUM: { audio: true }
                    }
                };
            media = mediaOptions.audio;
            navigator.mediaDevices.getUserMedia(media.gUM).then(_stream => {
                stream = _stream;
                id('btns').style.display = 'inline-block';
                $("#start").removeAttr('disabled');
                recorder = new MediaRecorder(stream);
                recorder.ondataavailable = e => {
                    chunks.push(e.data);
                    if (recorder.state == 'inactive') makeLink();
                };
                log('got media successfully');
            }).catch(log);
        });

        function startClick(e) {
            if (e.classList.contains("recording")) {
                // stop recording
                recorder.stop();
                e.classList.remove("recording");
            } else {
                // start recording
                if (!recorder)
                    return;
                e.classList.add("recording");
                chunks = [];
                recorder.start();
            }
        }

        function makeLink() {
            let blob = new Blob(chunks, { type: media.type })
                , url = URL.createObjectURL(blob)
                , li = document.createElement('li')
                , mt = document.createElement(media.tag)
                , hf = document.createElement('a')
                ;
            mt.controls = true;
            mt.src = url;
            hf.id = "aVoiceDl";
            hf.href = url;
            hf.download = `${counter++}${media.ext}`;
            hf.innerHTML = '<img src="../Themes/Public/img/save.svg" width="35" height="35" style="margin-top: 5px;" title="دانلود" />';
            li.appendChild(mt);
            li.appendChild(hf);
            $("#ul").empty();
            $("#ul").append(li);
        }


        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function RefreshParent() {
            window.top.window.OnlyRefresh();
        }

        function fail(Msg) {
            success(Msg);
        }

        function ChangeMetaTag() {
            $("#divMetaTagEdit").css('display', 'inline');
            $("#divMetaTag").css('display', 'none');
        }

        function HideMetaTag() {
            $("#divMetaTagEdit").css('display', 'none');
            $("#divMetaTag").css('display', 'inline');
        }

        function ChangeTitle(btn) {
            btn.parentNode.style.display = 'none';
            btn.parentNode.nextElementSibling.style.display = 'inline';
        }

        function DeleteMsg() {
            if (confirm('آیا برای حذف مطمئن هستید؟') == true)
                return true;
            else
                return false;
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:Panel ID="PanelGrid" runat="server">
            <div align="right" dir="rtl" style="font-family: tahoma; font-size: 9pt; float: right">
                <div class="col-xs-12">
                    <table class="GridStyleDetails" style="margin-bottom: 15px; margin-top: 15px;">
                        <tr>
                            <th>
                                <asp:Label runat="server" ID="Label6" Text="تاریخ ایجاد"></asp:Label></th>
                            <th>
                                <asp:Label runat="server" ID="Label7" Text="عنوان"></asp:Label></th>
                            <th>
                                <asp:Label runat="server" ID="Label8" Text="الویت"></asp:Label></th>
                            <th>
                                <asp:Label runat="server" ID="Label10" Text="وضعیت"></asp:Label></th>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label runat="server" ID="lblDate"></asp:Label>
                            </td>
                            <td>
                                <asp:Label runat="server" ID="lblSubject"></asp:Label>
                            </td>
                            <td>
                                <asp:Label runat="server" ID="lblPriority"></asp:Label></td>
                            <td>
                                <asp:Label runat="server" ID="lblstatus"></asp:Label></td>
                        </tr>
                    </table>
                </div>
                <div class="col-xs-12">
                    <div id="divMetaTag" class="col-xs-12" style="display: inline; background: #eee; margin-bottom: 10px; padding: 10px 10px 0; font-weight: bold; border: 1px solid #ccc; border-radius: 5px;">
                        <div class="col-xs-3">
                            <span>عنوان:</span>
                            <asp:Label ID="lblTitle" runat="server" Text=""></asp:Label>
                        </div>
                        <div class="col-xs-3">
                            <span>متاتگ:</span>
                            <asp:Label ID="lblMetaTag" runat="server" Text=""></asp:Label>
                        </div>
                        <div class="col-xs-3">
                            <input id="btnChangeMetaTag" type="button" value="تغییر" title="تغییر" onclick="ChangeMetaTag();" class="btn btn-info btn-sm" style="position: relative; top: -6px;" />
                        </div>
                    </div>
                    <div id="divMetaTagEdit" class="col-xs-12" style="display: none; background: #eee; padding: 10px 10px 0; font-weight: bold; border: 1px solid #ccc; border-radius: 5px;">
                        <div class="col-xs-5">
                            <span>عنوان:</span>
                            <asp:TextBox ID="txtTitle" runat="server" class="form-control input-sm form-group" Style="width: auto; display: inline-block;"></asp:TextBox>
                        </div>
                        <div class="col-xs-5">
                            <span>متاتگ:</span>
                            <asp:TextBox ID="txtMetaTag" runat="server" class="form-control input-sm form-group" Style="width: auto; display: inline-block;"></asp:TextBox>
                        </div>
                        <div class="col-xs-2">
                            <asp:Button ID="btnSaveMeta" runat="server" Text="ذخیره" OnClick="btnSaveMeta_Click" class="btn btn-success btn-sm" />
                        </div>
                        <asp:Label ID="lblError" ForeColor="Red" runat="server" Text=""></asp:Label>
                    </div>
                </div>

                <div class="col-xs-12">
                    <div id="divMainTicket" class="col-xs-12" style="display: inline; background: #eee; padding: 10px 10px 0; border: 1px solid #ccc; border-radius: 5px;">
                        <div class="TicketDetailInner col-xs-12" style="padding: 10px; border-color: transparent !important; border-width: 0px;">
                            <div class="col-xs-12" style="padding: 0; margin-bottom: 10px;">
                                <div id="divTitletxt" class="col-xs-12" style="padding: 0px">
                                    <asp:Label runat="server" ID="Label9" Text="دسته بندی : "></asp:Label>
                                    <asp:Label runat="server" ID="lblSection"></asp:Label>
                                    <input id="btnChangeTitle" type="button" value="تغییر" onclick="ChangeTitle(this);" class="btn btn-info btn-sm" />
                                </div>
                                <div style="display: none; padding: 0px" id="divTitleDrp" class="col-xs-12">
                                    <span>دسته بندی : </span>
                                    <asp:DropDownList ID="drpType" CssClass="form-control input-sm form-group" runat="server" Style="width: auto; display: inline-block;">
                                    </asp:DropDownList>
                                    <asp:Button ID="btnSaveParent" runat="server" Font-Names="Tahoma"
                                        Text="ذخیره" OnClick="btnSaveParent_Click" class="btn btn-success btn-sm" />
                                </div>
                            </div>
                            <div class="col-xs-12" style="padding: 0px">
                                <div class="col-xs-12" style="padding: 0px">
                                    <asp:CheckBox Style="margin-right: 10px;" OnCheckedChanged="chbShowMain_CheckedChanged" ID="chbShowMain" runat="server" Text="نمایش" AutoPostBack="true" Checked='<%#Convert.ToBoolean(Eval("IsShow")) ==true %>' />
                                    <asp:CheckBox Style="margin-right: 10px;" OnCheckedChanged="chIsPrivateMain_CheckedChanged" ID="chIsPrivateMain" runat="server" Text="خصوصی" AutoPostBack="true" Checked='<%#Convert.ToBoolean(Eval("IsPrivate")) ==true %>' />
                                    <asp:CheckBox Style="margin-right: 10px;" OnCheckedChanged="chIsFrequentlyMain_CheckedChanged" ID="chIsFrequentlyMain" runat="server" Text="نمایش در سوالات متداول" AutoPostBack="true" Checked='<%#Convert.ToBoolean(Eval("IsFrequently")) ==true %>' />
                                </div>
                                <div class="col-xs-12" style="padding: 0px">
                                    <div class="col-xs-12" style="padding: 0px">
                                                        <div class="TicketDetailDetails col-xs-4" style="margin: 10px 0; padding-right: 10px">
										<img src="/upload/Image/small/user.jpg" class="img-cricle" style="width: 19%;
float: inherit;">
                                            <div class="TicketDetailMainLableTop">ایجاد کننده :</div>
											<br/>
                                             <div class="TicketDetailMainValue" style="background-color: yellow;
border: solid 1px yellow;
">
                                                <asp:Label ID="lblTName" runat="server" Text=""></asp:Label>
                                            </div>
                                        </div>
                                        <div class="TicketDetailDetails col-xs-4" style="margin: 10px 0; padding-right: 10px">
                                            <div class="TicketDetailMainLableTop">تاریخ ایجاد : </div>
												<br/>
                                            <div class="TicketDetailMainValue">
                                                <asp:Label ID="lblCreateDate" runat="server" Text=""></asp:Label>
                                            </div>
                                        </div>
                                        <div class="TicketDetailDetails col-xs-4" style="margin: 10px 0; padding-right: 10px">
                                            <div class="TicketDetailMainLableTop">کد رهگیری : </div>
											<br/>
                                            <div class="TicketDetailMainValue">
                                                <asp:Label ID="lblTrackingCod" runat="server" Text=""></asp:Label>
                                            </div>
                                        </div>
                                        <div id="TicketDetailMessage" class="col-xs-12" style="padding: 0px">
                                            <div class="TicketDetailMainLableTop" >متن </div>
											<br/>
                                            <div class="TicketDetailMainValue" style="width:100%!important">
                                                <asp:Label ID="lblTickContent" runat="server" Text=""></asp:Label>
                                            </div>
                                        </div>
                                        <div class="col-xs-12" style="padding: 15px 10px 0" id="divAudio" runat="server">
                                            <div class="TicketDetailMainLableTop">فایل صوتی </div>
                                            <div class="TicketDetailMainValue">
                                                <audio runat="server" id="auVoice" controls=""></audio>
                                            </div>
                                        </div>
                                        <div id="TicketDetailAttach" class="col-xs-12" style="padding: 0px">
                                            <div id="divFileName" runat="server">
                                                <asp:Button ID="btnDownload" CssClass="TicketDetailbtn" runat="server"
                                                    OnClick="btnDownload_Click" />
                                            </div>
                                        </div>
                                        <asp:Button ID="btnReply" OnClick="btnMainReply_Click" runat="server" Text="پاسخ" CssClass="SendTicketBtn" Font-Names="Tahoma" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="TicketDetailMain col-xs-12">
                        <asp:Repeater ID="repTicketDetail" runat="server" OnItemDataBound="repTicketDetail_ItemDataBound">
                            <HeaderTemplate>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <div class="TicketDetailInner col-xs-12" style="padding: 10px;">
                                    <div class="col-xs-12" style="padding: 0; margin-bottom: 10px;">
                                        <div class="col-xs-11" style="padding: 0px">
                                            <div id="divTitletxt" class="col-xs-12" style="padding: 0px">
                                                <asp:Label runat="server" ID="Label9" Text="دسته بندی : "></asp:Label>
                                                <asp:Label runat="server" ID="lblSection" Text='<%#Eval("TitleName")%>'></asp:Label>
                                                <input id="btnChangeTitle" type="button" value="تغییر" onclick="ChangeTitle(this);" class="btn btn-info btn-sm" />
                                            </div>
                                            <div style="display: none; padding: 0px" id="divTitleDrp" class="col-xs-12">
                                                <span>دسته بندی : </span>
                                                <asp:DropDownList ID="drpType" CssClass="form-control input-sm form-group" runat="server" Style="width: auto; display: inline-block;">
                                                </asp:DropDownList>
                                                <asp:HiddenField runat="server" ID="hfTitleId" Value='<%#Eval("TitleId")%>' />
                                                <asp:HiddenField runat="server" ID="hfId1" Value='<%#Eval("Id")%>' />
                                                <asp:Button ID="btnSave" runat="server" Font-Names="Tahoma"
                                                    Text="ذخیره" OnClick="btnSave_Click" class="btn btn-success btn-sm" />
                                            </div>
                                        </div>
                                        <div class="col-xs-1" style="padding: 0px">
                                            <asp:ImageButton ID="imgBtnDelete" CommandArgument='<%#Eval("Id")%>' ImageUrl="~/Themes/Admintheme/Image/Grid/deletet.png"
                                                OnClientClick="javascript:return DeleteMsg()" OnClick="imgBtnDelete_Click" runat="server" />
                                        </div>
                                    </div>
                                    <div class="col-xs-12" style="padding: 0px">
                                        <div class="col-xs-12" style="padding: 0px">
                                            <asp:HiddenField runat="server" ID="hfId" Value='<%#Eval("Id")%>' />
                                            <asp:CheckBox Style="margin-right: 10px;" OnCheckedChanged="chbShow_CheckedChanged" ID="chbShow" runat="server" Text="نمایش" AutoPostBack="true" Checked='<%#Convert.ToBoolean(Eval("IsShow")) ==true %>' />
                                            <asp:CheckBox Style="margin-right: 10px;" OnCheckedChanged="chIsPrivate_CheckedChanged" ID="chIsPrivate" runat="server" Text="خصوصی" AutoPostBack="true" Checked='<%#Convert.ToBoolean(Eval("IsPrivate")) ==true %>' />
                                            <asp:CheckBox Style="margin-right: 10px;" OnCheckedChanged="chIsFrequently_CheckedChanged" ID="chIsFrequently" runat="server" Text="نمایش در سوالات متداول" AutoPostBack="true" Checked='<%#Convert.ToBoolean(Eval("IsFrequently")) ==true %>' />
                                        </div>
                                        <div class="col-xs-12" style="padding: 0px">
                                            <div class="col-xs-12" style="padding: 0px">
                                                <div class="TicketDetailDetails col-xs-4" style="margin: 10px 0; padding-right: 10px">
                                                    <div class="TicketDetailMainLableTop">ایجاد کننده :</div>
														<br/>
                                                    <div class="TicketDetailMainValue"><%#Eval("Tname")%> </div>
                                                </div>
                                                <div class="TicketDetailDetails col-xs-4" style="margin: 10px 0; padding-right: 10px">
                                                    <div class="TicketDetailMainLableTop">تاریخ ایجاد : </div>
														<br/>
                                                    <div class="TicketDetailMainValue"><%#Eval("CreateDate")%> </div>
                                                </div>
                                                <div class="TicketDetailDetails col-xs-4" style="margin: 10px 0; padding-right: 10px">
                                                    <div class="TicketDetailMainLableTop">کد رهگیری : </div>
														<br/>
                                                    <div class="TicketDetailMainValue"><%#Eval("TrackingCod").ToString()!=""? Eval("TrackingCod"):"-" %> </div>
                                                </div>
                                            </div>
                                            <div id="TicketDetailMessage" class="col-xs-12" style="padding: 0px;width:96%!important">
                                                <div class="TicketDetailMainLableTop">متن </div>
													<br/>
                                                <div class="TicketDetailMainValue"  style="width:100%!important"><%#Eval("TickContent")%>  </div>
                                            </div>
                                            <div class="col-xs-12" style="padding: 15px 10px 0" id="divAudio" runat="server" visible='<%# Convert.ToBoolean(Eval("HasFile")) %>'>
                                                <div class="TicketDetailMainLableTop">فایل صوتی </div>
                                                <div class="TicketDetailMainValue">
                                                    <audio controls="" src='../Upload/FileUpload/Ticket/<%#Eval("AudioName")%>'></audio>
                                                </div>
                                            </div>
                                            <div id="TicketDetailAttach" class="col-xs-12" style="padding: 0px">
                                                <div id="Div1" runat="server" visible='<%# Eval("FileName").ToString() != ""?true:false %>'>
                                                    <asp:Button ID="btnDownload" CommandArgument='<%#Eval("FileName") %>' CommandName='<%#Eval("FileName") %>' CssClass="TicketDetailbtn" runat="server"
                                                        OnClick="btnDownload_Click" />
                                                </div>
                                            </div>
                                            <asp:Button ID="btnReply" OnClick="btnReply_Click" runat="server" Text="پاسخ" CssClass="SendTicketBtn" Font-Names="Tahoma" />
                                        </div>
                                    </div>
                                    <asp:Repeater ID="RepeaterSlave" OnItemDataBound="RepeaterSlave_ItemDataBound" runat="server">
                                        <ItemTemplate>
                                            <div id="divBody" runat="server" class="media-body" style="border: 1px solid #ddd; margin: 12px 26px 0 0; border-radius: 5px;">
                                                <asp:HiddenField ID="hfReceiverUserId" Value='<%# Eval("ReceiverUserId") %>' runat="server" />
                                                <asp:Label ID="lblId" runat="server" Visible="false" Text='<%# Eval("Id") %>'></asp:Label>
                                                <div class="col-xs-12" style="padding: 0px">
                                                    <div class="col-xs-11" style="padding: 0px">
                                                        <asp:HiddenField runat="server" ID="hfId" Value='<%#Eval("Id")%>' />
                                                        <asp:CheckBox Style="margin-right: 10px;" OnCheckedChanged="chbShow_CheckedChanged" ID="chbShow" runat="server" Text="نمایش" AutoPostBack="true" Checked='<%#Convert.ToBoolean(Eval("IsShow")) ==true %>' />
                                                        <asp:CheckBox Style="margin-right: 10px;" OnCheckedChanged="chIsPrivate_CheckedChanged" ID="chIsPrivate" runat="server" Text="خصوصی" AutoPostBack="true" Checked='<%#Convert.ToBoolean(Eval("IsPrivate")) ==true %>' />
                                                        <asp:CheckBox Style="margin-right: 10px;" OnCheckedChanged="chIsFrequently_CheckedChanged" ID="chIsFrequently" runat="server" Text="نمایش در سوالات متداول" AutoPostBack="true" Checked='<%#Convert.ToBoolean(Eval("IsFrequently")) ==true %>' />
                                                    </div>
                                                    <div class="col-xs-1" style="padding: 0px">
                                                        <asp:ImageButton ID="imgBtnDeleteInner" CommandArgument='<%#Eval("Id")%>' ImageUrl="~/Themes/Admintheme/Image/Grid/deletet.png"
                                                            OnClientClick="javascript:return DeleteMsg()" OnClick="imgBtnDelete_Click" runat="server" />
                                                    </div>
                                                </div>
                                                <div class="col-xs-12" style="padding: 0px">
                                                                               <div class="col-xs-12" style="padding: 0px">
													<img src="/upload/Image/small/manager.jpeg" class="img-cricle" style="width: 7%;
float: inherit;">
                                                        <div class="TicketDetailDetails col-xs-3" style="margin: 10px 0; padding-right: 10px">
														
                                                            <div class="TicketDetailMainLableTop">ایجاد کننده :</div>
															<br>
                                                            <div class="TicketDetailMainValue"  style="background-color: #a7cfa7;
border: solid 1px #a7cfa7;"><%#Eval("Tname")%> </div>
                                                        </div>
                                                        <div class="TicketDetailDetails col-xs-3" style="margin: 10px 0; padding-right: 10px">
                                                            <div class="TicketDetailMainLableTop">تاریخ ایجاد : </div>
																	<br/>
                                                            <div class="TicketDetailMainValue"><%#Eval("CreateDate")%> </div>
                                                        </div>
                                                        <div class="TicketDetailDetails col-xs-3" style="margin: 10px 0; padding-right: 10px">
                                                            <div class="TicketDetailMainLableTop">کد رهگیری : </div>
																	<br/>
                                                            <div class="TicketDetailMainValue"><%#Eval("TrackingCod").ToString()!=""? Eval("TrackingCod"):"-" %> </div>
                                                        </div>
                                                    </div>
                                                    <div id="TicketDetailMessage" class="col-xs-12" style="padding-right: 0px;width: 99%!important;">
                                                        <div class="TicketDetailMainLableTop">متن </div>
														<br/>
                                                        <div class="TicketDetailMainValue" style="width:100%!important"><%#Eval("TickContent")%>  </div>
                                                    </div>
                                                    <div class="col-xs-12" style="padding: 15px 10px 0" id="divAudio" runat="server" visible='<%# Convert.ToBoolean(Eval("HasFile")) %>'>
                                                        <div class="TicketDetailMainLableTop">فایل صوتی </div>
                                                        <div class="TicketDetailMainValue">
                                                            <audio controls="" src='../Upload/FileUpload/Ticket/<%#Eval("AudioName")%>'></audio>
                                                        </div>
                                                    </div>
                                                    <div id="TicketDetailAttach" class="col-xs-12" style="padding: 0px;width: unset !important;">
                                                        <div id="Div1" runat="server" visible='<%# Eval("FileName").ToString() != ""?true:false %>'>
                                                            <asp:Button ID="btnDownload" CommandArgument='<%#Eval("FileName") %>' CommandName='<%#Eval("FileName") %>' CssClass="TicketDetailbtn" runat="server"
                                                                OnClick="btnDownload_Click" />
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
                </div>
        </asp:Panel>
        <div id="divTicketAdd" runat="server" visible="false" class="col-xs-12">
            <asp:HiddenField ID="hfSPId" runat="server" />
            <table style="width: 100%; float: right; direction: rtl">
                <tr>
                    <td>
                        <asp:Label ID="Label1" runat="server" Text="نام"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtName" CssClass="input form-control form-group" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label2" runat="server" Text="عنوان"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtsubject" CssClass="input form-control form-group" runat="server" Enabled="false"></asp:TextBox>
                    </td>
                </tr>
                <tr runat="server" visible="false" id="Subject">
                    <td>
                        <asp:Label ID="Label3" runat="server" Text="بخش"></asp:Label>
                    </td>
                    <td>
                        <asp:DropDownList ID="drpTitle" CssClass="input form-control form-group" runat="server"></asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label4" runat="server" Text="الویت"></asp:Label>
                    </td>
                    <td>
                        <asp:DropDownList ID="drpPriority" CssClass="input form-control form-group" runat="server" Enabled="false"></asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label5" runat="server" Text="پیام"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtContent" runat="server" CssClass="form-control form-group" TextMode="MultiLine"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">کاربر گرامی شما میتوانید بجای نوشتن توضیحات با فشردن علامت میکروفن توضیحات خود را به صورت فایل صوتی ضبط نموده و سپس مجددا با فشردن علامت میکروفن توضیحات خود را ذخیره نمایید.
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <div id="btns" style="display: inline-block;">
                            <img id="record" src="../Themes/Public/img/mic128.png" onclick="startClick(this);">
                        </div>
                        <div style="display: inline-block;">
                            <form method="post" id="frmV" enctype="multipart/form-data">
                                <ul class="list-unstyled" id="ul"></ul>
                            </form>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td>فایل: </td>
                    <td>
                        <asp:FileUpload ID="FileUpload" runat="server" CssClass="form-control form-group" />
                    </td>
                </tr>
                <tr>
                    <td>نام فایل</td>
                    <td>
                        <asp:TextBox runat="server" CssClass="form-control form-group" ID="txtTitleFileUpload" ToolTip="" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:CheckBox runat="server" ID="chIsPrivate" CssClass="form-group" />
                    </td>
                    <td>
                        <div>سوال خصوصی</div>
                    </td>

                </tr>
                <tr>
                    <td>
                        <asp:CheckBox runat="server" onchange="SetPrice();" ID="chbHasPrice" />
                    </td>
                    <td>
                        <div>نمایش پاسخ مشمول هزینه میباشد</div>
                    </td>
                    <td>
                        <p id="pAnsPrice" style="display: none">
                            مبلغ :
                        <asp:TextBox ID="txtPrice" onkeyup="this.value=price(this.value);" runat="server"></asp:TextBox>
                        </p>
                    </td>
                </tr>
                <tr runat="server" id="tr1">
                    <td>
                        <asp:CheckBox runat="server" ID="chIsShow" />
                    </td>
                    <td>
                        <div>نمایش</div>
                    </td>
                </tr>
                <tr runat="server" id="tr2">
                    <td>
                        <asp:CheckBox runat="server" ID="chIsFrequently" />
                    </td>
                    <td>
                        <div>نمایش در سوالات متداول</div>
                    </td>
                </tr>
                <tr class=" form-group">
                    <td></td>
                    <td>
                        <button type="button" id="btnsubmit" onclick="SaveVoice(event);" class="btn btn-primary center-block">ثبت</button>
                        <asp:Button ID="btnsubmit2" runat="server" Style="display: none" OnClick="btnSubmit_Click" ValidationGroup="SaveTicket"></asp:Button>
                        <%--<asp:Button runat="server" ID="btnsubmit" Font-Names="Tahoma"
                            Text="ثبت" OnClick="btnSubmit_Click" CssClass="but1 btn btn-success" />--%>
                    </td>
                </tr>
            </table>
        </div>
        <asp:HiddenField ID="hfFileName" runat="server"></asp:HiddenField>
        <asp:HiddenField ID="ddd" runat="server"></asp:HiddenField>
    </form>
    <script type="text/javascript">
        function SaveVoice(e) {
            $("#<%=hfFileName.ClientID %>").val('');
            var aVoiceDl = document.getElementById("aVoiceDl");
            if (aVoiceDl != null) {
                var d = new Date();
                var name = d.toLocaleString().replace(',', '').replace(/ /g, '').replace(/\//g, '').replace(/:/g, '') + d.getMilliseconds().toString();

                var xhttp;
                if (window.XMLHttpRequest) {
                    // code for modern browsers
                    xhttp = new XMLHttpRequest();
                } else {
                    // code for IE6, IE5
                    xhttp = new ActiveXObject("Microsoft.XMLHTTP");
                }
                xhttp.onload = function () {

                }
                xhttp.onreadystatechange = function () {
                    if (this.readyState == 4 && this.status == 200) {
                        var reader = new FileReader();
                        reader.readAsDataURL(xhttp.response);
                        reader.onload = function (e) {
                            $("#<%=ddd.ClientID %>").val(e.target.result);
                            $("#<%=hfFileName.ClientID %>").val(name + '.ogg');
                            $("#<%=btnsubmit2.ClientID %>").click();
                        }
                    }
                };
                xhttp.open("GET", aVoiceDl.href, true);
                xhttp.responseType = 'blob';
                xhttp.send();
            }
            else {
                $("#<%=btnsubmit2.ClientID %>").click();
            }
        }

        function SetPrice() {
            if ($("#<%=chbHasPrice.ClientID %>").is(":checked")) {
                $("#pAnsPrice").css("display", "inline");
            }
            else {
                $("#pAnsPrice").css("display", "none");
                $("#<%=txtPrice.ClientID %>").val("");
            }
        }

        function price(p) {
            var re = new RegExp("[^\\d]", "g");
            p = p.replace(re, "");
            if (p == '')
                p2 = ''
            else {
                p = parseInt(p);
                p = '' + p
                var p2 = ''
                p = p.substr(0, 14)
                var j = 0
                for (var i = p.length - 1; i >= 0; i--) {
                    j++
                    p2 = p.charAt(i) + p2
                    if (j == 3 && i != 0) {
                        p2 = ',' + p2
                        j = 0
                    }
                }
            }
            return p2
        }
    </script>
</body>
</html>
