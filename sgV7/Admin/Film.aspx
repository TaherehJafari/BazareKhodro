<%@ Page Title="" Language="C#" EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="Film.aspx.cs" Inherits="Admin_FilmAdd" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>


<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>

<asp:content id="Content1" contentplaceholderid="head" runat="server">
 
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <script type="text/javascript">
        
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }
        function OpenMenu(Id, Type, IsImage,EventId) {

            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=FilmAdd.aspx?Id=' + Id + '&IdParent=' + Type + '&IsFilm=' + IsImage + '&EventId=' + EventId + '></iframe>');
            $("#Add").dialog('open');

        }
        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";

        }
        function SelectAllCheckboxes(chk) {
            $('#<%=grdFilm.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

      


        function RefreshPage() {

          
            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");

            $("#Add").dialog('close');

        }

        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdFilm.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
                if (this.checked == true) {
                    isSelected = 1;
                }
            });
            if (isSelected == 0) {
                alert('هیچ سطری انتخاب نشده است ');
                return false;
            }
            else {
                if (confirm('آیا برای حذف مطمئن هستید؟') == true)
                    return true;
                else
                    return false;

            }
        }
    </script>

      <script type="text/javascript">
          function GetScriptVideo(Idfilm) {


              var i = { Id: Idfilm };

              $.ajax({
                  type: "POST",
                  url: "/WebService/WebService.asmx/GetVideoScript",
                  data: JSON.stringify(i),
                  async: false,
                  processData: false,
                  contentType: "application/json; charset=utf-8",
                  dataType: "json",
                  success: function (r) {

                      let copyFrom = document.createElement("textarea");
                      document.body.appendChild(copyFrom);
                      copyFrom.textContent = r.d;
                      copyFrom.select();
                      document.execCommand("copy");
                      copyFrom.remove();
                      alert("کد نمایش برای فیلم فوق، در کلیپ بورد قرار گرفت")

                  },
                  error: function (e) {
                      alert(e.error());
                  }
              });
          }
       </script> 

    


