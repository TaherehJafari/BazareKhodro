<%@ Control Language="C#" AutoEventWireup="true" CodeFile="MelkSearch.ascx.cs" Inherits="Module_MelkSearch" %>

<script src='<%= ResolveUrl("~/Themes/Public/Paging/js/jquery.min.js")%>' type="text/javascript"></script>
<script type="text/javascript">
    $(document).ready(function () {





        $('#<%= drpProvince.ClientID %>').change(function () {
                var ProvinceID = $('#<%= drpProvince.ClientID %>').val();
                $('#<%=drpcity.ClientID %>').addClass("loading");
                $.ajax({
                    type: "POST",
                    url: "/WebService/WebService.asmx/getCity",
                    data: '{"ProvinceID":' + ProvinceID + '}',
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {

                        var Dropdown = $('#<%=drpcity.ClientID %>');
                        Dropdown.find('option').remove();
                        var Dropdownre = $('#<%=drpRegion.ClientID %>');
                        Dropdownre.find('option').remove();
                        Dropdownre.append(
                            $('<option></option>').val(0).html("منطقه را انتخاب کنید")
                        );

                        Dropdown.append(
                            $('<option></option>').val(0).html("شهر را انتخاب کنید")
                        );
                        $.each(response.d, function (index, item) {
                            Dropdown.append(
                                $('<option></option>').val(item.Id).html(item.Name)
                            );

                        });
                        $('#<%=drpcity.ClientID %>').removeClass("loading");


                    },
                    error: function () {
                        alert("Failed to load data");
                    }
                });
            });




            $('#<%= drpcity.ClientID %>').change(function () {
                var CityID = $('#<%= drpcity.ClientID %>').val();
                $('#<%=drpRegion.ClientID %>').addClass("loading");
                $.ajax({
                    type: "POST",
                    url: "/WebService/WebService.asmx/getRegion",
                    data: '{"CityID":' + CityID + '}',
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {

                        var Dropdown = $('#<%=drpRegion.ClientID %>');
                                    Dropdown.find('option').remove();
                                    Dropdown.append(
                                        $('<option></option>').val(0).html("منطقه را انتخاب کنید")
                                    );
                                    $.each(response.d, function (index, item) {
                                        Dropdown.append(
                                            $('<option></option>').val(item.Id).html(item.Name)
                                        );

                                    });
                                    $('#<%=drpRegion.ClientID %>').removeClass("loading");


                                },
                                error: function () {
                                    alert("Failed to load data");
                                }
                            });
            });




    });

</script>

<div id="MelkSearch">

    <div class="searchbox">

        <div class="SearchboxInner">
            <div class="search_col">
                <%-- <asp:Label runat="server" ID="lable1">استان</asp:Label>--%>
                <asp:DropDownList ID="drpProvince" runat="server" CssClass="selectbox"
                    Font-Names="Tahoma"
                    Width="150px">
                </asp:DropDownList>
                <%--       AutoPostBack="true" OnSelectedIndexChanged="drpProvince_SelectedIndexChanged"--%>
            </div>
            <div id="DivdrpCity" runat="server" class="search_col">
                <%-- <asp:Label runat="server" ID="lable1">استان</asp:Label>--%>
                <asp:DropDownList ID="drpcity" runat="server" CssClass="selectbox"
                    Font-Names="Tahoma"
                    Width="150px">
                    <%--     AutoPostBack="true" OnSelectedIndexChanged="drpcity_SelectedIndexChanged" Enabled="false"--%>
                </asp:DropDownList>
                <%--<asp:RequiredFieldValidator runat="server"  ValidationGroup="Search" InitialValue="0" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic" ControlToValidate="drpcity" ErrorMessage="*"></asp:RequiredFieldValidator>--%>
            </div>
            <%--style="visibility:hidden"--%>
            <div id="DivdrpRegion" runat="server" class="search_col">


                <%--<asp:Label runat="server" ID="Label1">منطقه</asp:Label>--%>
                <asp:DropDownList ID="drpRegion" runat="server" CssClass="selectbox"
                    Font-Names="Tahoma"
                    Width="150px">
                </asp:DropDownList>


            </div>

        </div>

        <div class="SearchboxInner">

            <div class="search_col">
                <%--<asp:Label runat="server" ID="Label2">نوع ملک</asp:Label>--%>
                <asp:DropDownList ID="drpMelkType" runat="server" CssClass="selectbox"
                    Font-Names="Tahoma"
                    Width="150px">
                </asp:DropDownList>
            </div>

            <div class="search_col">
                <%--<asp:Label runat="server" ID="Label3">نوع واگذاری</asp:Label>--%>
                <asp:DropDownList ID="drpAssign" runat="server" CssClass="selectbox"
                    Font-Names="Tahoma"
                    Width="150px">
                </asp:DropDownList>
                <%--  <asp:RequiredFieldValidator runat="server"  ValidationGroup="Search" InitialValue="0" ForeColor="Red" ClientIDMode="Static" ID="vldRqLastName" Display="Dynamic" ControlToValidate="drpAssign" ErrorMessage="*"></asp:RequiredFieldValidator>--%>
            </div>
        </div>

        <div class="SearchboxInner">
            <div class="search_col">
                <asp:TextBox runat="server" ID="txtLowPrice" CssClass="inputbox" placeholder="حداقل قیمت"></asp:TextBox>
            </div>
            <div class="search_col">
                <asp:TextBox runat="server" ID="txthighPrice" CssClass="inputbox" placeholder="حداکثر قیمت"></asp:TextBox>

            </div>
            <div class="search_col">
                <asp:DropDownList ID="drpUnitPrice" runat="server" CssClass="selectbox"
                    Font-Names="Tahoma"
                    Width="150px">
                </asp:DropDownList>
            </div>
        </div>


        <div class="SearchboxInner">

            <div class="search_col">
                <%--  <asp:Label runat="server" ID="Label4">متراژ</asp:Label>--%>
                <asp:DropDownList ID="drpMeter" runat="server" CssClass="selectbox"
                    Font-Names="Tahoma">
                    <asp:ListItem Value="0">متراژ</asp:ListItem>
                    <asp:ListItem Value="1">همه موارد</asp:ListItem>
                    <asp:ListItem Value="2">تا 100 متر</asp:ListItem>
                    <asp:ListItem Value="3">100 تا 150متر</asp:ListItem>
                    <asp:ListItem Value="4">150 تا 200 متر</asp:ListItem>
                    <asp:ListItem Value="5">200 تا 250 متر</asp:ListItem>
                    <asp:ListItem Value="6">250 به بالا</asp:ListItem>

                </asp:DropDownList>
            </div>
            <div class="checkbox_col">
                <asp:CheckBoxList ID="chFacility" CssClass="chboxSearch" runat="server" RepeatDirection="Horizontal">
                    <asp:ListItem Value="2">پارکینگ</asp:ListItem>
                    <asp:ListItem Value="21">آسانسور</asp:ListItem>
                    <asp:ListItem Value="3">انباری</asp:ListItem>
                </asp:CheckBoxList>
            </div>

            <div class="btn_col">
                <asp:Button runat="server" CssClass="btn" ID="btnSearch" OnClick="btnSearch_Click" />

            </div>
        </div>



    </div>

</div>


