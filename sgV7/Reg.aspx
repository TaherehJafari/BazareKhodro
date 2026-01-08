<%@ Page Title="" Language="C#"  AutoEventWireup="true" CodeFile="Reg.aspx.cs" Inherits="Reg" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/Public/shop/css/domtab.css" rel="stylesheet" />
    <style>
        #Wrraper > div {
            background-color: #fff;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">

    <div class="menuouter">
        <div class="menuinner">
            <div class="menuinnercontent">
                <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>--%>

                <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                    </Triggers>
                    <ContentTemplate>
                        <asp:UpdateProgress ID="updateProgress" runat="server">
                            <ProgressTemplate>
                                <div class="divWaiting2" id="divWaiting">
                                    <div class="loadmtn">
                                        <asp:Image ID="imgWait" Width="65px" Height="65px" runat="server"
                                            ImageAlign="Middle" ImageUrl="~/Themes/Public/shop/Images/ajax-loader.gif" />

                                    </div>
                                </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>
                        <div id="register">
                            <div class="product_title_top">فرم عضویت</div>


                            <div class="rightregister">
                                <div class="register">
                                    <div class="registerField">نام:</div>
                                    <div class="registerValue">
                                        <asp:TextBox ID="txtName" runat="server" Font-Names="Tahoma" Width="150px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server"
                                            ControlToValidate="txtName" Display="Dynamic" ErrorMessage="*"
                                            ForeColor="Red" ValidationGroup="Save1"></asp:RequiredFieldValidator>
                                    </div>
                                </div>

                                <div class="register">
                                    <div class="registerField">نام خانوادگی:</div>
                                    <div class="registerValue">
                                        <asp:TextBox ID="txtFamily" runat="server" Font-Names="Tahoma" Width="150px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server"
                                            ControlToValidate="txtFamily" Display="Dynamic" ErrorMessage="*"
                                            ForeColor="Red" ValidationGroup="Save1"></asp:RequiredFieldValidator>

                                    </div>
                                </div>

                                <div class="register">
                                    <div class="registerField">استان :</div>
                                    <div class="registerValue">
                                        <asp:DropDownList ID="drpProvince" AutoPostBack="true" OnSelectedIndexChanged="drpProvince_SelectedIndexChanged" runat="server" Font-Names="Tahoma">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ValidationGroup="Save1" ErrorMessage="*" ForeColor="Red" ControlToValidate="drpProvince"
                                            SetFocusOnError="True" InitialValue=""> </asp:RequiredFieldValidator>

                                    </div>
                                </div>
                                <div class="register">
                                    <div class="registerField">شهر :</div>
                                    <div class="registerValue">
                                        <asp:DropDownList ID="drpCity" runat="server" Font-Names="Tahoma">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" Display="Dynamic" ValidationGroup="Save1" ErrorMessage="*" ForeColor="Red" ControlToValidate="drpCity"
                                            SetFocusOnError="True" InitialValue=""> </asp:RequiredFieldValidator>

                                    </div>
                                </div>
                                <div class="register">
                                    <div class="registerField">آدرس:</div>
                                    <div class="registerValue">
                                        <asp:TextBox ID="txtAddress" runat="server" TextMode="MultiLine" Style="resize: vertical" Width="268px" Font-Names="Tahoma" Font-Size="Small"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server"
                                            ControlToValidate="txtAddress" Display="Dynamic" ErrorMessage="*"
                                            ForeColor="Red" ValidationGroup="Save1"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="register">
                                    <div class="registerField">کد پستی:</div>
                                    <div class="registerValue">
                                        <asp:TextBox ID="txtpostalcode" runat="server" Font-Names="Tahoma"
                                            Width="150px"></asp:TextBox>
                                        <asp:RegularExpressionValidator ValidationGroup="Save1" ID="RegularExpressionValidator3" runat="server" ControlToValidate="txtpostalcode" Display="Dynamic" ForeColor="Red"
                                            ErrorMessage="کد پستی وارد شده صحیح نیست" ValidationExpression="^\d{10}"> </asp:RegularExpressionValidator>

                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server"
                                            ControlToValidate="txtpostalcode" Display="Dynamic" ErrorMessage="*"
                                            Font-Names="Tahoma" ForeColor="Red" ValidationGroup="Save1"></asp:RequiredFieldValidator>

                                    </div>
                                </div>
                                <div class="register">
                                    <div class="registerField">شماره تماس:</div>
                                    <div class="registerValue">
                                        <asp:TextBox ID="txtTell" runat="server" Font-Names="Tahoma" Width="150px"></asp:TextBox>
                                        <asp:CompareValidator ID="CompareValidator5" runat="server"
                                            ControlToValidate="txtTell" Display="Dynamic"
                                            ErrorMessage="*لطفا عدد وارد نمایید" Font-Size="9pt" ForeColor="Red"
                                            Operator="DataTypeCheck" Type="Integer" ValidationGroup="Save1"></asp:CompareValidator>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server"
                                            ControlToValidate="txtTell" Display="Dynamic" ErrorMessage="*"
                                            Font-Names="Tahoma" ForeColor="Red" ValidationGroup="Save1"></asp:RequiredFieldValidator>

                                    </div>
                                </div>

                                <div class="register">
                                    <div class="registerField">موبایل:</div>
                                    <div class="registerValue">
                                        <asp:TextBox ID="txtMobile" runat="server" Font-Names="Tahoma"
                                            Width="150px"></asp:TextBox>
                                        <asp:RegularExpressionValidator ValidationGroup="Save1" ID="rqmob" runat="server" ControlToValidate="txtMobile" Display="Dynamic" ForeColor="Red"
                                            ErrorMessage="تلفن همراه وارد شده صحیح نیست" ValidationExpression="^\d{11}"> </asp:RegularExpressionValidator>

                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server"
                                            ControlToValidate="txtMobile" Display="Dynamic" ErrorMessage="*"
                                            Font-Names="Tahoma" ForeColor="Red" ValidationGroup="Save1"></asp:RequiredFieldValidator>

                                    </div>
                                </div>
                                <div class="register">
                                    <div class="registerField">ایمیل(شناسه کاربر):</div>
                                    <div class="registerValue">
                                        <asp:TextBox ID="txtEmail" runat="server" Font-Names="Tahoma" Width="150px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server"
                                            ControlToValidate="txtEmail" Display="Dynamic" ErrorMessage="*"
                                            ForeColor="Red" ValidationGroup="Save1"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtEmail" Display="Dynamic" ValidationGroup="Save1"
                                         ForeColor="Red"   ErrorMessage="فرمت ایمیل اشتباه است" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>

                                    </div>
                                </div>
                              
                               
                                <%--<div class="register">
                                    <div class="registerField">شناسه کاربر:</div>
                                    <div class="registerValue">
                                        <asp:TextBox ID="txtUserName" runat="server" Width="150px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" 
                                                        ControlToValidate="txtUserName" Display="Dynamic" ErrorMessage="*" 
                                                        Font-Names="Tahoma" ForeColor="Red" ValidationGroup="Save1"></asp:RequiredFieldValidator>
                                    </div>
                                </div>--%>

                                <div class="register" runat="server" id="pass">
                                    <div class="registerField">رمز عبور:</div>
                                    <div class="registerValue">
                                        <asp:TextBox ID="txtPassword" runat="server" Width="150px" TextMode="Password"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server"
                                            ControlToValidate="txtPassword" Display="Dynamic" ErrorMessage="*"
                                            Font-Names="Tahoma" ForeColor="Red" ValidationGroup="Save1"></asp:RequiredFieldValidator>
                                    </div>
                                </div>

                                <div class="register" runat="server" id="passtwo">
                                    <div class="registerField">تکرار رمز عبور:</div>
                                    <div class="registerValue">
                                        <asp:TextBox ID="txtPasswordTwo" runat="server" Width="150px"
                                            TextMode="Password"></asp:TextBox>

                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server"
                                            ControlToValidate="txtPassword" Display="Dynamic" ErrorMessage="*"
                                            Font-Names="Tahoma" ForeColor="Red" ValidationGroup="Save1"></asp:RequiredFieldValidator>

                                        <asp:CompareValidator ID="CompareValidator4" runat="server"
                                            ControlToCompare="txtPassword" ControlToValidate="txtPasswordTwo"
                                            Display="Dynamic" ErrorMessage="*رمز عبور مجدد خود را مطابق یکدیگر وارد نمایید"
                                            Font-Names="Tahoma" ForeColor="Red" ValidationGroup="Save1"
                                            Font-Size="9pt"></asp:CompareValidator>

                                    </div>
                                </div>

                                <div class="register">
                                    <div class="registerField"></div>
                                    <div class="registerValue">
                                        <asp:Button ID="btnSubmit" runat="server" Font-Names="Tahoma" Text="تایید"
                                            ValidationGroup="Save1" CssClass="but1" OnClick="btnSubmit_Click" />
                                        <asp:Label ID="lblMassage" runat="server" Visible="false" ForeColor="red"></asp:Label>
                                    </div>
                                </div>

                            </div>

                            <div class="leftregister">

                                <div class="register_title">

                                    <p class="regmatn">
                                        لطفا اطلاعات فرم زیر را به دقت تکمیل نمایید.<br />
                                        ورود اطلاعات برای کلیه موارد زیر اجباری می باشد. این اطلاعات به ما کمک می کند 
                                        خدمات با کیفیت تری به شما ارائه کنیم.<br>
                                        پس از پایان عملیات ثبت نام شما می توانید به بخش مشتریان وارد شده و از امکانات در 
                                        نظر گرفته شده استفاده کنید.
                                    </p>


                                    <div style="float: right; width: 100%;">
                                        <p class="pic1">
                                            سریع تر و ساده تر خرید کنید
                                        </p>
                                        <p class="pic2">
                                            به سادگی سوابق خرید و فعالیت های خود را مدیریت کنید
                                        </p>
                                        <p class="pic3">
                                            لیست علاقمندی های خود را بسازید و تغییرات آنها را دنبال کنید
                                        </p>
                                        <p class="pic4">
                                            نقد، بررسی و نظرات خود را با دیگران به اشتراک گذارید
                                        </p>
                                        <p class="pic5">
                                            در جریان فروش های ویژه و قیمت روز محصولات قرار بگیرید
                                        </p>

                                    </div>
                                </div>

                            </div>
                    </ContentTemplate>

                </asp:UpdatePanel>

            </div>
        </div>
    </div>
   
</asp:Content>
