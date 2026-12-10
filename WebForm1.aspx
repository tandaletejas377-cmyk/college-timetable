<%@ Page Language="C#" AutoEventWireup="true"
CodeBehind="WebForm1.aspx.cs"
Inherits="tejas.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>College Time Table</title>

<style>
    body {
        font-family: Arial;
        background-color: #f4f4f4;
        margin: 0;
        padding: 0;
    }

    .topbar {
        background: #222;
        color: white;
        text-align: center;
        padding: 15px;
        font-size: 20px;
    }

    .container {
        width: 95%;
        margin: auto;
        margin-top: 20px;
        background: white;
        padding: 20px;
        border-radius: 10px;
        box-shadow: 0px 0px 10px gray;
    }

    h2 {
        text-align: center;
        color: #333;
    }

    .controls {
        text-align: center;
        margin-bottom: 20px;
    }

    .controls select {
        padding: 8px;
        margin: 5px;
        width: 180px;
    }

    .btn {
        padding: 10px 20px;
        background: #007bff;
        color: white;
        border: none;
        cursor: pointer;
        border-radius: 5px;
    }

    .btn:hover {
        background: #0056b3;
    }

    table {
        width: 100%;
        border-collapse: collapse;
        margin-top: 15px;
    }

    th {
        background: #343a40;
        color: white;
        padding: 10px;
    }

    td {
        border: 1px solid #ccc;
        padding: 10px;
        text-align: center;
    }

    .message {
        color: red;
        font-weight: bold;
        text-align: center;
        margin-top: 15px;
    }
</style>

<script>
    function updateClock() {
        var now = new Date();

        document.getElementById('<%= lblDateTime.ClientID %>').innerHTML =
            now.toLocaleString();
    }

    window.onload = function () {
        updateClock();
        setInterval(updateClock, 1000);
    };
</script>

</head>

<body>

<form id="form1" runat="server">

<div class="topbar">

    Current Date & Time :
    <asp:Label ID="lblDateTime" runat="server"></asp:Label>

    <br />

    Today :
    <asp:Label ID="lblDay" runat="server"></asp:Label>

</div>

<div class="container">

    <h2>COLLEGE TIME TABLE</h2>

    <div class="controls">

        Day :
            <asp:DropDownList ID="ddlDay" runat="server">
                <asp:ListItem Text="Monday" Value="Monday"></asp:ListItem>
                <asp:ListItem Text="Tuesday" Value="Tuesday"></asp:ListItem>
                <asp:ListItem Text="Wednesday" Value="Wednesday"></asp:ListItem>
                <asp:ListItem Text="Thursday" Value="Thursday"></asp:ListItem>
                <asp:ListItem Text="Friday" Value="Friday"></asp:ListItem>
                <asp:ListItem Text="Saturday" Value="Saturday"></asp:ListItem>
            </asp:DropDownList>

        <asp:DropDownList ID="ddlDepartment"
            runat="server"
            AutoPostBack="true"
            OnSelectedIndexChanged="ddlDepartment_SelectedIndexChanged">
            <asp:ListItem Text="Select Department" Value=""></asp:ListItem>
            <asp:ListItem Text="Computer" Value="Computer"></asp:ListItem>
            <asp:ListItem Text="Civil" Value="Civil"></asp:ListItem>
            <asp:ListItem Text="Mechanical" Value="Mechanical"></asp:ListItem>
            <asp:ListItem Text="Electrical" Value="Electrical"></asp:ListItem>
             <asp:ListItem Text="AIML" Value="AIML"></asp:ListItem>
        </asp:DropDownList>

        <asp:DropDownList ID="ddlClass" runat="server">
            <asp:ListItem Text="Select Class" Value=""></asp:ListItem>
            <asp:ListItem Text="FY" Value="FY"></asp:ListItem>
            <asp:ListItem Text="SY" Value="SY"></asp:ListItem>
            <asp:ListItem Text="TY" Value="TY"></asp:ListItem>
        </asp:DropDownList> 


        <asp:Button ID="btnSearch"
            runat="server"
            Text="Search"
            CssClass="btn"
            OnClick="btnSearch_Click" />

        <asp:Button ID="btnCurrentLecture"
            runat="server"
            Text="Current Lecture/Practical"
            OnClick="btnCurrentLecture_Click" />


    </div>

    <table>
        <tr>
                <th>Class</th>
                <th>Status</th>
                <th>Batch</th>
                <th>Subject</th>
                <th>Type</th>
                <th>Teacher</th>
                <th>Time</th>
                <th>Room</th>
        </tr>

        <asp:PlaceHolder ID="phLectures" runat="server"></asp:PlaceHolder>

    </table>

    <asp:Label ID="lblMessage"
        runat="server"
        CssClass="message">
    </asp:Label>

</div>

</form>

</body>
</html>