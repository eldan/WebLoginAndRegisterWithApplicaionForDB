<%@ Page Title="" Language="C#" MasterPageFile="~/Eldan.Master" AutoEventWireup="true" CodeBehind="WelcomePage.aspx.cs" Inherits="EldanHildesheim2026.WelcomePage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    Welcome <%=Session["fullName"] %> to my pet shop, lots of good stuff foryour cats and dogs and birds and dinos.

</asp:Content>
