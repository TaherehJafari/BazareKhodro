<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FormBuilderPrice.aspx.cs" Inherits="Admin_FormBuilderPrice" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <link href="../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../Themes/Admin/Js/jquery.blockUI.js"></script>
    <link href="../Themes/ModuleCss/Form.css" rel="stylesheet" />
    <link href="../Themes/Public/Paging/datepicker/Js/css/jquery-ui-1.8.14.css" rel="stylesheet" type="text/css" />
    <title></title>
    <script type="text/javascript">

        function fail(message) {
            alert(message);
        }

      <%--  function checkRadioBtn(id) {
            var gv = document.getElementById('<%=grdFormPrice.ClientID %>');
            for (var i = 1; i < gv.rows.length; i++) {
                var radioBtn = gv.rows[i].cells[0].getElementsByTagName("input");
                var title = gv.rows[i].cells[4].getElementsByTagName("input")[0].value;
                if (radioBtn[0].id != id.id) {
                    radioBtn[0].checked = false;
                }
                if (radioBtn[0].checked == true) {
                    $.ajax({
                        type: "POST",
                        url: "FormBuilderPrice.aspx/Update",
                        data: '{"fkId":"' + radioBtn[1].value + '","price":"' + gv.rows[i].cells[1].innerText + '","title":"' + title + '"}',
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            alert("با موفقیت ثبت شد");
                        },
                        error: function (msg) {
                            alert("ثبت رکورد با مشکل مواجه شد");
                        }
                    });
                }
            }
        }--%>

    </script>
    <style>
        #rdPrice label {
            margin-left: 8px;
        }
    </style>
