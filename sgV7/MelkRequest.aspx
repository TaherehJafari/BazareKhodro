<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MelkRequest.aspx.cs" Inherits="MelkRequest" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

        <link href='<%= ResolveUrl("~/Themes/Admin/Styles/Amlak.css")%>' rel="stylesheet" />

     <script type="text/javascript">
         function checkTemp(source, args) {
             var chkListModules = document.getElementById('<%= chAssignmentType.ClientID %>');
            var chkListinputs = chkListModules.getElementsByTagName("input");
            for (var i = 0; i < chkListinputs.length; i++) {
                if (chkListinputs[i].checked) {
                    args.IsValid = true;
                    return;
                }
            }
            args.IsValid = false;
        }

   </script>
    </asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
            <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>--%>
       <div class="product_title_top">درخواست ملک</div>

                
   <div>
       
        <div class="MessageMelkRequestRegister" id="divMessage" runat="server" visible="false">
            <img src="Themes/Admin/Image/tick.png" />  <asp:Label ID="lblMessage" runat="server" ></asp:Label>

        </div>
    <asp:Panel ID="pnlMain" runat="server">
        <div class="MessageMelkAdd">
               لطفا فیلدهای ستاره دار را پر نمایید.
                
          </div>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <ContentTemplate> 
    <div class="DivFieldsContainerSection">

                    <div class="divRight" style="width: 220px">

                        <div class="DivFieldSection">
                            <div class="Label">استان *: </div>
                            <asp:DropDownList ID="drpProvince" runat="server" CssClass="dropdown"
                                Font-Names="Tahoma"
                                Width="190px" AutoPostBack="true" OnSelectedIndexChanged="drpProvince_SelectedIndexChanged">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator runat="server" ValidationGroup="SaveMelk" InitialValue="0" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator5" Display="Dynamic" ControlToValidate="drpProvince" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>
                  </div>
                        <div class="divRight" style="width: 220px">
                        <div class="DivFieldSection">
                            <div class="Label">شهر *: </div>
                            <asp:DropDownList ID="drpcity" runat="server" CssClass="dropdown"
                                Font-Names="Tahoma"
                                    Width="190px" AutoPostBack="true" OnSelectedIndexChanged="drpcity_SelectedIndexChanged" Enabled="false">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator runat="server" ValidationGroup="SaveMelk" InitialValue="0" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic" ControlToValidate="drpProvince" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>
                   </div>
                        <div class="divRightRegion">
                   
                        <div class="DivFieldSectionch" id="divRegion" runat="server" visible="false">
                                <div class="Label">منطقه * :</div>
                                <asp:CheckBoxList ID="chRegion" CssClass="checkbox" runat="server" RepeatDirection="Horizontal" RepeatColumns="10" Enabled="false"></asp:CheckBoxList>
                            
                        </div>
                    </div>
                
          <br />
                                <br />

                        <div class="divRight" style="width: 220px">
                  
                        <div class="DivFieldSection">
                            <div class="Label">نوع ملک</div>
                            <asp:DropDownList ID="drpMelkType" runat="server" CssClass="dropdown"
                                Font-Names="Tahoma"
                                Width="190px">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator runat="server" ValidationGroup="SaveMelk" InitialValue="0" ForeColor="Red" ClientIDMode="Static" ID="vldRqLastName" Display="Dynamic" ControlToValidate="drpMelkType" ErrorMessage="*"></asp:RequiredFieldValidator>

                        </div>
                   </div>
                        <div class="divRight" style="width: 280px">
                        <div class="DivFieldSection">
                            <div class="Label">نوع واگذاری</div>
                            <asp:CheckBoxList ID="chAssignmentType" CssClass="checkbox" runat="server" RepeatDirection="Horizontal"></asp:CheckBoxList>
                            <%--<asp:CustomValidator ID="valcheckBoxTemp" runat="server" ClientValidationFunction="checkTemp" ErrorMessage="This is required control "></asp:CustomValidator>--%>

                        </div>
               </div>
                        <br />
                        <br />
           <div class="divRight" style="width: 250px">
                  
                            <div class="DivFieldSection" style="width: 100%">


                                <div class="Label">حداقل قیمت رهن </div>
                            <asp:TextBox runat="server" ID="txtLowPricemortage" CssClass="textbox"></asp:TextBox>
                   </div>
               </div>

           <div class="divRight" style="width: 250px">
                            <div class="DivFieldSection" style="width: 100%">
                                <div class="Label">تا حداکثر قیمت رهن</div>
                                <asp:TextBox runat="server" ID="txthighPricemortage" CssClass="textbox"></asp:TextBox>
                                <asp:DropDownList ID="drpUnitPriceMortgage" runat="server" CssClass="dropdown">
                            </asp:DropDownList>
                   </div>
                    </div>
          <br />
                 <div class="divRight" style="width: 250px">

                          
                            <div class="DivFieldSection" style="width: 100%">

                     <div class="Label">حداقل قیمت اجاره  </div>
                                <asp:TextBox runat="server" ID="txtLowPriceRent" CssClass="textbox"></asp:TextBox>
                 </div>  

                 </div>
                        <div class="divRight" style="width: 250px">
                            <div class="DivFieldSection" style="width: 100%">
                                <div class="Label">
                                    تا
   حداکثر قیمت اجاره
                                </div>
                                <asp:TextBox runat="server" ID="txthighPriceRent" CssClass="textbox"></asp:TextBox>
                        <asp:DropDownList ID="drpUnitPriceRent" runat="server" CssClass="dropdown">
                        </asp:DropDownList>
                    </div>
                 </div>
   

          <div class="divRight" style="width: 250px">
                            <div class="DivFieldSection" style="width: 100%">
                    
                        
                                <div class="Label">حداقل قیمت   </div>
                            <asp:TextBox runat="server" ID="txtLowPrice" CssClass="textbox"></asp:TextBox>
                            </div>
                        </div>
                  <div class="divRight" style="width: 250px">
                            <div class="DivFieldSection" style="width: 100%">
                    
                             <div class="Label">تا حداکثر قیمت </div>
                            <asp:TextBox runat="server" ID="txthighPrice" CssClass="textbox"></asp:TextBox>
                            <asp:DropDownList ID="drpUnitPrice" runat="server" CssClass="dropdown">
                        </asp:DropDownList>
           
                    </div>
                      </div>
        <br />
                        <div class="divRight" style="width: 250px">
                            <div class="DivFieldSection" style="width: 100%">
                       
                            <div class="Label">سن بنا</div>
                                <asp:DropDownList ID="drpAge" runat="server" Font-Names="Tahoma"
                                Width="150px" CssClass="dropdown">
                                <asp:ListItem Value="0">انتخاب کنید</asp:ListItem>
                                <asp:ListItem Value="1">صفر</asp:ListItem>
                                <asp:ListItem Value="2">1</asp:ListItem>
                                <asp:ListItem Value="3">2</asp:ListItem>
                                <asp:ListItem Value="4">3</asp:ListItem>
                                <asp:ListItem Value="5">4</asp:ListItem>
                                <asp:ListItem Value="6">5</asp:ListItem>
                                <asp:ListItem Value="7">6</asp:ListItem>
                                <asp:ListItem Value="8">7</asp:ListItem>
                                <asp:ListItem Value="9">8</asp:ListItem>
                                <asp:ListItem Value="10">9</asp:ListItem>
                                <asp:ListItem Value="11">10</asp:ListItem>
                                <asp:ListItem Value="12">11</asp:ListItem>
                                <asp:ListItem Value="13">12</asp:ListItem>
                                <asp:ListItem Value="14">13</asp:ListItem>
                                <asp:ListItem Value="15">14</asp:ListItem>
                                <asp:ListItem Value="16">15</asp:ListItem>
                                <asp:ListItem Value="17">16</asp:ListItem>
                                <asp:ListItem Value="18">17</asp:ListItem>
                                <asp:ListItem Value="19">18</asp:ListItem>
                                <asp:ListItem Value="20">19</asp:ListItem>
                                <asp:ListItem Value="21">20</asp:ListItem>
                                <asp:ListItem Value="22">21</asp:ListItem>
                                <asp:ListItem Value="23">22</asp:ListItem>
                                <asp:ListItem Value="24">23</asp:ListItem>
                                <asp:ListItem Value="25">24</asp:ListItem>
                                <asp:ListItem Value="26">25</asp:ListItem>
                                <asp:ListItem Value="27">قدیمی</asp:ListItem>
                            </asp:DropDownList>

                            
                        </div>
                       </div>
                        <div class="divRight" style="width: 250px; float: right">
                            <div class="DivFieldSection" style="width: 100%">
                           
                            <div class="Label">تعداد اتاق خواب</div>

                                <asp:DropDownList ID="drpNumberBedroom" runat="server" Font-Names="Tahoma"
                                Width="150px" CssClass="dropdown">
                                <asp:ListItem Value="0">انتخاب کنید</asp:ListItem>
                                <asp:ListItem Value="1">1</asp:ListItem>
                                <asp:ListItem Value="2">2</asp:ListItem>
                                <asp:ListItem Value="3">3</asp:ListItem>
                                <asp:ListItem Value="4">4</asp:ListItem>
                                <asp:ListItem Value="5">5</asp:ListItem>

                            </asp:DropDownList>
                            
                            </div>
                        </div>

                        <div class="divRight" style="width: 250px; float: right">

                            <div class="DivFieldSection" style="width: 100%">
                           
                            <div class="Label">متراژ</div>
                                <asp:TextBox runat="server" ID="txtMeter" CssClass="textbox" ToolTip="" />
                              متر مربع
                           
                    </div>
