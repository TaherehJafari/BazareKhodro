<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TicketAdd.aspx.cs" Inherits="TicketAdd" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <link href="Themes/Public/bootsnav-master/css/bootsnav.css" rel="stylesheet" />
    <script src="Themes/Public/bootsnav-master/js/bootsnav.js"></script>
    <script src="Themes/Public/scripts-main/jquery-2.2.0.min.js"></script>
    <link href="Themes/Public/Paging/TicketAdd.css" rel="stylesheet" />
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
            hf.innerHTML = '<img src="Themes/Public/img/save.svg" width="35" height="35" style="margin-top: 5px;" title="دانلود" />';
            li.appendChild(mt);
            li.appendChild(hf);
            $("#ul").empty();
            $("#ul").append(li);
        }

    </script>
</asp:content>

<asp:content id="Content3" contentplaceholderid="ContentPlaceHolder2" runat="Server">
    <%--<asp:UpdatePanel ID="UpPnl1" runat="server">
        <ContentTemplate>--%>
            <div class="TicketAdd-pg container fullPage">
                <div id="divTicketAdd" class="col-md-12 noPad divTicketAdd">
                    <div class="col-md-12 noPad">
                        <h3 class="title-TicketAdd titr-pg"><%=Resources.Resource.SubmitTicket %> </h3>
                    </div>
                    <div class="col-md-6 col-md-offset-3">
                        <div class="form-group">
                            <div class="registerField">
                                <asp:Label ID="Label1" runat="server" Text="<%$Resources:Resource, Name %>"></asp:Label>
                            </div>
                            <div class="registerValue">
                                <asp:TextBox ID="txtName" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <div class="form-group">
                            <div class="registerField">
                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" ValidationGroup="SaveTicket" ClientIDMode="Static" 
                                    ID="vldRqTitle" Display="Dynamic" ControlToValidate="txtsubject" ErrorMessage="*"></asp:RequiredFieldValidator>
                                <asp:Label ID="Label2" runat="server" Text="<%$Resources:Resource, Title %>"></asp:Label>
                            </div>
                            <div class="registerValue">
                                <asp:TextBox ID="txtsubject" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <div class="form-group" runat="server" visible="false" id="Subject">
                            <asp:Label ID="Label3" runat="server" Text="<%$Resources:Resource, Subject %>"></asp:Label>
                            <asp:DropDownList ID="drpTitle" CssClass="form-control" runat="server">
                                <asp:ListItem Selected="True" Value=""></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="form-group">
                            <asp:Label ID="Label4" runat="server" Text="<%$Resources:Resource, Priority %>"></asp:Label>
                            <asp:DropDownList ID="drpPriority" CssClass="form-control" runat="server">
                            </asp:DropDownList>
                        </div>
                        <div class="form-group">
                            <div class="registerField">
                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" ValidationGroup="SaveTicket" ClientIDMode="Static" 
                                    ID="RequiredFieldValidator2" Display="Dynamic" ControlToValidate="txtsubject" ErrorMessage="*"></asp:RequiredFieldValidator>
                                <asp:Label ID="Label5" runat="server" Text="<%$Resources:Resource, Text %>"></asp:Label>
                            </div>
                            <div class="registerValue">
                                <asp:TextBox ID="txtContent" TextMode="MultiLine" Rows="3" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <div class="form-group" runat="server" id="trFile">
                            <asp:Label ID="Label6" runat="server" Text="<%$Resources:Resource, SendFile %>"></asp:Label>
                            <asp:FileUpload ID="FileUpload" runat="server" CssClass="form-control" />
                        </div>
                        <div class="form-group" runat="server" id="trRecordVoice">
             <p class="alert alert-success">
                کاربر گرامی شما میتوانید بجای نوشتن توضیحات با فشردن علامت میکروفن توضیحات خود را به صورت فایل صوتی ضبط نموده و سپس مجددا با فشردن علامت میکروفن توضیحات خود را ذخیره نمایید.
           </p>
                            <div id="btns" style="display: inline-block;">
                                <img id="record" src="Themes/Public/img/mic128.png" onclick="startClick(this);">
                                <%--<button class="btn btn-default" onclick="(this);" id="start">Start</button>
                        <button class="btn btn-default" onclick="stopClick(this);" id="stop" disabled="disabled">Stop</button>--%>
                            </div>
                            <div style="display: inline-block;">
                                <form method="post" id="frmV" enctype="multipart/form-data">
                                    <ul class="list-unstyled" id="ul"></ul>
                                </form>
                            </div>
                        </div>
                        <%--<div class="form-group" runat="server" id="trRecordVoice1">
		            <img id="record1" src="Themes/Public/img/mic128.png" onclick="toggleRecording(this);">
		            <a id="save" href="#"><img src="Themes/Public/img/save.svg" width="35" height="45"></a>
                    <audio id="plySound" controls src="#" ></audio>
                </div>
                <canvas id="wavedisplay" style="display:none" width="1024" height="500"></canvas>--%>
                        <div class="form-group" runat="server" visible="false" id="trIsPrivate">
                            <div class="registerField">
                                <asp:Label ID="Label8" runat="server" Text="<%$Resources:Resource, PrivateQuestions %>"></asp:Label>
                                <asp:CheckBox runat="server" ID="chIsPrivate" />
                            </div>
                        </div>
                        <div class="form-group">
                            <button type="button" id="btnsubmit" onclick="SaveVoice(event);" class="btn btn-primary center-block">ثبت</button>
                            <asp:Button ID="btnsubmit2" runat="server" style="display:none" onClick="btnSubmit2_Click" ValidationGroup="SaveTicket" ></asp:Button>
                        </div>
                    </div>
                </div>
                <asp:HiddenField ID="hfFileName" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="ddd" runat="server" ></asp:HiddenField>

            </div>
       <%-- </ContentTemplate>
    </asp:UpdatePanel>--%>
    <script type="text/javascript">
        function SaveVoice(e) {
            if ($("#<%=txtsubject.ClientID %>").val() == '' || $("#<%=txtContent.ClientID %>").val() == '') {
                alert("پر کردن فیلدهای عنوان و توضیحات اجباری میباشد.");
                e.preventDefault();
                //return false;
            }
            else {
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
        }
    </script>
</asp:content>
