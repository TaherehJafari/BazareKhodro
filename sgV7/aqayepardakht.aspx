<%@ Page Language="C#" AutoEventWireup="true" CodeFile="aqayepardakht.aspx.cs" Inherits="aqayepardakht" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="Themes/Public/scripts-main/jquery-2.1.0.min.js"></script>
   <%-- <script>
        function myFunction() {
            document.getElementById("demo").style.color = "red";
        }
</script>--%>
  <script>
        function myFunction() {
            var postData = {};
            postData.amount = "20000";
            postData.pin = "220722A6C466EC5399BA";
            postData.callback = "http://website.com/callback/22";
            postData.bank = "mellat";
            postData.description = "افزایش موجودي کاربر";
           
              
                $.ajax({
                    url: 'http://panel.aqayepardakht.ir/api/create/',
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    type: 'POST',
                    data: JSON.stringify(postData),
                    success: function (response) {
                        alert('hello');
                    },
                    failure: function (response) {
                        alert(response.responseText);
                    },
                    error: function (response) {
                        alert(response.responseText);
                    }
                });
           
        }

       
    

        function UploadFile() {

            var sendStr = "{amount:2000}";
            var uploadServerSideScriptPath = "http://panel.aqayepardakht.ir/api/create";
            var xhr = new XMLHttpRequest();
            xhr.open("POST", uploadServerSideScriptPath, false);
            xhr.setRequestHeader("Content-Type", "application/json");
            xhr.send(sendStr);

        }
            
          
  



</script>


       


</head>
<body>
    <form id="form1" runat="server">
    <div>
      <p id="demo" onclick="myFunction()">Click me to change my text color.</p>

        <input id="btnGetTime" type="button" value="Show Current Time" onclick="ShowCurrentTime()" />


        <INPUT type="button" value="Submit XMLHTTP" id=XMLHTTPButton name=XMLHTTPButton LANGUAGE=javascript onclick="return XMLHTTPButton_onclick()">
         <input id="Button1" type="button" value="button" onclick="UploadFile()" />

    </div>
    </form>
</body>
</html>