</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="server">
    <input id="copyText" value="" type="text" style="visibility:hidden" />
    <div id="Add" style="overflow: none; display: none">
    </div>
    <asp:Panel ID="Panel5" GroupingText="" Style="direction: rtl; font-family: Tahoma"
        runat="server">
          <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                </Triggers>
                <ContentTemplate>
       
        <asp:Panel ID="Panel1" GroupingText="فیلم ها" Style="direction: rtl" runat="server">

            <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" runat="server" CssClass="innerserchdiv">
        <table class="Search">
            <tr>
                <td>عنوان</td>
                <td>
                    <asp:TextBox ID="txtTitle" Style="width: 200px" runat="server"></asp:TextBox></td>

            </tr>

            <tr>
                <td colspan="4">
                    <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو"
                        OnClick="btnSubmit_Click" />
                </td>
            </tr>
        </table>


    </asp:Panel>
            <div class="DivFieldSection">
          
                <asp:ImageButton ID="btnAdd" ImageUrl="~/Themes/Admintheme/Image/add.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                    runat="server" />

                     

                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" " data-toggle="tooltip" data-original-title="Default tooltip" alternatetext="جستجو" title="جستجو" />

                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click" ImageUrl="~/Themes/Admintheme/Image/Refresh.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                    runat="server" />
            </div>
        </asp:Panel>
       
        <asp:Panel ID="Panel2"  GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
         
                    <asp:HiddenField ID="hfId" runat="server" />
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
                    <asp:GridView ID="grdFilm" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="false"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id,Image" OnPageIndexChanging="grdFilm_PageIndexChanging" OnRowDataBound="grdFilm_RowDataBound"  OnRowCommand="grdFilm_RowCommand" >
                        <Columns>
                            <asp:TemplateField ItemStyle-Width="6%">
                                <HeaderTemplate>
                                    <table cellpadding="0" cellspacing="0" style="width: 100%">
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                            </td>
                                            <td>
                                                <asp:ImageButton ID="imgBtnDelete" CommandName="DeleteAllRow" ImageUrl="~/Themes/Admintheme/Image/Grid/deletet.png"
                                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف" Visible='<%#(bool)Check(1) %>'
                                                    OnClientClick="javascript:return DeleteAll(this)" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chbDelete" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            
                            <asp:BoundField DataField="Title" HeaderText="عنوان" />
                            <asp:BoundField DataField="Summery" ItemStyle-Width="40%" HeaderText="توضیحات" />
                            <asp:TemplateField HeaderText="تاریخ">
                                <ItemTemplate>
                                    <asp:Label ID="lblDate" runat="server" Text=<%#Helper.GetFarsiDate(DateTime.Parse(Eval("CreatDate").ToString()),true) %>></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            
                            <asp:BoundField DataField="CreatBy" HeaderText="کاربر" />

                           

                            <asp:TemplateField>
                                <ItemTemplate>

                                     <asp:HiddenField ID="hfEventId" Value='<%#Eval("ProductId").ToString() %>' runat="server" />
                                    <asp:ImageButton ID="btnKeywordAdd" Visible='<%#(bool)Check(72) %>' PostBackUrl='<%# "~/Admin/Keyword.aspx?Id="+Eval("Id")+"&Type="+(int)Portal.EnumHelper.EnumTableType.GalleryFilm %>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/Keyword.png"
                                        Width="15px" Height="15px"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="کلمات کلیدی " ToolTip="کلمات کلیدی " />
                                      <asp:ImageButton ID="btnsetting" PostBackUrl='<%# "~/Admin/PageSetting.aspx?Id="+Eval("Id")+"&Type="+(int)Portal.EnumHelper.EnumTableType.GalleryFilm%>' runat="server" ImageUrl="~/Themes/Admintheme/Image/setting.png"
                                        Width="15px" Height="15px"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="تنظیمات صفحه" ToolTip="تنظیمات صفحه" />
                                  
                                    <%--<input id="Button1" style="background: url('../Themes/Admintheme/Image/Grid/dt.png') no-repeat" onclick='<%# "GetScriptVideo(" +Eval("Id") + " );" %>' type="button" title="کد نمایش فیلم"  />--%>

                                   


                                    <asp:ImageButton ID="btnComment" CommandName="Comment" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/user_blue_edit.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="نظرات" ToolTip="نظرات" Visible='<%#(bool)Check(14) %>'
                                        Width="15px" Height="15px" CommandArgument='<%# Eval("Id")%>' />

                                     <asp:ImageButton ID="btnCodeForFilm" runat="server" OnClientClick='<%# "GetScriptVideo(" +Eval("Id") + " );" %>' ImageUrl="~/Themes/Admintheme/Image/Grid/icon2.jpg"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="کد نمایش فیلم" ToolTip="کد نمایش فیلم" Visible='<%#(bool)Check(14) %>'
                                        Width="15px" Height="15px" CommandArgument='<%# Eval("Id")%>' />


                                    <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش" Visible='<%#(bool)Check(2) %>'
                                        Width="15px" Height="15px" CommandArgument='<%# Eval("Id").ToString()+"~"+Eval("ProductId").ToString()%>' />

                                    <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png" Visible='<%#(bool)Check(1) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />
                                </ItemTemplate>
                                <ItemStyle></ItemStyle>
                            </asp:TemplateField>


                        </Columns>
                        <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>
                        <HeaderStyle CssClass="HeadGrid" />
                        <PagerSettings Position="TopAndBottom" />
                    </asp:GridView>

                    <div class="footer-data">
                        <asp:PlaceHolder ID="Pg" runat="server">
                            <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                    </div>

      </asp:Panel>
     </ContentTemplate>
            </asp:UpdatePanel>
    </asp:Panel>

    <script type="text/javascript">

        function copyToClipboard(value) {
            alert('sdsdsd')
            //var aux = document.createElement("input");
            //aux.setAttribute("value", value);
            //document.body.appendChild(aux);
            //aux.select();
            //document.execCommand("copy");
            //// Remove it from the body
            //document.body.removeChild(aux);
        }
    </script>

    <script type="text/javascript">
        $(document).ready(function () {
            $("#Add").dialog({
                autoOpen: false,
                width: 800,
                modal: true


            });
        });

        function pageLoad(sender, args) {
            if (args.get_isPartialLoad()) {
                $("#Add").dialog({
                    autoOpen: false,
                    width: 800,
                    modal: true


                });
            }
        }
    </script>
     <script type="text/javascript">

                function copyToClipboard() {
                    var copyText = document.getElementById("copyText");
                    $('#copyText').val(r.d)


                    copyText.select();
                    alert("Copied the text: " + copyText.value);
                    document.execCommand("copy");
                }
    </script>
</asp:content>
