
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="StudentPlacement.Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Student Placement Dashboard</title>
</head>
<body>
    <form id="form1" runat="server">

        <h1>Student Placement Dashboard</h1>
        <hr />

        <h2>Welcome to Student Placement Portal</h2>
        <p>Information about students and their placement records.</p>

        <h2>Placement Summary</h2>

        <p>Total Students: 8</p>
        <p>Students Placed: 5</p>
        <p>Students Not Placed: 3</p>
        <p>Placement Percentage: 62.5%</p>

        <hr />

        <h2>Student Details</h2>

        <table border="1" cellpadding="5">
            <tr>
                <th>Student ID</th>
                <th>Enrollment No.</th>
                <th>Student Name</th>
                <th>Department</th>
                <th>Passing Year</th>
                <th>Placement Status</th>
                <th>Company</th>
                <th>Job Role</th>
                <th>Package (LPA)</th>
            </tr>

            <tr>
                <td>1</td>
                <td>CE001</td>
                <td>Aarav Patel</td>
                <td>CE</td>
                <td>2026</td>
                <td>Placed</td>
                <td>TCS</td>
                <td>System Engineer</td>
                <td>3.60</td>
            </tr>

            <tr>
                <td>2</td>
                <td>CE002</td>
                <td>Diya Shah</td>
                <td>CE</td>
                <td>2026</td>
                <td>Placed</td>
                <td>Infosys</td>
                <td>Systems Engineer</td>
                <td>4.00</td>
            </tr>

            <tr>
                <td>3</td>
                <td>CE003</td>
                <td>Krish Mehta</td>
                <td>CE</td>
                <td>2026</td>
                <td>Placed</td>
                <td>Wipro</td>
                <td>Project Engineer</td>
                <td>3.50</td>
            </tr>

            <tr>
                <td>4</td>
                <td>CE004</td>
                <td>Riya Joshi</td>
                <td>CE</td>
                <td>2026</td>
                <td>Not Placed</td>
                <td>-</td>
                <td>-</td>
                <td>-</td>
            </tr>

            <tr>
                <td>5</td>
                <td>CE005</td>
                <td>Arjun Desai</td>
                <td>CE</td>
                <td>2026</td>
                <td>Not Placed</td>
                <td>-</td>
                <td>-</td>
                <td>-</td>
            </tr>

            <tr>
                <td>6</td>
                <td>CE006</td>
                <td>Neha Trivedi</td>
                <td>CE</td>
                <td>2026</td>
                <td>Placed</td>
                <td>TCS</td>
                <td>Assistant System Engineer</td>
                <td>3.60</td>
            </tr>

            <tr>
                <td>7</td>
                <td>CE007</td>
                <td>Dev Patel</td>
                <td>CE</td>
                <td>2026</td>
                <td>Placed</td>
                <td>Pinnacle IIT</td>
                <td>Software Developer</td>
                <td>6.00</td>
            </tr>

            <tr>
                <td>8</td>
                <td>CE008</td>
                <td>Mira Shah</td>
                <td>CE</td>
                <td>2026</td>
                <td>Not Placed</td>
                <td>-</td>
                <td>-</td>
                <td>-</td>
            </tr>
        </table>

        <hr />

        <h2>Quick Links</h2>

        <a href="Companies.aspx">View Company Details</a>

        <br /><br />

        <a href="Default.aspx">Home</a>

    </form>
</body>
</html>
