<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PrintPDF.aspx.cs" Inherits="PrintPDF" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
	 <script src="Themes/Public/scripts-main/jquery-2.2.0.min.js"></script>
</head>
<body>
    <form id="form1" runat="server">
       
<h3>Print PDF File</h3>

<div>
<label class="checkbox">
	<input type="checkbox" id="useDefaultPrinter" /> <strong>Print to Default printer</strong> or...
</label>
</div>

<div id="loadPrinters">
	Click to load and select one of the installed printers!
	<br />
	 <input type="button" onclick="javascript:jsWebClientPrint.getPrinters();" value="Load installed printers..." />
	<br /><br />
</div>

<div id="installedPrinters" style="visibility:hidden">
	<label for="installedPrinterName">Select an installed Printer:</label>
	<select name="installedPrinterName" id="installedPrinterName"></select>
</div>

<script type="text/javascript">
	var wcppGetPrintersTimeout_ms = 60000; //60 sec
    var wcppGetPrintersTimeoutStep_ms = 500; //0.5 sec

    function wcpGetPrintersOnSuccess() {
		// Display client installed printers
		if (arguments[0].length > 0) {
			var p = arguments[0].split("|");
			var options = '';
			for (var i = 0; i < p.length; i++) {
				options += '<option>' + p[i] + '</option>';
			}
			$('#installedPrinters').css('visibility', 'visible');
			$('#installedPrinterName').html(options);
			$('#installedPrinterName').focus();
			$('#loadPrinters').hide();
		} else {
			alert("No printers are installed in your system.");
		}
	}
	function wcpGetPrintersOnFailure() {
		// Do something if printers cannot be got from the client
		alert("No printers are installed in your system.");
	}
</script>

<br />

<input type="button" style="font-size:18px" onclick="javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());" value="Print PDF..." />

<%-- Register the WebClientPrint script code --%>

<%=Neodynamic.SDK.Web.WebClientPrint.CreateScript(HttpContext.Current.Request.Url.Scheme + "://" + HttpContext.Current.Request.Url.Host + ":" + HttpContext.Current.Request.Url.Port + "/WebClientPrintAPI.ashx", HttpContext.Current.Request.Url.Scheme + "://" + HttpContext.Current.Request.Url.Host + ":" + HttpContext.Current.Request.Url.Port + "/PrintPDFHandler.ashx", HttpContext.Current.Session.SessionID)%>


    </form>
</body>
</html>
