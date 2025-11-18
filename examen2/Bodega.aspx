<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Bodega.aspx.cs" Inherits="examen2.Bodega" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <link href="css/Estilo.css" rel="stylesheet" />
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Catalogo de bodegas</h2>
            <div>
                <ul>
                    <li><a class="active" href="#home">Inicio</a></li>
                    <li><a href="Tipos de Articulos.aspx">Tipo Articulos</a></li>
                    <li><a href="Bodega.aspx">Bodegas</a></li>
                    <li><a href="Articulos.aspx">Articulos</a></li>
                </ul>
            </div>
        </div>

        <div>
        </div>
        <div>
            <asp:GridView ID="GridView1" runat="server"></asp:GridView>
        </div>
        <div>
            <label>codigo: </label>
            <asp:TextBox ID="tcodigo" runat="server"></asp:TextBox>
            <br />
            <label>Descripcion:</label>
            <asp:TextBox ID="tdescripcon" runat="server"></asp:TextBox>
            <br />
            <label>Ubicacion:</label>
            <asp:TextBox ID="tubicacion" runat="server"></asp:TextBox>
            <br />
        </div>
        <div>
            <asp:Button ID="bguardar" runat="server" Text="Guardar" OnClick="bguardar_Click" />
            <asp:Button ID="bmodificar" runat="server" Text="Modificar" OnClick="bmodificar_Click" />
            <asp:Button ID="beliminar" runat="server" Text="Eliminar" OnClick="beliminar_Click" />
        </div>
    </form>
</body>
</html>