</div>

                        
                        <div style="float: right; width: 98%; direction: rtl; border: 2px solid #808080; font-size: 10px;">
                                <div class="facilities_list_title">مشخصات شما</div>
                                <div class="facilities_list">
         
                          
                                <asp:Label runat="server" ID="lblName" Width="75px" Style="float: right">نام</asp:Label>
                                <asp:TextBox ID="txtName" runat="server" CssClass="textbox"></asp:TextBox>
                                <asp:RequiredFieldValidator runat="server" ValidationGroup="SaveMelk" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator3" Display="Dynamic" ControlToValidate="txtName" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>
                          
                            <div class="facilities_list">
                                <asp:Label runat="server" ID="Label4" Width="75px" Style="float: right">نام خانوادگی</asp:Label>
                                <asp:TextBox ID="txtFamily" runat="server" CssClass="textbox"></asp:TextBox>
                                <asp:RequiredFieldValidator runat="server" ValidationGroup="SaveMelk" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator6" Display="Dynamic" ControlToValidate="txtFamily" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </div> 
                            <div class="facilities_list">
                                <asp:Label runat="server" ID="Label1" Width="75px" Style="float: right">ایمیل</asp:Label>
                                <asp:TextBox ID="txtEmail" runat="server" CssClass="textbox"></asp:TextBox>
                        </div>
                           
                             <div class="facilities_list">
                                <asp:Label runat="server" ID="Label2" Width="75px" Style="float: right">تلفن ثابت</asp:Label>
                                <asp:TextBox ID="txtTell" runat="server" CssClass="textbox"></asp:TextBox>
                        </div>
                           
                           <div class="facilities_list">
                                <asp:Label runat="server" ID="Label3" Width="75px" Style="float: right">تلفن همراه</asp:Label>
                                <asp:TextBox ID="txtMobile" runat="server" CssClass="textbox"></asp:TextBox>
                                <asp:RequiredFieldValidator runat="server" ValidationGroup="SaveMelk" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator7" Display="Dynamic" ControlToValidate="txtMobile" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>
                           
                        </div>

                       </div>

                   <div id="Div3" class="DivFieldSection" style="width: 100%; float: right; text-align: center;">
                        <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" ValidationGroup="SaveMelk" OnClick="btnSubmit_Click" />
                    </div>
            </div>
                </ContentTemplate>
                <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
            </Triggers>
        </asp:UpdatePanel>
       </asp:Panel> 
</div>
    </asp:Content>