<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Bime.ascx.cs" Inherits="Module_Bime" %>


<%--<asp:ScriptManager ID="ScriptManager1" runat="server"/>--%>
<asp:UpdatePanel ID="updatePanelListboxes" runat="server" UpdateMode="Conditional">
    <ContentTemplate>

<div class="DivFieldsContainerSection formbtn">
    <div class="centerform">
    <div class="Clear row1">
        <div class="divRight">
            <div class="DivFieldSection">
                <div class="Label itemlable">نوع در خواست: </div>
                <asp:DropDownList ID="drpBimeType" runat="server"
               
                   >
                </asp:DropDownList>
                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator2" Display="Dynamic" ValidationGroup="bime" ForeColor="Red" InitialValue="" ControlToValidate="drpBimeType" ErrorMessage="*" ></asp:RequiredFieldValidator>
           
            </div>
        </div>
    </div>
   
    <div class="Clear row2">
        <div class="divRight">
            <div class="DivFieldSection">
                <div class="Label">نام و نام خانوادگی</div>
                <asp:TextBox runat="server" ID="txtName" ToolTip="" />
                <asp:RequiredFieldValidator runat="server" ID="rqnam" Display="Dynamic" ValidationGroup="bime" ForeColor="Red" ControlToValidate="txtName" ErrorMessage="*" ></asp:RequiredFieldValidator>
            </div>
        </div>
    </div>
 
        <div class="Clear row6">
        <div class="divRight">
            <div class="DivFieldSection">
                <div class="Label">موبایل</div>
                <asp:TextBox runat="server" ID="txtMobile" ToolTip="" />
          <asp:RegularExpressionValidator  ID="rqmob" runat="server" ControlToValidate="txtMobile" Display="Dynamic" ValidationGroup="bime" ForeColor="red" CssClass="formerror"
                                            ErrorMessage="تلفن همراه وارد شده صحیح نیست" ValidationExpression="^\d{11}"> </asp:RegularExpressionValidator>
  
                  </div>
        </div>
    </div>

    <div class="Clear row3">
        <div class="divRight ostan">
            <div class="DivFieldSection">
                <div class="Label">استان</div>
                <asp:DropDownList ID="DrpProvince" runat="server" AutoPostBack="true" OnSelectedIndexChanged="DrpProvince_SelectedIndexChanged"
                    
                  >
                </asp:DropDownList> 
                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator1" Display="Dynamic" ValidationGroup="bime" ForeColor="Red" InitialValue="" ControlToValidate="DrpProvince" ErrorMessage="*" ></asp:RequiredFieldValidator>
           
            </div>
        </div>



          <div class="Clear hiddediv" runat="server" id="dvCity" visible="false">
        <div class="divRight">
            <div class="DivFieldSection">
                <div class="Label">شهر: </div>
                <asp:DropDownList ID="drpCity" runat="server" 
                    
                   >
                </asp:DropDownList>
            </div>
        </div>
    </div>



    </div>

  
 
    <div class="Clear row5">
        <div class="divRight">
            <div class="DivFieldSection">
                <div class="Label">تلفن ثابت</div>
                <asp:TextBox runat="server" ID="txtTell" ToolTip="" />
                
          <asp:RegularExpressionValidator  ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtTell" Display="Dynamic" ValidationGroup="bime" ForeColor="red" CssClass="formerror"
                                            ErrorMessage="تلفن ثابت وارد شده صحیح نیست" ValidationExpression="^\d{1,20}"> </asp:RegularExpressionValidator>
            </div>
        </div>
    </div>

    

    <div runat="server" id="dvShowCheck">
    <div class="Clear row7">
        <div class="divRight">
            <div class="DivFieldSection">
                <div class="Label">ایمیل</div>
                <asp:TextBox runat="server" ID="txtEmail" ToolTip="" />
                 <asp:RegularExpressionValidator ValidationGroup="bime"  runat="server" ID="rqEmail" ForeColor="Red" CssClass="formerror" Display="Dynamic"
                                            ControlToValidate="txtEmail" ErrorMessage="فرمت ایمیل صحیح نیست" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>

            </div>
        </div>
    </div>

    <div class="Clear row8">
        <div class="divRight">
            <div class="DivFieldSection">
                <div class="Label">اولویت</div>
                <asp:CheckBoxList runat="server" ID="chbPriorityIds" ToolTip="" CssClass="checkform" />
            </div>
        </div>
    </div>
    </div>

        </div>

    <div class="centerformbtn">
    <div id="Div3" class="DivFieldSection btnfdiv">
        <asp:Button ID="btnSubmit" runat="server" Text="ثبت درخواست مشاوره رایگان جهت انتخاب و خرید بهترین بیمه عمر" CssClass="Submit sendbtn" OnClick="btnSubmit_Click" ValidationGroup="bime"/>
        <a href="~/Home" class="mainlink">بازگشت</a>
        <asp:Label runat="server" ID="lblMsg" ForeColor="Green" CssClass="lblmsg"></asp:Label>
    </div>
        </div>
    </div>
    
    </ContentTemplate>
   <%-- <Triggers>
        <asp:PostBackTrigger ControlID="btnSubmit" />
    </Triggers>--%>
</asp:UpdatePanel>
