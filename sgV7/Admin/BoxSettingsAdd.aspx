<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BoxSettingsAdd.aspx.cs" Inherits="Admin_BoxSettings" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register TagPrefix="dx" Namespace="DevExpress.Web" Assembly="DevExpress.Web.v15.2" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <title></title>

    <script type="text/javascript">
        function OnNodesTreeViewNodeClick(s, e) {
            ddNodes.SetKeyValue(e.node.name);
            //ddNodes.SetValue(null);
            ddNodes.SetText(e.node.GetText());
            ddNodes.HideDropDown();
        }

        function OnKeyDownCmb(s, e) {
            if (e.htmlEvent.keyCode == 46 || e.htmlEvent.keyCode == 8) {
                ddNodes.SetKeyValue(null);
            }
        }
        function setValues(values) {
            document.getElementById("txtCheckedIds").value = values;
            document.getElementById("btnLoadFields").click();
        }
    </script>
</head>
<body>
    <script type="text/javascript">
        function CkeckBoxPage() {
            if (document.getElementById('ChbPage').checked) {
                $("#<%=ShowPagingSetting.ClientID%>").show();
            } else {
                $("#<%=ShowPagingSetting.ClientID%>").hide();
            }
        }

        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }
    </script>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <script type="text/javascript">
                    CkeckBoxPage();
                </script>
                <asp:PlaceHolder ID="PlcSave" runat="server">
                    <div class="DivFieldsContainerSection">
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">موضوع</div>
                                    <asp:RadioButtonList ID="rdTypeBox" RepeatColumns="5" RepeatLayout="Table" OnSelectedIndexChanged="rdTypeBox_SelectedIndexChanged"
                                        Width="500" runat="server" AutoPostBack="true">
                                    </asp:RadioButtonList>
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">عنوان</div>
                                    <asp:TextBox runat="server" ID="txtTitle" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="Clear" runat="server" id="TypeModule">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">نمایش به صورت</div>
                                    <asp:RadioButtonList ID="rdTypeModule" AutoPostBack="true" OnSelectedIndexChanged="rdTypeModule_SelectedIndexChanged" RepeatColumns="4" RepeatLayout="Table"
                                        Width="500" runat="server">
                                    </asp:RadioButtonList>
                                </div>
                            </div>
                        </div>
                        <div id="divAdvType" runat="server" visible="false">
                            <p>
                                <div class="Label">نوع آگهی</div>
                                <asp:DropDownList ID="ddlAType" runat="server">
                                </asp:DropDownList>
                            </p>
                            <p>
                                <div class="Label">گروه آگهی</div>
                                <asp:DropDownList ID="ddlACategory" runat="server">
                                </asp:DropDownList>
                            </p>
                        </div>
                        <div class="Clear" runat="server" id="Div1">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">تعداد در هر ستون</div>
                                </div>
                                <asp:DropDownList ID="drpCount" runat="server">
                                    <asp:ListItem Text="انتخاب کنید" Value="" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="2" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="3" Value="3"></asp:ListItem>
                                    <asp:ListItem Text="4" Value="4"></asp:ListItem>
                                    <asp:ListItem Text="6" Value="6"></asp:ListItem>
                                    <asp:ListItem Text="12" Value="12"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        <br />
                        <div class="Clear" runat="server" id="Display">
                            <div class="divRight view-concert" style="width: 100%">
                                <div class="DivFieldSection">
                                    <div class="Label">نحوه ی نمایش</div>
                                    <asp:RadioButtonList ID="rdDisplayId" RepeatColumns="4" RepeatLayout="Table"
                                        Width="500" runat="server">
                                    </asp:RadioButtonList>
                                </div>
                            </div>
                        </div>
                        <div runat="server" visible="false" id="CountModule">
                            <div class="divRight">
                                <div class="DivFieldSection">
                                    <div class="Label">از شماره</div>
                                    <asp:TextBox runat="server" ID="txtFromCountModule" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                </div>
                            </div>
                            <div class="divRight">
                                <div class="DivFieldSection">
                                    <div class="Label">به تعداد</div>
                                    <asp:TextBox runat="server" ID="txtCountModule" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                </div>
                            </div>
                        </div>
                        <br />
                        <asp:PlaceHolder ID="PlcPaging" runat="server">
                            <div runat="server" id="ShowPaging" class="Clear">
                                <div class="divRight">
                                    <div class="DivFieldSection">
                                        <div class="Label">نمایش صفحه بندی</div>
                                        <asp:CheckBox ID="ChbPage" runat="server" ClientIDMode="Static" onclick="CkeckBoxPage();" />
                                    </div>
                                </div>
                            </div>
                            <div runat="server" style="display: none" id="ShowPagingSetting" class="Clear">
                                <div class="divRight">
                                    <div class="DivFieldSection">
                                        <div class="Label">تعداد در هر صفحه</div>
                                        <asp:TextBox ID="txtPageCount" Text="10" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="divRight">
                                    <div class="DivFieldSection">
                                        <div class="Label">تعداد نمایش اعداد صفحه بندی</div>
                                        <asp:TextBox ID="txtNumberPage" Text="10" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </asp:PlaceHolder>
                        <br />
                        <asp:HiddenField ID="hfImagename" runat="server" />
                        <br />
                        <div class="Clear">
                            <div class="divRight">
                                <div class="DivFieldSection">
                                    <div class="Label">عکس: </div>
                                    <asp:FileUpload ID="FileUpload" runat="server" EnableViewState="true" ViewStateMode="Enabled" />
                                </div>
                            </div>
                            <br />
                            <div class="DivFieldSection">
                                <asp:Image ID="ProductImage" Visible="false" Width="50" Height="50" runat="server" />
                            </div>
                        </div>
                        <br />
                        <asp:Panel ID="PlcCustom" runat="server" Style="display: none">
                            <div class="Clear" id="Category" runat="server" visible="false">
                                <div class="divRight" style="width: 600px">
                                    <div class="DivFieldSection">
                                        <div class="Label">عنوان </div>
                                        <dx:ASPxDropDownEdit ID="ddNodes" runat="server" ClientInstanceName="ddNodes" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" Width="200px">
                                            <ClientSideEvents KeyDown="OnKeyDownCmb" />
                                            <DropDownWindowTemplate>
                                                <dx:ASPxTreeView ID="tvNodes" runat="server" ClientInstanceName="tvNodes" RightToLeft="True" KeyFieldName="Id" ParentFieldName="ParentId"
                                                    AllowSelectNode="true">
                                                    <ClientSideEvents NodeClick="OnNodesTreeViewNodeClick" />
                                                </dx:ASPxTreeView>
                                            </DropDownWindowTemplate>
                                        </dx:ASPxDropDownEdit>
                                        <div class="DivFieldSection">
                                            <asp:Button ID="btnSearch" runat="server" Text="جست و جو" CssClass="Submit" OnClick="btnSearch_Click" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <dx:ASPxTreeList ID="treeList" runat="server" AutoGenerateColumns="False" Width="50%"
                                KeyFieldName="Id" ParentFieldName="ParentId" AutoGenerateServiceColumns="True"
                                RightToLeft="True" DataCacheMode="Enabled"  CssPostfix="Aqua" Theme="Aqua" 
                                CssFilePath="~/App_Themes/Aqua/{0}/styles.css"
                                SettingsPager-AlwaysShowPager="True" SettingsPager-NumericButtonCount="50">
                                <Images SpriteCssFilePath="App_Themes/Aqua/{0}/sprite.css">
                                    <LoadingPanel Url="App_Themes/Aqua/TreeList/Loading.gif">
                                    </LoadingPanel>
                                </Images>
                                <SettingsLoadingPanel ImagePosition="Top" />
                                <Settings GridLines="Both" />
                                <SettingsBehavior AllowFocusedNode="True" FocusNodeOnLoad="false" />
                                <ClientSideEvents />
                                <Columns>
                                    <dx:TreeListTextColumn Caption="Check " FieldName="Check" Visible="false" VisibleIndex="0"
                                        HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Right">
                                        </CellStyle>
                                    </dx:TreeListTextColumn>
                                    <dx:TreeListTextColumn Caption="عنوان " FieldName="Title" VisibleIndex="1"
                                        HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Right">
                                        </CellStyle>
                                    </dx:TreeListTextColumn>
                                    <dx:TreeListTextColumn Caption=" " FieldName="Description" VisibleIndex="2"
                                        HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Right">
                                        </CellStyle>
                                    </dx:TreeListTextColumn>
                                    <dx:TreeListTextColumn Caption=" " FieldName="ProductId" VisibleIndex="3" Visible="false"
                                        HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Right">
                                        </CellStyle>
                                    </dx:TreeListTextColumn>
                                    <%-- دکمه های موجود در درخت --%>
                                </Columns>
                                <Styles CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua">
                                    <Node Font-Size="9pt">
                                    </Node>
                                    <CustomizationWindowContent VerticalAlign="Top">
                                    </CustomizationWindowContent>
                                </Styles>
                                <ImagesEditors>
                                    <DropDownEditDropDown>
                                        <SpriteProperties HottrackedCssClass="dxEditors_edtDropDownHover_Aqua" PressedCssClass="dxEditors_edtDropDownPressed_Aqua" />
                                    </DropDownEditDropDown>
                                    <SpinEditIncrement>
                                        <SpriteProperties HottrackedCssClass="dxEditors_edtSpinEditIncrementImageHover_Aqua"
                                            PressedCssClass="dxEditors_edtSpinEditIncrementImagePressed_Aqua" />
                                    </SpinEditIncrement>
                                    <SpinEditDecrement>
                                        <SpriteProperties HottrackedCssClass="dxEditors_edtSpinEditDecrementImageHover_Aqua"
                                            PressedCssClass="dxEditors_edtSpinEditDecrementImagePressed_Aqua" />
                                    </SpinEditDecrement>
                                    <SpinEditLargeIncrement>
                                        <SpriteProperties HottrackedCssClass="dxEditors_edtSpinEditLargeIncImageHover_Aqua"
                                            PressedCssClass="dxEditors_edtSpinEditLargeIncImagePressed_Aqua" />
                                    </SpinEditLargeIncrement>
                                    <SpinEditLargeDecrement>
                                        <SpriteProperties HottrackedCssClass="dxEditors_edtSpinEditLargeDecImageHover_Aqua"
                                            PressedCssClass="dxEditors_edtSpinEditLargeDecImagePressed_Aqua" />
                                    </SpinEditLargeDecrement>
                                </ImagesEditors>
                                <SettingsPager AlwaysShowPager="True" NumericButtonCount="50">
                                </SettingsPager>
                                <%--<ClientSideEvents SelectionChanged="function(s, e) {   s.GetSelectedNodeValues('Id', setValues);   }" />--%>
                                <SettingsCustomizationWindow Enabled="True" />
                                <SettingsSelection Enabled="true" Recursive="true" />
                            </dx:ASPxTreeList>
                        </asp:Panel>
                        <asp:Panel ID="PlcFields" runat="server" Style="display: none">
                            <asp:Button ID="btnLoadFields" Text="نمایش فیلدهای مشترک" runat="server" OnClick="btnLoadFields_Click" />
                            <input id="txtCheckedIds" style="display: none" runat="server" type="text" />
                            <asp:Repeater ID="repProductDetail" runat="server" OnItemDataBound="repProductDetail_ItemDataBound">
                                <HeaderTemplate>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <div class="CategoryTypeLiteralDiv" style="float: right; width: 100%; color: #000; text-align: right; direction: rtl;">
                                        <div class="product_titlesearch">
                                            <asp:CheckBox runat="server" ID="chbOneValue" Visible="false" />
                                            <asp:Label runat="server" ID="lblTitle" Text='<%#Eval("Title")%>'></asp:Label>
                                        </div>
                                        <asp:HiddenField runat="server" ID="hfAttribute" Value='<%#Eval("Id")%>' />
                                        <asp:HiddenField runat="server" ID="hfType" Value='<%#Eval("Type")%>' />
                                        <asp:CheckBoxList CssClass="CategoryTypeLiteralDiv_ch" AutoPostBack="true" OnSelectedIndexChanged="chboxValueList_SelectedIndexChanged" runat="server" ID="chboxValueList" Visible="false"></asp:CheckBoxList>
                                        <asp:DropDownList CssClass="form-control" runat="server" AutoPostBack="true" ID="drpValueList" OnSelectedIndexChanged="drpValueList_SelectedIndexChanged" Visible="false"></asp:DropDownList>
                                        <asp:HiddenField runat="server" ID="hfDrpPrevValue" />
                                        <div class="details">
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                        </asp:Panel>
                        <br />
                        <div class="DivFieldSection">
                            <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
                            <asp:Button ID="btnDeleteImage" runat="server" Text="حذف عکس" CssClass="Submit" Visible="false" OnClick="btnDeleteImage_Click1" />
                        </div>
                </asp:PlaceHolder>
                <asp:PlaceHolder ID="PlcScript" runat="server" Visible="false">
                    <asp:TextBox ID="lblScript" Width="100%" TextMode="MultiLine" Rows="10" runat="server">
