
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Companies.aspx.cs" Inherits="StudentPlacement.Companies" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Company Details</title>
</head>
<body>
    <form id="form1" runat="server">

        <h1>Company Details</h1>
        <hr />

        <table border="1" cellpadding="5">
            <tr>
                <th>Company Name</th>
                <th>Job Role</th>
                <th>Package (LPA)</th>
            </tr>

            <tr>
                <td>TCS</td>
                <td>System Engineer</td>
                <td>3.60</td>
            </tr>

            <tr>
                <td>Infosys</td>
                <td>Systems Engineer</td>
                <td>4.00</td>
            </tr>

            <tr>
                <td>Wipro</td>
                <td>Project Engineer</td>
                <td>3.50</td>
            </tr>

            <tr>
                <td>Pinnacle IIT</td>
                <td>Software Developer</td>
                <td>6.00</td>
            </tr>

        </table>

        <br />

        <%--<a href="Default.aspx">Back to Home</a>--%>
        <asp:Button ID="btnBack" runat="server" Text="Back" OnClick="btnBack_Click" />

    </form>
</body>
</html>
