<%@ Page Language="C#" AutoEventWireup="true" CodeFile="error.aspx.cs" Inherits="error" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
     <script type="text/javascript">
           
            alert('Error al activar correo electrónico, intente más tarde.');
            //window.close();

            ventana = window.self;
           // ventana.opener = window.self;
            ventana.close();

            //if (document.getElementById('lblMsg').innerHTML != "") {
            //    alert('El cierre de cuenta ha sido existoso');
            //    window.close();
            //}
            //else {
            //    alert('Favor intente nuevamente');
            //    window.close();
            //}
    </script>

</body>
</html>