<div class="col-md-12 col-sm-12 col-xs-12 data-box noPad" Id="LoadData_IdBlogPost_"><div class="col-md-12 col-sm-12 col-xs-12" Id="LoadDataBody_IdBlogPost_"></div>
    <div class="col-md-12 col-sm-12 col-xs-12" Id="LoadDataFooter_IdBlogPost_" ></div> </div>
 <script type="text/javascript"> 
                    if (!$("link[href='/Themes/ModuleCss/paging.css']").length)
                        $('<link href="/Themes/ModuleCss/paging.css" rel="stylesheet">').appendTo("head");
                    var Count_IdBlogPost_ = 0;
                    var PageCount_IdBlogPost_ = 0;
                    var PageNumber_IdBlogPost_ = 0;
                    function Getdata_IdBlogPost_(PageIndexing, ShowPaging) {
                        var i = { Id: _IdBlogPost_, ShowPage: ShowPaging, PageIndex: PageIndexing };
                        $.ajax({
                            type: "POST",
                            url: "/WebService/WebService.asmx/GetUserControlScript",
                            data: JSON.stringify(i),
                            contentType: "application/json; charset=utf-8",
                            dataType: "json",
                            success: function (r) {
                                if (r.d.Count != null)
                                    Count_IdBlogPost_ = r.d.Count;
                                if (r.d.PageCount != null)
                                    PageCount_IdBlogPost_ = r.d.PageCount;
                                if (r.d.PageNumber != null)
                                    PageNumber_IdBlogPost_ = r.d.PageNumber - 1;
                                GetPagingDone_IdBlogPost_(PageIndexing, Count_IdBlogPost_, PageCount_IdBlogPost_, PageNumber_IdBlogPost_);
                                $('#LoadDataBody_IdBlogPost_').html(r.d.Body);
                            }, error: function (e) {
                            }
                        });
                    } Getdata_IdBlogPost_(1, true);
                    function GetPagingDone_IdBlogPost_(CurentPage, totalCount, pageSize, CountPage) {
                        var pageno = 0; var start = 0; var loop = Math.ceil(totalCount / pageSize); var remainder = totalCount % pageSize; var StartPage = (CurentPage % CountPage != 0 ? CurentPage - (CurentPage % CountPage) : CurentPage - CountPage) + 1; var End = StartPage + CountPage < loop ? StartPage + CountPage : loop; var i; var Link = ""; var Next = ""; var Prev = "";
                        for (i = StartPage; i <= End; i++) {
                            pageno = i;
                            if (CurentPage == pageno) {
                                if (pageno != loop)
                                    Next = "<a class='pagenav'    href=\"javascript:Getdata_IdBlogPost_('" + (parseInt(CurentPage) + 1) + "','false')\" >  « </a>";
                                if (pageno != 1)
                                    Prev = "<a class='pagenav'   href=\"javascript:Getdata_IdBlogPost_('" + (parseInt(CurentPage) - 1) + "','false')\" >  » </a>";
                            }
                            Link = Link + "<a class=\" " + (CurentPage == pageno ? "pagenav Pageactive" : "pagenav") + "\"  title=\"" + pageno + "\" href=\"javascript:Getdata_IdBlogPost_('" + (pageno).toString() + "','false')\" >" + pageno + "</a>";
                            start += pageSize;
                        }
                        $('#LoadDataFooter_IdBlogPost_').html(Link);
                        if (loop > CountPage) {
                            $('#LoadDataFooter_IdBlogPost_').prepend(Prev);
                            $('#LoadDataFooter_IdBlogPost_').prepend("<a class=\"pagenav\"    href=\"javascript:Getdata_IdBlogPost_('" + 1 + "','false')\" >  »» </a>");

                            $('#LoadDataFooter_IdBlogPost_').append(Next);
                            $('#LoadDataFooter_IdBlogPost_').append("<a class=\"pagenav\"   href=\"javascript:Getdata_IdBlogPost_('" + loop + "','false')\" > ««  </a>");
                        }
                    }
    </script> 
                    </asp:TextBox>
                </asp:PlaceHolder>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="treeList" />
                <asp:PostBackTrigger ControlID="btnSubmit" />
            </Triggers>
        </asp:UpdatePanel>
    </form>
    <%--          <script type="text/javascript"> 
                                      if (!$("link[href='/Themes/ModuleCss/paging.css']").length)
                                          $('<link href="/Themes/ModuleCss/paging.css" rel="stylesheet">').appendTo("head");
                                      var Count_IdBlogPost_ = 0;
                                      var PageCount_IdBlogPost_ = 0;
                                      var PageNumber_IdBlogPost_ = 0;
                                      function Getdata_IdBlogPost_(PageIndexing, ShowPaging) {
                                          var i = { Id: _IdBlogPost_, ShowPage: ShowPaging, PageIndex: PageIndexing };
                                          $.ajax({
                                              type: "POST",
                                              url: "/WebService/WebService.asmx/GetUserControl",
                                              data: JSON.stringify(i),
                                              contentType: "application/json; charset=utf-8",
                                              dataType: "json",
                                              success: function (r) {
                                                  if (r.d.Count != null)
                                                      Count_IdBlogPost_ = r.d.Count;
                                                  if (r.d.PageCount != null)
                                                      PageCount_IdBlogPost_ = r.d.PageCount;
                                                  if (r.d.PageNumber != null)
                                                      PageNumber_IdBlogPost_ = r.d.PageNumber - 1;
                                                  GetPagingDone_IdBlogPost_(PageIndexing, Count_IdBlogPost_, PageCount_IdBlogPost_, PageNumber_IdBlogPost_);
                                                  $('#LoadDataBody_IdBlogPost_').html(r.d.Body);
                                              }, error: function (e) {
                                              }
                                          });
                                      } Getdata_IdBlogPost_(1, true);

                                      function GetPagingDone_IdBlogPost_(CurentPage, totalCount, pageSize, CountPage) {
                                          var pageno = 0; var start = 0; var loop = Math.ceil(totalCount / pageSize); var remainder = totalCount % pageSize; var StartPage = (CurentPage % CountPage != 0 ? CurentPage - (CurentPage % CountPage) : CurentPage - CountPage) + 1; var End = StartPage + CountPage < loop ? StartPage + CountPage : loop; var i; var Link = ""; var Next = ""; var Prev = "";
                                          for (i = StartPage; i <= End; i++) {
                                              pageno = i;
                                              if (CurentPage == pageno) {
                                                  if (pageno != loop)
                                                      Next = "<a class='pagenav'    href=\"javascript:Getdata_IdBlogPost_('" + (parseInt(CurentPage) + 1) + "','false')\" >  « </a>";
                                                  if (pageno != 1)
                                                      Prev = "<a class='pagenav'   href=\"javascript:Getdata_IdBlogPost_('" + (parseInt(CurentPage) - 1) + "','false')\" >  » </a>";
                                              }
                                              Link = Link + "<a class=\" " + (CurentPage == pageno ? "pagenav Pageactive" : "pagenav") + "\"  title=\"" + pageno + "\" href=\"javascript:Getdata_IdBlogPost_('" + (pageno).toString() + "','false')\" >" + pageno + "</a>";
                                              start += pageSize;
                                          }
                                          $('#LoadDataFooter_IdBlogPost_').html(Link);
                                          if (loop > CountPage) {
                                              $('#LoadDataFooter_IdBlogPost_').prepend(Prev);
                                              $('#LoadDataFooter_IdBlogPost_').prepend("<a class=\"pagenav\"    href=\"javascript:Getdata_IdBlogPost_('" + 1 + "','false')\" >  »» </a>");

                                              $('#LoadDataFooter_IdBlogPost_').append(Next);
                                              $('#LoadDataFooter_IdBlogPost_').append("<a class=\"pagenav\"   href=\"javascript:Getdata_IdBlogPost_('" + loop + "','false')\" > ««  </a>");

                                          }

                                      }
    </script> --%>
</body>
</html>
