<%@ Page Title="" Language="C#" EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="Param.aspx.cs" Inherits="Admin_Info" %>

<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title></title>

    <link href="../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../Themes/Admin/Js/jquery.blockUI.js"></script>
    <title></title>


    <script type="text/javascript">
        $(document).ready(function () {
            $.blockUI({ message: null });
        });
        function SuccessSubmit() {
            alert("ثبت با موفقیت انجام شد");
        }

        function fail(Msg) {
            alert(Msg);
        }
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $(window).load(function () { $.unblockUI(); });
        });
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="Add" style="overflow: none; display: none">
    </div>

    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl; font-family: Tahoma"
        runat="server">
        &nbsp;<asp:Panel ID="Panel1" GroupingText="اطلاعات متنی" Style="direction: rtl" runat="server">

            <div class="DivFieldSection">
                <div class="Label">موضوع: </div>
                <asp:DropDownList ID="drpPublic" runat="server"
                    Font-Names="Tahoma" AutoPostBack="true"
                    Width="150px"
                    OnSelectedIndexChanged="drpPublic_SelectedIndexChanged">
                </asp:DropDownList>

            </div>

        </asp:Panel>
        <br />
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="drpPublic" EventName="selectedindexchanged" />


                </Triggers>
                <ContentTemplate>
                    <asp:UpdateProgress ID="updateProgress" runat="server">
                        <ProgressTemplate>
                            <div>
                                <div class="raDiv">
                                </div>
                                <div class="raTransp">
                                </div>
                            </div>
                        </ProgressTemplate>
                    </asp:UpdateProgress>

                    <contenttemplate>
               <div class="DivFieldSection"  >
        <div  class="Label">عنوان: </div>

        <asp:TextBox ID="txtTitle" runat="server"></asp:TextBox>
                   
         </div>
      
      
   <div class="DivFieldsContainerSection">
    
         <br />
        <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">متن</div>
                    <dx:ASPxHtmlEditor ID="txtDescriprion"  Width="600px"  RightToLeft="True"     runat="server">
                                    <SettingsHtmlEditing AllowFormElements="True" AllowHTML5MediaElements="true" AllowScripts="true" />
                              <SettingsImageUpload UploadImageFolder="~/Upload/Info/"  />
                            </dx:ASPxHtmlEditor>
        <asp:RequiredFieldValidator runat="server" ForeColor="Red"   ClientIDMode="Static" ID="vldRqDescroption" Display="Dynamic" ControlToValidate="txtDescriprion" ErrorMessage="*"></asp:RequiredFieldValidator>
      </div>
            </div>
         </div>
         <br />
        <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">نمایش</div>
             <asp:CheckBox ID="ChbIsShow" Checked="true" runat="server" />
      </div>
            </div>
         </div>
         <br />
      <br />
          <div id="Div3" class="DivFieldSection">
<asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit"  onclick="btnSubmit_Click" />
          </div>
</contenttemplate>
                </ContentTemplate>
            </asp:UpdatePanel>
        </asp:Panel>
    </asp:Panel>
</asp:Content>
