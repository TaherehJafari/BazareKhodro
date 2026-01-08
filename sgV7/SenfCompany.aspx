<%@ Page Title="" Language="C#" AutoEventWireup="true"  CodeFile="SenfCompany.aspx.cs" Inherits="SenfCompany" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript">
        $(document).ready(function () {
            $('#tumbnail a').click(function (event) {
                event.preventDefault();
                var imagelocation = $(this).attr("href");
                var description = $(this).children('img').attr("alt");
                $('#imageGallery img').attr("src", imagelocation);
                $('#imageGallery a').attr("href", imagelocation);
                //$('#overlay').show();
            });

            $('#imageGallery a').click(function (event) {
                event.preventDefault();
                var imagelocation1 = $(this).attr("href");
                //alert(imagelocation);
                //$('#overlay1 img').attr("src", imagelocation1);
                ////$('#overlay').show();
                //$('#overlay1').fadeIn(400);
            });

            //$('#overlay1').click(function () {
            //    //$(this).hide();
            //    $(this).fadeOut(400);
            //});
        });
    </script>
    <style>
        .MarginClass {
            margin-right: 10px;
        }

        h1 {
            font-size: 20px;
            text-align: center;
            border-bottom: solid 2px #7a7374;
            padding: 14px;
            margin-top: -1%;
        }

    

        legend {
            padding-bottom: 19px;
        }

        .boxs {
              border: solid 2px black;
            padding-top: 22px;
            padding-bottom: 22px;
            line-height: 2;
        }

       

        i {
            color: #8a5779 !important;
        }

    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <div>
        <div>
            <div>
                <asp:PlaceHolder ID="plcOlddata" Visible="false" runat="server">
                    <div>
                        <p>
                            <span></span>
                            پرتال مشاغل ایران به در خواست کاربران برخی اطلاعات که            
                <span class="year">در چند سال گذشته به روز نشده است</span>
                            به صورت رایگان قابل مشاهده نموده است.اطلاعات واحد صنفی زیر جزء این دسته می باشد.
                 این اطلاعات داری درصد خطای بالایی می باشد.
                        </p>
                        <div class="Shadowb"></div>
                    </div>
                </asp:PlaceHolder>
                <div class="leftContent col-lg-3" style="display: block; margin: auto;">
                    <table>
                        <tr>
                            <td></td>
                        </tr>
                        <%--<tr><td>
                    <asp:UpdatePanel ID="uPanel" runat="server">
                        <ContentTemplate>
                            <div style="width: 275px" class="row" runat="server" visible="true" id="divChInf">
                                <div id="ex1" class="modal" style="text-align: right;">
                                    <p id="pLogin" runat="server" class="outer" visible="false">
                                        شما دسترسی یه ویرایش اطلاعات را ندارید لطفا 
                                            <asp:LinkButton ID="lbtnRegister" OnClick="lbtnRegister_Click" CommandName="~/Register.aspx" runat="server">ثبت نام کنید
                                            </asp:LinkButton>
                                        ودر صورت داشتن نام کاربری
                                                <asp:LinkButton ID="lbtnLogin" OnClick="lbtnRegister_Click" CommandName="~/login.aspx" runat="server">
                                                   وارد شوید
                                                </asp:LinkButton>
                                    </p>
                                    <p id="pEdit" runat="server" visible="false">
                                        <div class="divRight" style="width: 100% !important;">
                                            <div class="DivFieldSection" style="width: 100% !important;">
                                                <div style="padding-right: 1.5% !important;">عنوان آگهی</div>
                                                <asp:TextBox ID="txtEditTitle" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="Clear">
                                            <div class="divRight" style="">
                                                <div class="DivFieldSection">
                                                    <div>استان :</div>
                                                    <asp:DropDownList ID="drpProv" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="Clear">
                                            <div class="divRight" style="">
                                                <div class="DivFieldSection" id="divCity">
                                                    <div>شهر :</div>
                                                    <asp:DropDownList CssClass="MarginClass" ID="drpCity" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="Clear">
                                            <div class="divRight" style="">
                                                <div class="DivFieldSection">
                                                    <div>گروه :</div>
                                                    <asp:DropDownList ID="drpGroup" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="Clear">
                                            <div class="divRight" style="">
                                                <div class="DivFieldSection" id="divGrop">
                                                    <div>زیر گروه :</div>
                                                    <asp:DropDownList ID="drpSubGroup" CssClass="MarginClass" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="Clear">
                                            <div class="divRight" style="">
                                                <div class="DivFieldSection">
                                                    <div>تلفن : </div>
                                                    <asp:Label ID="lblCantEditPhone" Visible="false" runat="server" Text="شما مجوز لازم برای ویرایش تلفن را ندارید"></asp:Label>
                                                    <asp:TextBox ID="txtEditPhone" runat="server" Text=""></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="Clear">
                                            <div class="divRight" style="">
                                                <div class="DivFieldSection">
                                                    <div>
                                                        همراه :
                                                    </div>
                                                    <asp:Label ID="lblCantEditMobile" CssClass="MarginClass" Visible="false" runat="server" Text="شما مجوز لازم برای ویرایش موبایل را ندارید"></asp:Label>
                                                    <asp:TextBox ID="txtEditMobile" CssClass="MarginClass" runat="server" Text=""></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="Clear">
                                            <div class="divRight" style="">
                                                <div class="DivFieldSection">
                                                    <div>ایمیل : </div>
                                                    <asp:TextBox ID="txtEditEmail" runat="server" Text=""></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="Clear">
                                            <div class="divRight" style="">
                                                <div class="DivFieldSection">
                                                    <div>وب سایت :</div>
                                                    <asp:TextBox ID="txtEditWebsite" CssClass="MarginClass" runat="server" Text=""></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="divRight" style="">
                                            <div class="DivFieldSection">
                                                <div>آدرس :</div>
                                                <asp:TextBox ID="txtEditAddress" TextMode="MultiLine" runat="server" Text=""></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="divRight" style="">
                                            <div class="DivFieldSection">
                                                <div>
                                                    توضیحات :
                                                </div>
                                                <asp:TextBox ID="txtEditDescription" TextMode="MultiLine" CssClass="MarginClass" runat="server" Text=""></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="divRight" style="">
                                            <div class="DivFieldSection">
                                                <div>
                                                    مدیریت :
                                                </div>
                                                <asp:TextBox ID="txtEditManagment" runat="server" Text=""></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="divRight">
                                            <div class="DivFieldSection">
                                                <asp:RadioButtonList ID="rdbUserType" runat="server" CssClass="MarginClass">
                                                    <asp:ListItem Text="پیشنهاد ویرایش اطلاعات دارم" Value="Edit" Selected="True"></asp:ListItem>
                                                    <asp:ListItem Text="من مالک این کسب و کار هستم" Value="Owner"></asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div id="btn" style="text-align: center" class="DivFieldSection">
                                            <asp:Button ID="btnChangeInfo" OnClientClick="return FillHiddens();" OnClick="btnHiddenChange_Click"
                                                runat="server" Text="اصلاح اطلاعات" CssClass="Submit btnClass" UseSubmitBehavior="false" CausesValidation="false" />
                                        </div>
                                    </p>
                                    <a href="#" rel="modal:close"></a>
                                </div>
                                <!-- Link to open the modal -->
                                <div style="margin-top: 30px; padding: 5%; width: 100%;border: 1px solid #7eb0d8; border-radius: 5px;">
                                    <p style="text-align: justify">
                                        درصورتیکه مالک این کسب و کار هستید و یا پیشنهاد اصلاح اطلاعات را دارید بر روی دکمه زیر کلیک کنید
                                    </p>
                                    <br />
                                    <p style="margin:auto">
                                        <a href="#ex1" style="background: linear-gradient(#e3e4e6,#f1f2f3,#e3e4e6); text-decoration: none; margin-right: 25%; padding: 6px; border: solid 1px #7eb0d8; border-radius: 8px; margin-top: 10px;"
                                            rel="modal:open">پیشنهاد اصلاح اطلاعات</a>
                                    </p>
                                </div>
                            </div>
                        </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="btnChangeInfo" />
                        </Triggers>
                    </asp:UpdatePanel></td></tr>--%>
                    </table>
                    <br />
                </div>
                <div class="rightContent col-lg-12">
                    <div class="entityInfo">
                        <div class="entityInfoHead">
                            <div class="entityInfoTitle">
                                <h1 class="fs17pt favvalNassim" itemprop="name">
                                    <asp:HyperLink ID="hflink" runat="server"></asp:HyperLink>
                                </h1>
                            </div>
                        </div>
                        <div class="container col-lg-12 boxs ">
                            <div class="col-lg-8">
                                <asp:Repeater ID="rpParent" OnItemCreated="rpParent_ItemCreated" runat="server" OnItemDataBound="rpParent_ItemDataBound">
                                    <ItemTemplate>
                                        <div>
                                            <span>
                                                <i class="fa fa-ticket" aria-hidden="true"></i>
                                                <span class="CompanyIcon1"></span>
                                                <%# Eval("Name") %> :
                                            </span>
                                            <span class="DetailsValue">
                                                <asp:HiddenField ID="hfType" Value='<%# Eval("IdTypeCategory") %>' runat="server"></asp:HiddenField>
                                                <asp:HyperLink ID="Url" runat="server">
                                                    <asp:Label ID="lblheaderCheild" runat="server" Text=' <%# Eval("Title")  %>'></asp:Label>
                                                </asp:HyperLink>
                                            </span>
                                        </div>
                                    </ItemTemplate>
                                </asp:Repeater>
                                <div>
                                    <span>
                                        <i class="fa fa-ticket" aria-hidden="true"></i>

                                        <span id="CompanyIcon2"></span>
                                        <asp:Label ID="lblNameAdress" runat="server" Text="Label"></asp:Label>
                                    </span>
                                    <span class="DetailsValue">
                                        <asp:Label ID="txtAddress" runat="server" Text=""></asp:Label>
                                    </span>
                                </div>
                                <div runat="server" id="Manager">
                                    <span>
                                        <i class="fa fa-ticket" aria-hidden="true"></i>
                                        <span id="CompanyIcon7"></span>
                                        <asp:Label ID="lblNameModirat" runat="server" Text=""></asp:Label>
                                    </span>
                                    <span class="DetailsValue">
                                        <%--  <asp:Image ID="ImgMobil" runat="server" />--%>
                                        <asp:Label ID="LblManager" runat="server" Text=""></asp:Label>
                                    </span>
                                </div>
                                <div>
                                    <span>
                                        <i class="fa fa-phone" aria-hidden="true"></i>
                                        <span id="CompanyIcon3"></span>
                                        تلفن :
                                    </span>
                                    <span class="DetailsValue">
                                        <asp:Label ID="lblTell" runat="server" Text="">برای مشاهده اطلاعات لطفا
                                <asp:LinkButton ID="btnLogin" OnClick="btnLogin_Click" runat="server">وارد شوید</asp:LinkButton>
                                            و در صورت عدم عضویت از اینجا 
                                <asp:HyperLink ID="HyperLink3" NavigateUrl="~/Register.aspx" runat="server">ثبت نام  </asp:HyperLink>کنید
                                        </asp:Label>
                                        <asp:Image ID="ImgTell" runat="server" Visible="false" />
                                    </span>
                                </div>
                                <div>
                                    <span>
                                        <i class="fa fa-mobile" aria-hidden="true"></i>
                                        <span id="CompanyIcon4"></span>
                                        همراه :
                                    </span>
                                    <span class="DetailsValue">
                                        <asp:Image ID="ImgMobil" runat="server" Visible="false" />
                                        <asp:Label ID="lblMobile" runat="server" Text="">برای مشاهده اطلاعات لطفا
                                <asp:LinkButton ID="LinkButton1" OnClick="btnLogin_Click" runat="server">وارد شوید</asp:LinkButton>
                                            و در صورت عدم عضویت از اینجا 
                                <asp:HyperLink ID="HyperLink1" NavigateUrl="~/Register.aspx" runat="server">ثبت نام  </asp:HyperLink>کنید                              
                                        </asp:Label>
                                    </span>
                                </div>
                                <div runat="server" id="divEmail">
                                    <span>
                                        <i class="fa fa-envelope" aria-hidden="true"></i>
                                        <span id="CompanyIcon5"></span>
                                        ایمیل :
                                    </span>
                                    <span class="DetailsValue">
                                        <asp:Image ID="ImgEmail" runat="server" />
                                    </span>
                                </div>
                                <div runat="server" id="divWebSait">
                                    <span>
                                        <i class="fa fa-link" aria-hidden="true"></i>
                                        <span></span>
                                        وب سایت :
                                    </span>
                                    <span>
                                        <asp:HyperLink ID="hfWebsait" runat="server"></asp:HyperLink>
                                    </span>
                                </div>
                                <span runat="server" id="divDescription">
                                    <span>
                                        <i class="fa fa-file-text" aria-hidden="true"></i>

                                        <span></span>
                                        توضیحات :
                                    </span>
                                    <span class="DetailsValue">
                                        <asp:Label ID="lblDesc" runat="server" Text="Label"></asp:Label>
                                    </span>
                                </span>
                                <div>
                                    <span>
                                        <i class="fa fa-eye" aria-hidden="true"></i>
                                        بازدید :
                                    </span>
                                    <span class="DetailsValue">
                                        <asp:Label ID="lblVisit" runat="server" Text=""></asp:Label>
                                    </span>
                                </div>

                            </div>
                            <div class="col-lg-3">
                                <asp:PlaceHolder ID="plcImage" runat="server">

                                    <div id="ImgComapny" style="">
                                        <div>
                                            <ul id="imageGallery" style="list-style: none; display: block">
                                                <li>
                                                    <asp:HyperLink ID="LinkImage" data-fancybox-group="gallery" runat="server">
                                                        <asp:Image ID="ImgDefualt" runat="server" CssClass="img-responsive" Width="278" Height="275" />
                                                    </asp:HyperLink>
                                                </li>
                                            </ul>
                                        </div>
                                        <div class="ThumbnailCompanyt">
                                            <ul id="tumbnail">
                                                <asp:Repeater ID="repGallery" runat="server">
                                                    <HeaderTemplate>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <li>
                                                            <a class="fancybox" data-fancybox-group="gallery" href='<%#"http://senf.ir/Upload/Image/Large/"+Eval("Image") %>' title='<%#Eval("Title") %>' runat="server">
                                                                <%-- <a  class="elevatezoom-gallery"  data-update="" title='<%#Eval("Title")%>'  data-image='<%#"~/Upload/Image/Small/"+Eval("Image") %>' data-zoom-image='<%#"/../Upload/Image/large/"+Eval("Image") %>' >--%>
                                                                <asp:Image ID="Image1" runat="server" ImageUrl='<%#"http://senf.ir/Upload/Image/Large/"+Eval("Image") %>' AlternateText='<%#Eval("Title") %>' Style="height: 55px;" CssClass="img-responsive" />
                                                            </a>
                                                        </li>
                                                    </ItemTemplate>
                                                </asp:Repeater>
                                            </ul>
                                        </div>
                                        <div id="overlay1">
                                            <img><p></p>
                                        </div>
                                    </div>
                                </asp:PlaceHolder>
                            </div>
                        </div>

                    </div>
                </div>
                <div class="col-lg-11" style="padding-top: 2%; text-align: justify;">
                    <span>
                        <%--      <i class="fa fa-file-text" aria-hidden="true"></i>--%>

                        <span></span>
                        <%--توضیحات کلی :--%>
                    </span>
                    <div>
                        <asp:Label ID="lblText3" Style="text-align: justify" runat="server" Text=""></asp:Label>
                    </div>
                </div>
            </div>
        </div>
        <div class="col-md-12 col-sm-12">
            برچسب ها : 
                                <div id="divKeywords">
                                    <h2>
                                        <asp:HyperLink runat="server" ID="hlGroup"></asp:HyperLink></h2>
                                    <h2>
                                        <asp:HyperLink runat="server" ID="hlGroupInProv"></asp:HyperLink></h2>
                                    <h2>
                                        <asp:HyperLink runat="server" ID="hlGroupInCity"></asp:HyperLink></h2>
                                    <h2>
                                        <asp:HyperLink runat="server" ID="hlSenfGroup"></asp:HyperLink></h2>
                                    <h2>
                                        <asp:HyperLink runat="server" ID="hlDownload"></asp:HyperLink></h2>
                                </div>
        </div>
    </div>
    </div>
                </div>
            </div>
        </div>
    </div>
    <div class="col-md-12" style="margin-top: 10px">
        <div class="col-md-12" style="padding-top: 10px;">
            <span style="padding: 10px">
                <asp:Panel ID="pnlRelatedSenf" GroupingText="اتحادیه های مرتبط" runat="server">
            </span>
            <asp:Repeater ID="rptRelated" OnItemDataBound="rptRelated_ItemDataBound" runat="server">
                <ItemTemplate>
                    <div class="col-md-3">
                        <asp:HyperLink ID="hlImage" runat="server" NavigateUrl='<%# "~/SenfBuy.aspx?SId=" + Eval("Id") %>'
                            Style="display: block; background-size: 214px 242px !important; background: url('../../Themes/Public/img/Senf.jpeg') center no-repeat; background-position: 10px 1px; height: 228px; width: 200px; opacity: 0.7; border: solid 1px #777071;">
                            <span class="col-lg-12" style="color: white; padding-top: 28px; font-size: 10px; display: block">دانلود بانک اطلاعات و<br />
                                شماره موبایل<br />
                                <%# Eval("Title") %>
                                <asp:Label ID="lblWhere" runat="server" Text=" کل کشور"></asp:Label>
                        </asp:HyperLink>
                        </span>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
            </asp:Panel>
        </div>
    </div>
    <asp:HiddenField ID="hfPTitle" runat="server" />
    <script type="text/javascript">
        function openModal() {
            $('#myModal').modal('show');
        }
    </script>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder3" runat="Server">
</asp:Content>