<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LoginPage.aspx.cs" Inherits="EldanHildesheim2026.LoginPage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link rel="stylesheet" href="styles.css" />
    <title>Login</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
          <h1>Login</h1>
          <div><%=msg %></div>
          <input type="text" name="userNameInput" placeholder="israeli@israli.com"/>
          <input type="password" name="userPasswordInput"/>
          <button type="submit">Login</button>
          <div class="errMsg"><%=errMsg %></div>
        </div>
        <a href="RegisterPage.aspx">Don't have an account yet?</a>
    </form>
</body>
</html>
