<%@ Control Language="C#" AutoEventWireup="true" CodeFile="SearchNested.ascx.cs" Inherits="Module_SearchNested" %>
<style>
    .w-30 {
        width: 30%;
        display: inline-block;
    }

        .w-30 .form-control {
            width: 80%;
            border-radius: 40px;
        }

    .btn-pink {
        color: #fff;
        background-color: #ec167f;
        border-color: #ec167f;
        border-radius: 40px;
    }

        .btn-pink:hover {
            color: #ec167f;
            background-color: #fff;
            border-color: #ec167f;
            border-radius: 40px;
        }

    .keyword-search {
        background: rgba(0,0,0,0.4);
        border: 2px solid #fff;
        border-radius: 4px;
        color: #fff;
        display: inline-block;
        padding: 5px 15px;
        margin: 15px 5px 5px;
        transition: all ease-in 0.3s;
    }

        .keyword-search a {
            color: #fff;
            transition: all ease-in 0.3s;
            font-size: 14px;
            padding: 0;
        }

        .keyword-search:hover {
            border: 2px solid #ec167f;
        }

            .keyword-search:hover a {
                color: #ec167f;
            }
</style>

<div class="form-inline">
    <div class="form-group">
        به دنبال چه چیزی هستید؟
    </div>
    
    <asp:Repeater ID="rpPChield" runat="server" EnableViewState="false" OnItemDataBound="rpPChield_ItemDataBound">
        <HeaderTemplate>
        </HeaderTemplate>
        <ItemTemplate>
            <div class="w-30">
               <%-- <div class="product_titlesearch">--%>
                    <asp:Label runat="server" ID="lblTitle" Text='<%#Eval("Title")%>'></asp:Label>
          <%--      </div>
                <div>--%>
                    <asp:HiddenField runat="server" ID="hfAttribute" Value='<%#Eval("SearchParamId")%>' />
                    <asp:HiddenField runat="server" ID="hfType" Value='<%#Eval("Type")%>' />
                    <asp:CheckBoxList EnableViewState="false" ClientIDMode="AutoID" CssClass="CategoryTypeLiteralDiv_ch" runat="server" ID="chbl" Visible="false"></asp:CheckBoxList>
                    <asp:DropDownList EnableViewState="false" ClientIDMode="AutoID" style="border-radius: 15px;" CssClass="CategoryTypeLiteralDiv_ch selectpicker form-control" runat="server" ID="drp" data-live-search="true" title="مکان مورد نظر" Visible="false"></asp:DropDownList>
                <%--</div>--%>
              <%--  <div class="details">
                </div>--%>
            </div>
        </ItemTemplate>
    </asp:Repeater>
        
    <%--<asp:Repeater ID="rpPChield0" runat="server" EnableViewState="false" OnItemDataBound="rpPChield_ItemDataBound">
        <HeaderTemplate>
        </HeaderTemplate>
        <ItemTemplate>
            <div class="form-group w-30">
                <asp:HiddenField ID="hfId" Value='<%#Eval("SearchParamId")%>' runat="server" />
                <asp:HiddenField ID="HiddenField1" Value='<%#Eval("Type")%>' runat="server" />
                <asp:Label ID="Label1" runat="server" Style="color: #43778f; float: right; font-size: 12pt; font-weight: bold;"
                    Text='<%# Container.ItemIndex + 1 +")"+Eval("Title")%>'></asp:Label>
                <asp:Repeater ID="rpValue" runat="server">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfIdDetail" Value='<%#Eval("SearchParamValueId")%>' runat="server" />
                        <asp:CheckBox ID="chbSelect" runat="server" />
                        <asp:Label ID="Label1" runat="server" Text='<%#Eval("Title")%>'></asp:Label>

                    </ItemTemplate>
                </asp:Repeater>
            </div>

        </ItemTemplate>
    </asp:Repeater>--%>



   <%-- <div class="form-group w-30">
        <select class="form-control">
            <option>مکان مورد نظر را انتخاب نمایید</option>
            <option>2</option>
            <option>3</option>
            <option>4</option>
            <option>5</option>
        </select>
    </div>
    <div class="form-group w-30">
        <select class="form-control">
            <option>همه دسته ها</option>
            <option>2</option>
            <option>3</option>
            <option>4</option>
            <option>5</option>
        </select>
    </div>--%>
    <%--<button type="submit" class="btn btn-default btn-pink">جستجو</button>--%>
    <asp:LinkButton ID="btnSearch" CssClass="btn btn-default btn-pink" runat="server" OnClick="btnSearch_Click">جستجو</asp:LinkButton>
</div>
<div class="col-md-12 col-sm-12 col-xs-12 text-center noPad">
    <ul style="padding: 0;">
        <li class="keyword-search">
            <a href="#">مسافرت
            </a>
        </li>
        <li class="keyword-search">
            <a href="#">رویدادها
            </a>
        </li>
        <li class="keyword-search">
            <a href="#">هنر ها
            </a>
        </li>
    </ul>
</div>
