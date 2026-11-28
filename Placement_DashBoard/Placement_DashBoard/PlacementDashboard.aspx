
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PlacementDashboard.aspx.cs" Inherits="Placement_DashBoard.PlacementDashboard" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Placement Dashboard</title>
</head>
<body>
    <form id="form1" runat="server">

        <h1>Student Placement Dashboard</h1>
        <hr />

        <h2>Placement Summary</h2>

        <p>Total Students: 8</p>
        <p>Students Placed: 5</p>
        <p>Students Not Placed: 3</p>
        <p>Placement Percentage: 62.5%</p>

        <hr />

        <h2>Student Placement Records</h2>

        <table border="1" cellpadding="5">
            <tr>
                <th>Enrollment No.</th>
                <th>Student Name</th>
                <th>Department</th>
                <th>Company</th>
                <th>Job Role</th>
                <th>Package (LPA)</th>
                <th>Status</th>
            </tr>

            <tr>
                <td>CE001</td>
                <td>Aarav Patel</td>
                <td>CE</td>
                <td>TCS</td>
                <td>System Engineer</td>
                <td>3.60</td>
                <td>Placed</td>
            </tr>

            <tr>
                <td>CE002</td>
                <td>Diya Shah</td>
                <td>CE</td>
                <td>Infosys</td>
                <td>Systems Engineer</td>
                <td>4.00</td>
                <td>Placed</td>
            </tr>

            <tr>
                <td>CE003</td>
                <td>Krish Mehta</td>
                <td>CE</td>
                <td>Wipro</td>
                <td>Project Engineer</td>
                <td>3.50</td>
                <td>Placed</td>
            </tr>

            <tr>
                <td>CE004</td>
                <td>Riya Joshi</td>
                <td>CE</td>
                <td>-</td>
                <td>-</td>
                <td>-</td>
                <td>Not Placed</td>
            </tr>

            <tr>
                <td>CE005</td>
                <td>Arjun Desai</td>
                <td>CE</td>
                <td>-</td>
                <td>-</td>
                <td>-</td>
                <td>Not Placed</td>
            </tr>

            <tr>
                <td>CE006</td>
                <td>Neha Trivedi</td>
                <td>CE</td>
                <td>TCS</td>
                <td>Assistant System Engineer</td>
                <td>3.60</td>
                <td>Placed</td>
            </tr>

            <tr>
                <td>CE007</td>
                <td>Dev Patel</td>
                <td>CE</td>
                <td>Pinnacle IIT</td>
                <td>Software Developer</td>
                <td>6.00</td>
                <td>Placed</td>
            </tr>

            <tr>
                <td>CE008</td>
                <td>Mira Shah</td>
                <td>CE</td>
                <td>-</td>
                <td>-</td>
                <td>-</td>
                <td>Not Placed</td>
            </tr>
        </table>

    </form>
</body>
</html>
