<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OrderAdd.aspx.cs" Inherits="OrderAdd" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="themes/Public/css/ticket.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    

     <div class="menuouter">
    <div class="menuinner">
        <div class="menuinnercontent">


        <%--<asp:ScriptManager ID="ScriptManager1" runat="server" >
                                    </asp:ScriptManager>--%>
    <div id="register_message" runat="server" visible="false">
     <div id="Div11" class="register_message" runat="server">
         <asp:Label ID="lblMassage" CssClass="MessageDiv" runat="server" ></asp:Label>
              </div>
    </div>
     <asp:Label ID="lblLogin" CssClass="MessageDiv" runat="server" Visible="false"></asp:Label>
    <div id="OrderAdd">
        <div id="divFirstInformation" runat="server">
        <div class="PageTitle">ثبت سفارش</div>

        <div class="register" id="divUserType" runat="server">
            <div class="registerField">سفارش:</div>
            <div class="registerValue">
                <asp:DropDownList ID="drpTypeOrder" CssClass="txtOrder" Width="175px" Height="30px" runat="server" AutoPostBack="true" OnSelectedIndexChanged="drpTypeOrder_SelectedIndexChanged">
                    <asp:ListItem Value="1">چاپ فرم های عمومی</asp:ListItem>
                    <asp:ListItem Value="2">سفارشات اختصاصی</asp:ListItem>
                </asp:DropDownList>
            </div>
        </div>

        <div class="register">
            <div class="registerField">شماره:</div>
            <div class="registerValue">
                <asp:TextBox ID="txtCode" CssClass="txtOrder" runat="server" Enabled="false"></asp:TextBox>

            </div>
        </div>
        <div class="register">
            <div class="registerField">تاریخ:</div>
            <div class="registerValue">
                <asp:TextBox ID="txtDate" runat="server" CssClass="txtOrder"></asp:TextBox>

            </div>
        </div>
        <div class="register">
            <div class="registerField">سفارش دهنده:</div>
            <div class="registerValue">
                <asp:TextBox ID="txtName" runat="server" CssClass="txtOrder" Enabled="false"></asp:TextBox>

            </div>
        </div>
        <div class="register" id="divOk" runat="server">
            <div class="registerField"></div>
            <div class="registerValue">
                <asp:Button ID="btnSubmit" runat="server" Font-Names="Tahoma" Text="ثبت"
                    ValidationGroup="Save1" CssClass="btnSend" OnClick="btnSubmit_Click" />
               <%-- <asp:Label ID="lblMassage" runat="server" Visible="false"></asp:Label>--%>
            </div>
        </div>
        </div>
        <asp:Panel ID="pnlPublicOrder" runat="server" Visible="false">
           
                  <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                         <div>
                <div class="OrderTitle">مشخصات کلی </div>

                <div class="register" id="div2" runat="server">
                    <div class="registerField">نوع کارت یا فرم:</div>
                    <div class="registerValue">
                        <asp:DropDownList ID="drpPublicOrderType" runat="server" CssClass="txtOrder" AutoPostBack="true" OnSelectedIndexChanged="drpPublicOrderType_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>
                </div>

                <div class="register" id="div3" runat="server">
                    <div class="registerField">عنوان کارت:</div>
                    <div class="registerValue">
                        <asp:TextBox ID="txtPublicTitle"  runat="server" CssClass="txtOrder"></asp:TextBox>

                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" 
                                ControlToValidate="txtPublicTitle" Display="Dynamic" ErrorMessage="*" 
                                ForeColor="Red" ValidationGroup="Save1"></asp:RequiredFieldValidator>
                    </div>
                </div>
               
                    <div class="register" id="div4" runat="server">
                        <div class="registerField">تعداد تقریبی:</div>
                        <div class="registerValue">
                            <asp:DropDownList CssClass="txtOrder" ID="drpPublicCount" runat="server" OnSelectedIndexChanged="drpPublicCount_SelectedIndexChanged" AutoPostBack="true">
                                <asp:ListItem Value="1">1000</asp:ListItem>
                                <asp:ListItem Value="2">2000</asp:ListItem>
                                <asp:ListItem Value="3">3000</asp:ListItem>
                                <asp:ListItem Value="4">4000</asp:ListItem>
                                <asp:ListItem Value="5">5000</asp:ListItem>
                                <asp:ListItem Value="6">6000</asp:ListItem>
                                <asp:ListItem Value="7">7000</asp:ListItem>
                                <asp:ListItem Value="8">8000</asp:ListItem>
                                <asp:ListItem Value="9">9000</asp:ListItem>
                                <asp:ListItem Value="10">10000</asp:ListItem>
                            </asp:DropDownList>عدد
                        </div>
                    </div>
               
              
                        <div class="register" id="div5" runat="server">
                            <div class="registerField">ابعاد تقریبی:</div>
                            <div class="registerValue">
                                <asp:DropDownList ID="drpPublicDimension" CssClass="txtOrder" runat="server" AutoPostBack="true" OnSelectedIndexChanged="drpPublicDimension_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="register" id="div6" runat="server">
                            <div class="registerField">طول</div>
                            <div class="registerValue">
                                <asp:TextBox ID="txtWidth" CssClass="txtOrder" runat="server"></asp:TextBox>
                
                            </div>
                        </div>

                        <div class="register" id="div10" runat="server">
                            <div class="registerField">عرض</div>
                            <div class="registerValue">
                                <asp:TextBox ID="txtHeight" CssClass="txtOrder" runat="server"></asp:TextBox>

                            </div>سانتی متر
                        </div>



                        <asp:HiddenField ID="hfPrice" runat="server" />
                        <asp:HiddenField ID="hfDateOk" runat="server" />
                        <asp:HiddenField ID="hfDimension" runat="server" />
                        <asp:HiddenField ID="hfDimensionDate" runat="server" />

                        <div class="register" id="div7" runat="server">
                            <div class="registerField">قیمت :</div>
                            <div class="registerValue">
                                <asp:TextBox ID="txtPublicPrice" CssClass="txtOrder" runat="server"></asp:TextBox>
                                <asp:Label ID="lblPriceType" runat="server"></asp:Label>

                            </div>
                        </div>
                        <div class="register" id="div8" runat="server">
                            <div class="registerField">مدت تقریبی تحویل:</div>
                            <div class="registerValue">
                                <asp:TextBox ID="txtpublicDateOk" CssClass="txtOrder" runat="server"></asp:TextBox>
                            </div>روزکاری
                        </div>
                  
            </div>
            <div>
                <div class="OrderTitle">
                    خدمات ویژه
                  
                </div>
                <div class="OrderAddChBox">
                     <asp:CheckBoxList ID="chboxSpecialService" runat="server" OnSelectedIndexChanged="chboxSpecialService_SelectedIndexChanged" AutoPostBack="true">
                   </asp:CheckBoxList>
                </div>
            </div>
  </ContentTemplate>
                </asp:UpdatePanel>
                <asp:UpdateProgress id="updateProgress" runat="server" AssociatedUpdatePanelID="UpdatePanel1" DisplayAfter="100" DynamicLayout="true">
         <ProgressTemplate>
            <div >
		<div class="raDiv" style="width:49%">
		</div>
        <div class="raTransp">
		</div>
	</div>
         </ProgressTemplate>
         </asp:UpdateProgress> 


            <div>
                <div  class="OrderTitle">پیوست فایل های طراحی </div>
                <div class="register">
                    <div class="registerField">آپلود فایل :</div>
                    <div class="registerValue">
                        <asp:HiddenField ID="hfImagename" runat="server" />
                        <asp:HiddenField ID="hfuploadId" runat="server" />
                        <asp:FileUpload ID="FileUploadPublic" runat="server" />

                    </div>
                </div>
            </div>
            <div style="width:100%;float:right;">
                <div class="registerArea">
                    <div class="registerField">توضیحات:</div>
                    <div class="registerValue">
                        <asp:TextBox ID="txtDescriptionPublic" runat="server" CssClass="txtOrder" Height="100px"  Width="350px" TextMode="MultiLine"></asp:TextBox>
                    </div>
                </div>
            </div>
            <div class="registerArea" id="div9" runat="server">
                <div class="registerField"></div>
                <div class="registerValue">
                    <asp:Button ID="btnPublicSubmit" runat="server" Font-Names="Tahoma" Text="ثبت"
                        ValidationGroup="Save1" CssClass="btnSend" OnClick="btnPublicSubmit_Click" />
                    <asp:Label ID="Label2" runat="server" Visible="false"></asp:Label>
                </div>
            </div>





        </asp:Panel>
        <asp:Panel ID="pnlPrivateOrder" runat="server" Visible="false">

            <div class="register">
                <div class="registerField">نام سفارش:</div>
                <div class="registerValue">
                    <asp:TextBox ID="txtPrivateOrderName"  CssClass="txtOrder" runat="server" Font-Names="Tahoma" Width="170px" ></asp:TextBox>

                </div>
            </div>
            <div class="register">
                <div class="registerField">نوع سفارش :</div>
                <div class="registerValue">
                    <asp:TextBox ID="txtPrivateOrderType" CssClass="txtOrder" runat="server" Font-Names="Tahoma" Width="170px"></asp:TextBox>

                </div>
            </div>
           
            <div class="registerArea">
                <div class="registerField">توضیحات:</div>
                <div class="registerValue">
                    <asp:TextBox ID="txtDescription" runat="server" Font-Names="Tahoma" Width="250px" TextMode="MultiLine"></asp:TextBox>


                </div>
            </div>

             <div class="register" style="width:100%;">
                <div class="registerField">آپلود فایل :</div>
                <div class="registerValue">
                    <asp:HiddenField ID="hfImagenamePrivate" runat="server" />
                    <asp:HiddenField ID="hfuploadIdPrivate" runat="server" />
                    <asp:FileUpload ID="FileUploadPrivate" runat="server" />

                </div>
            </div>

            <div class="register" id="div1" runat="server">
                <div class="registerField"></div>
                <div class="registerValue">
                    <asp:Button ID="btnPrivateSubmit" runat="server" Font-Names="Tahoma" Text="ثبت"
                        ValidationGroup="Save1" CssClass="btnSend" OnClick="btnPrivateSubmit_Click" />
                    <asp:Label ID="Label1" runat="server" Visible="false"></asp:Label>
                </div>
            </div>
            
        </asp:Panel>
         
        
    </div>

        </div></div>
         </div>
</asp:Content>
