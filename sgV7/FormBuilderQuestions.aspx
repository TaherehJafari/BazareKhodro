<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FormBuilderQuestions.aspx.cs" Inherits="FormBuilderQuestions" %>

<%@ Register Src="~/Module/FBRender.ascx" TagPrefix="uc2" TagName="FBRender" %>
<%--<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">--%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <%--<link href="../Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />--%>
    <link href="../Themes/ModuleCss/Form.css" rel="stylesheet" />
    <link href="../Themes/Public/Paging/datepicker/Js/css/jquery-ui-1.8.14.css" rel="stylesheet" type="text/css" />
    <%--<link href="../Themes/Public/css/Ticket.css" rel="stylesheet" />--%>
    <%--<link href="../Themes/Admintheme/Styles/grd_details.css" rel="stylesheet" />--%>
 
    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            success(Msg);
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">

        <div class="col-md-12 col-sm-12 col-xs-12">
         <%--   <h2>پرسش و پاسخ </h2>--%>
            <asp:PlaceHolder ID="plcinfo" runat="server"></asp:PlaceHolder>
            <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                <asp:Repeater ID="rpQuestion" runat="server">
                    <HeaderTemplate>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <div class="panel panel-info col-md-12 noPad">
                            <div class="panel-heading col-md-12">
                                <div class="col-md-4 noPad">
                                    <span>ایجاد کننده :</span>
                                    <span><%#Eval("AdminName")%> </span>
                                </div>
                                <div class="col-md-4 noPad">
                                    <span>تاریخ ایجاد: </span>
                                    <span><%# Helper.GetFarsiDate(Eval("Date"),false) %> </span>
                                </div>
                                <div class="col-md-4  noPad">
                                    <span>ساعت  ایجاد :</span>
                                    <span><%# DateTime.Parse(Eval("Date").ToString()).ToString("hh:mm tt") %></span>
                                </div>
                            </div>
                            <div class="panel-body col-md-12">
                                <div class="col-md-12 noPad" runat="server" id="dvSection">
                                    <span><%#Session["UserId"]!=null? Eval("UserId").ToString()==Session["UserId"].ToString().Split('~')[0]?"پرسش شما :":"پاسخ شما :" :"پاسخ / پرسش "%></span>
                                    <span><%#Eval("Text")%>  </span>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                <hr />
            </div>
            <div class="col-md-6 col-md-offset-3 col-sm-6 col-sm-offset-3 col-xs-12 noPad">
                <h3 style="margin: 0 0 5px; color: #d81010; font-weight: bold;">پرسش شما :</h3>
                <asp:TextBox ID="txtQuestion" TextMode="MultiLine" Columns="60" Rows="4" runat="server" CssClass="form-control"></asp:TextBox>
                <asp:Button CssClass="btn btn-success center-block" runat="server" ID="Confirm" Text=" ثبت پرسش " ValidationGroup="confirmFB" OnClick="Confirm_Click" Style="margin-top: 10px" />
            </div>
        </div>
  </asp:Content>
