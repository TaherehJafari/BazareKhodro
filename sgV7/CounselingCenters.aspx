<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="CounselingCenters.aspx.cs" Inherits="CounselingCenters" %>

<%@ Register Src="~/Module/Concert_CounselingCenters.ascx" TagPrefix="uc1" TagName="Concert_CounselingCenters" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <style>
        .bd-example {
            padding: 1.5rem;
            margin-right: 0;
            margin-left: 0;
            border-width: 1px;
            border-top-left-radius: .25rem;
            border-top-right-radius: .25rem;
        }

        .bd-example {
            position: relative;
            padding: 1rem;
            margin: 1rem -.75rem 0;
            border: solid #dee2e6;
            border-width: 1px 0 0;
        }

        .form-check-inline {
            display: inline-block;
            margin-right: 1rem;
        }

        .form-check-label {
            padding-left: 17px !important;
        }
 label {
    padding: 5px;
}
select#ctl00_ContentPlaceHolder1_drpSearch{
    font-size: 12pt;}
    </style>
     <script src="ajax.googleapis.com/ajax/libs/jquery/2.1.1/jquery.min.js"></script>
    <link href="Select/select2.css" rel="stylesheet" />
    <script src="Select/select2.js"></script>

</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="Server">
    <div class="container" style="margin-top: 14px;">
	<div class="row">
		<div class="col-md-12">
    <div class="panel panel-primary">
    <div class="panel-heading">جستجو بر اساس</div>
    <div class="panel-body">
    <div class="bd-example">
      <div class="form-check form-check-inline">
          <asp:RadioButtonList id="rbSearch" runat="server" RepeatDirection="Horizontal" AutoPostBack="True" OnSelectedIndexChanged="rbSearch_SelectedIndexChanged">
              <asp:ListItem style="padding-left: 12px;" Selected="True" Value="0">نام مرکز</asp:ListItem>
              <asp:ListItem  style="padding-left: 12px;" Value="1">تخصص مشاور</asp:ListItem>
              <asp:ListItem  style="padding-left: 12px;" Value="2">نام مشاور</asp:ListItem>
          </asp:RadioButtonList>
        
     </div>
  
    </div>
<div class="col-md-6">
    		
            <div id="custom-search-input">
                <div class="input-group col-md-12"> 
                 <asp:DropDownList ID="drpSearch" class="form-control input-lg" sor runat="server">
              
            </asp:DropDownList>
                   
                    <span class="input-group-btn">
                        <asp:LinkButton ID="btnSearch" CssClass="btn btn-info btn-lg" runat="server" OnClick="btnSearch_Click"  ><span class="glyphicon glyphicon-search"></span></asp:LinkButton>
                   
                    </span>
                </div>
                 <%--<asp:TextBox id="txtTitle" class="form-control input-lg" runat="server"></asp:TextBox>--%>
            </div>
        </div>

    </div>
  </div>
            </div>
        </div>
        </div>
    <div id="divCenters" runat="server"  visible="false" class ="Hall-pg container fullPage">
        
        <div class="col-md-12 col-sm-12 col-xs-12  ListHall"> 
        <asp:PlaceHolder ID="plcInfo" runat="server">
        </asp:PlaceHolder>
          
        </div>
        </div>
       <script>
           $(document).ready(function () { $("#drpSearch").select2(); });
        </script>
</asp:content>


