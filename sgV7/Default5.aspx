<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default5.aspx.cs" Inherits="Default5" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
      <video controls class="player" url="http://test1.hostek.ir:4015/videos/processed/sample2.m3u8"></video>
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.9.1/jquery.min.js"></script>
    <script src="./assets/js/hls.js"></script>
    <script>
        $('.player').each((index, video) => {
            url = $(video).attr('url')
			
            if (Hls.isSupported()) {
			alert('00000');
                var hls = new Hls();
                hls.loadSource(url);
                hls.attachMedia(video);
            }
        })
    </script>
    </form>
</body>
</html>
