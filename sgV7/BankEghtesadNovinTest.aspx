<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BankEghtesadNovinTest.aspx.cs" Inherits="BankEghtesadNovinTest" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
   
    <script src="Themes/Admin/Js/jquery.min.js"></script>
   
    <script>
        function postEghtesadNovin(url, param) {

            var t = document.createElement("form");
            t.setAttribute("method", "POST");
            t.setAttribute("action", url);
            t.setAttribute("target", "_self");

            var token = document.createElement("input");
            token.setAttribute("name", "token");
            token.setAttribute("value", param);
            t.appendChild(token);

            var languge = document.createElement("input");
            languge.setAttribute("name", "language");
            languge.setAttribute("value", "fa");
            t.appendChild(languge);

            document.body.appendChild(t),
            t.submit(),
            document.body.removeChild(t)

        
          
          
        }
       
        $(document).delegate("#BtnSubmit", "click", function () {
       $.ajax({
                    type: "POST",
                    url: "BankEghtesadNovinTest.aspx/TS0003",
                    data: {},
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (e) {
                        if (null != e.d.Message) {
                            alert(e.d.Message);
                        }
                        else {
                            alert(e.d.BankType);
                            if (e.d.BankType == 2)
                                postRefId(e.d.Param)
                            else
                                if (e.d.BankType == 3)
                                    postTejId(e.d.Param, e.d.Url)
                             
                                else if (e.d.BankType == 15)//اقتصاد نوین
                                 postEghtesadNovin(e.d.Url,e.d.Param);
                                else
                                    window.location = e.d.Url
                        }
                       // $("#LoadingSave").hide()
                    },
                    failure: function (e) {
                        alert('failure')
                        //alert(e.d), $("#LoadingSave").hide()
                    },
                    error: function (e) {
                        alert('ooooooooooooooooooo')
                        //alert(e.d), $("#LoadingSave").hide()
                    }
                })

             });
         
    </script>
   
</head>
<body>
   <form id="form1" runat="server">
    <input id="BtnSubmit" class="btn btn-success mb-10" type="button" value="تایید و پرداخت" />
  </form>
    
    <div id="loadingDiv">
        <p style="color: red;">
            <img src="Styles/wait24.gif" alt="loading" />
            در حال برقراری ارتباط با سرور جهت گرفتن توکن...
        </p>
    </div>
    <script type="text/javascript">
        var $loading = $('#loadingDiv').hide();
        $(document)
            .ajaxStart(function () {
                $loading.show();
            })
            .ajaxStop(function () {
                $loading.hide();
            });
    </script>
</body>
</html>
