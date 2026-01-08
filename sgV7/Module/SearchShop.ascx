<%@ Control Language="C#" AutoEventWireup="true" CodeFile="SearchShop.ascx.cs" Inherits="Module_SearchShop" %>

<link href='<%=ResolveUrl("~/Themes/ModuleCss/Searchmd.css")%>' rel="stylesheet" />



<script type="text/javascript">
    $(document).ready(function () { $(".scenter .calldetail").focusout(function () { $(".DivSearch .lookup").hide("slow") }) }), $(document).ready(function () { $("#<%=txtsearch.ClientID%>").keyup(function (e) { this.value.length > 2 ? $.ajax({ type: "POST", contentType: "application/json; charset=utf-8", url: '<%: this.ResolveClientUrl("~/WebService/WebService.asmx/BindSearch") %>', data: '{"textsearch":"' + this.value + '"}', dataType: "json", success: function (e) { $(".divGroup").empty(), $("#divproduct").empty(), $(".divNews").empty(), $(".divGroup").append(e.d[0]), $(".divproduct").append(e.d[1]), $(".divNews").append(e.d[2]), $(".DivSearch .lookup").show() }, error: function (e) { alert("Error") } }) : $(".DivSearch .lookup").hide() }) });
</script>


<div class="search col-md-12 col-sm-12 col-xs-12 DivSearch noPad">
    <div class="input-group">
        <asp:textbox  CssClass="form-control" ID="txtsearch" placeholder="<%$Resources:Resource, Search %>" runat="server"></asp:textbox>
        <span class="input-group-btn">
            <asp:Button ID="btnsearch" runat="server" Text="" UseSubmitBehavior="false" CssClass="btn btn-default" OnClick="btnsearch_Click" value="<%$Resources:Resource, Search %>"/>
        </span>
    </div>
    <div  class="col-md-12 col-sm-12 col-xs-12 noPad lookup">
        <div class="product col-md-6 col-xs-12 col-sm-12 noPad">
            <div class="divGroup">
            </div>
            <div class="divproduct">
            </div>
        </div>
        <div class="other col-md-6 col-xs-12 col-sm-12 noPad">
            <div class="divNews">
            </div>
        </div>
    </div>
</div>