</head>
<body style="padding: 10px">
    <form id="form1" runat="server">


        <asp:PlaceHolder ID="PlcAdd" Visible="false" runat="server">

            <asp:RadioButtonList ID="rdPrice" runat="server" AutoPostBack="true" RepeatColumns="3" RepeatLayout="Table" OnSelectedIndexChanged="rdPrice_SelectedIndexChanged">

                <asp:ListItem Text="از نوع عددی" Selected="True" Value="1"></asp:ListItem>
                <asp:ListItem Text="از نوع عملیات" Value="2"> </asp:ListItem>
                <asp:ListItem Text="از نوع فیلد" Value="3"> </asp:ListItem>

            </asp:RadioButtonList>

            <asp:PlaceHolder ID="PlcNumber" runat="server" Visible="true">قیمت: 
                <asp:TextBox ID="txtPrice" runat="server" CssClass="form-control" Style="width: auto; display: inline-block"></asp:TextBox>
                <asp:RegularExpressionValidator ValidationGroup="Save" ID="RegularExpressionValidator1" ControlToValidate="txtPrice" runat="server" ErrorMessage="فقط عدد وارد نمایید" ValidationExpression="\d+"></asp:RegularExpressionValidator>
            </asp:PlaceHolder>

            <asp:PlaceHolder ID="PlcOperation" runat="server" Visible="false">

                <asp:DropDownList ID="drpOperation" runat="server" CssClass="form-control" Style="width: auto; display: inline-block; margin-left: 15px;">
                    <asp:ListItem Text="جمع" Value="+"></asp:ListItem>
                    <asp:ListItem Text="تفریق" Value="-"></asp:ListItem>
                    <asp:ListItem Text="ضرب" Value="*"></asp:ListItem>
                    <asp:ListItem Text="تقسیم" Value="/"></asp:ListItem>
                    <asp:ListItem Text="پرانتز)" Value="("></asp:ListItem>
                    <asp:ListItem Text="پرانتز(" Value=")"></asp:ListItem>
                </asp:DropDownList>

            </asp:PlaceHolder>

            <asp:PlaceHolder ID="PlcField" runat="server" Visible="false">
                <asp:DropDownList ID="drpField" runat="server" CssClass="form-control" Style="width: auto; display: inline-block">
                </asp:DropDownList>
                <p>فیلد های تاثیر در قیمت باید فیلد هایی باشند که :</p>
                <p>1. مقدار تعریف شده باشد </p>
                <p>2. از نوع فیلد های اجباری باشند</p>
            </asp:PlaceHolder>

            <asp:Button ID="btnAdd" runat="server" Text="اضافه کردن به فرمول" OnClick="btnAdd_Click" CssClass="btn btn-primary" />
            <p></p>

            <div style="direction: ltr; float: left; background: #ffe2c4; padding: 0 5px; width: 100%;">
                <asp:Repeater ID="rpPrice" runat="server" OnItemCommand="rpPrice_ItemCommand">
                    <ItemTemplate>

                        <span style="float: left;">
                            <%#Eval("Name")%>
                            <asp:ImageButton ID="btnImage" CommandName="deleteRow" CommandArgument='<%#Eval("Row")%>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Delete.png"
                                data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                Width="15px" Height="15px" />
                        </span>
                    </ItemTemplate>



                </asp:Repeater>
            </div>

            <asp:HiddenField ID="hfId" runat="server" />

            <asp:PlaceHolder ID="PlcSubmit" runat="server" Visible="false">متن نمایش مبلغ<asp:TextBox CssClass="form-control" Style="width: auto" ID="txtDecPrice" TextMode="MultiLine" runat="server"></asp:TextBox><p>(استفاده {0}  هر جا از متن که می خواهید از قیمت استفاده کنید و{1} در صورتی که در فرمول از فیلد ها استفاده کردید )</p>

                <asp:Button ID="btnSave" runat="server" Text="چک فرمول و ثبت" OnClick="btnSave_Click" CssClass="btn btn-info" Style="margin-bottom: 8px;" />
            </asp:PlaceHolder>

        </asp:PlaceHolder>
        <asp:Button ID="btnNew" runat="server" Text="+ جدید" OnClick="btnNew_Click" CssClass="btn btn-success" Style="margin-bottom: 8px; font-weight: bold;" />



        <asp:GridView ID="grdFormPrice" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" CssClass="table-data"
            PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
            DataKeyNames="Id" OnRowCommand="grdFormPrice_RowCommand">
            <Columns>
                <%--<asp:TemplateField HeaderText="قیمت پیش فرض">
                    <ItemTemplate>
                        <asp:RadioButton Checked='<%# Eval("Formul").ToString()==Eval("price").ToString()  ?true:false%>' Width="15px" ID="RowSelector" runat="server" onclick="checkRadioBtn(this);" Visible='<%# Convert.ToInt32(Eval("FormType"))==3  ?true:false%>'/>
                        <asp:HiddenField ID="HiddenField1" Value='<%# Eval("FormBuilderInfoId")%>' runat="server"/>
                    </ItemTemplate>
                </asp:TemplateField>  --%>              
                <asp:BoundField DataField="Formul" HeaderText="قیمت" />
                <asp:BoundField DataField="Description" HeaderText="توضیحات" />
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png" 
                            Width="15px" Height="15px" ToolTip="ویرایش" AlternateText="ویرایش" CommandArgument='<%# Eval("Id")%>' data-toggle="tooltip" data-original-title="Default tooltip" />

                        <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                            CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png"
                            CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" ToolTip="حذف" AlternateText="حذف" data-toggle="tooltip" data-original-title="Default tooltip" />
                    </ItemTemplate>
                    <ItemStyle></ItemStyle>
                </asp:TemplateField>
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:HiddenField ID="key" runat="server" Value='<%#Eval("Title") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <EmptyDataTemplate>
                تاکنون هیچ اطلاعاتی ثبت نشده است
            </EmptyDataTemplate>
            <HeaderStyle CssClass="HeadGrid" />
            <PagerSettings Position="TopAndBottom" />
        </asp:GridView>
    </form>
</body>
</html>
