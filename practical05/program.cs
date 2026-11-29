WebForm1.aspx:--
<%@ flage Language="C " AutoEventWireup="true"
CodeBehind="WebForm1.aspx.cs"
Inherits="caleneder.WebForm1" %>
<!DOCTYflE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<title>Academic Calendar</title>
<link href="StyleSheet1.css" rel="stylesheet" type="text/css" />
</head>
<body>
<form id="form1" runat="server">
<div class="container">
<div class="card">
<h1>Academic Calendar</h1>
<p class="subtitle">
Select a date to apply for leave
</p>
<div class="calendar-box">
<asp:Calendar ID="Calendar1"
runat="server"
OnSelectionChanged="calAcademic"
BackColor=" F5F9FF"
ForeColor=" 333333"
TitleStyle-BackColor=" 1F4E79"
TitleStyle-ForeColor="White"
SelectedDayStyle-BackColor=" 1F4E79"
SelectedDayStyle-ForeColor="White"
TodayDayStyle-BackColor=" DCEBFA"
  TodayDayStyle-ForeColor=" 1F4E79">
</asp:Calendar>
</div>
<asp:Label ID="lblleave"
runat="server"
CssClass="date-label"
Text="Select a date from the calendar.">
</asp:Label>
<br /><br />
<asp:Button ID="Button1"
runat="server"
Text="Apply for Leave"
CssClass="main-button"
OnClick="Button1_Click" />
</div>
</div>
</form>
</body>
</html>
WebForm1.aspx.cs:--
using System;
using System.Web.UI;
namespace caleneder
{
public partial class WebForm1 : flage
{
protected void flage_Load(object sender, EventArgs e)
{
}
{
protected void calAcademic(object sender, EventArgs e)
DateTime selectedDT = Calendar1.SelectedDate;
lblleave.Text =
"Selected Date: " +
selectedDT.ToString("dd-MM-yyyy");
// Store selected date in Session
Session["LeaveDate"] = selectedDT;
}
protected void Button1_Click(object sender, EventArgs e)
{
}
Response.Redirect("LEAVE.aspx");
}
}
LEAVE.aspx:--
<%@ flage Language="C " AutoEventWireup="true"
CodeBehind="LEAVE.aspx.cs"
Inherits="caleneder.LEAVE" %>
<!DOCTYflE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<title>Leave Application</title>
<link href="StyleSheet1.css"rel="stylesheet" type="text/css" />
</head>
<body>
<form id="form1" runat="server">
<div class="container">
<div class="card leave-card">
<h1>Leave Application</h1>
<p class="subtitle">
Fill in the details below
</p>
<div class="form-group">
<label>Employee ame</label>
<asp:TextBox ID="txtemp"
runat="server"
CssClass="input">
</asp:TextBox>
</div>
<div class="form-group">
<label>Leave Date</label>
<asp:Label ID="Label1"
runat="server"
CssClass="date-value"
Text=" o Date Selected">
</asp:Label>
</div>
<div class="form-group">
<label>Leave Type</label>
<asp:DropDownList ID="DropDownList1"
runat="server"
CssClass="input">
<asp:ListItem>
Select Leave Type
</asp:ListItem>
<asp:ListItem>
flersonal Leave
</asp:ListItem>
<asp:ListItem>
Medical Leave
</asp:ListItem>
<asp:ListItem>
Emergency Leave
</asp:ListItem>
</asp:DropDownList>
</div>
<div class="form-group">
<label>Reason</label>
<asp:TextBox ID="txtReson"
runat="server"
TextMode="MultiLine"
Rows="4"
Columns="30"
CssClass="input reason">
</asp:TextBox>
</div>
<div class="checkbox-group">
<asp:CheckBox ID="CheckBox1"
  runat="server"
Text="Remember my name" />
<a href="LEAVE.aspx">LEAVE.aspx</a>
</div>
<asp:Button ID="Button1"
runat="server"
Text="Submit Leave"
CssClass="main-button"
OnClick="Button1_Click" />
<div class="message">
<asp:Label ID="Label2"
runat="server">
</asp:Label>
</div>
</div>
</div>
</form>
</body>
</html>
LEAVE.aspx.cs:--
using System;
using System.Web.UI;
namespace caleneder
{
public partial class LEAVE : flage
{
protected void flage_Load(object sender, EventArgs e)
{
if (!IsflostBack)
{
// Check employee name from Cookie
if (Request.Cookies["emp ame"] != null)
{
txtemp.Text =
Request.Cookies["emp ame"].Value;
}
// Get selected date from Session
if (Session["LeaveDate"] != null)
{
DateTime lvdt =
(DateTime)Session["LeaveDate"];
Label1.Text =
lvdt.ToString("dd-MM-yyyy");
}
else
{
Label1.Text =
" o Date Selected";
}
}
}
protected void Button1_Click(object sender, EventArgs e)
{
string ename = txtemp.Text;
string lvtype = DropDownList1.SelectedValue;
string reason = txtReson.Text;
// Store information in Session
Session["emp ame"] = ename;
Session["leaveType"] = lvtype;
Session["Reason"] = reason;
// Create Cookie if checkbox is selected
if (CheckBox1.Checked)
{
Response.Cookies["emp ame"].Value = ename;
// Cookie expires after 7 days
Response.Cookies["emp ame"].Expires =
DateTime. ow.AddDays(7);
}
Label2.Text =
"<b>Leave Application Submitted Successfully!</b><br/>" +
"Employee ame: " + ename + "<br/>" +
"Leave Type: " + lvtype + "<br/>" +
"Reason: " + reason;
}
}
}
StyleSheet1.css:--
@import url('stylesheet1.css');
body {
margin: 0;
padding: 0;
font-family: Arial, elvetica, sans-serif;
background: eef3f8;
color: 333;
}
.container {
min-height: 100vh;
display: flex;
justify-content: center;
align-items: center;
padding: 30px;
box-sizing: border-box;
}
.card {
background: white;
width: 500px;
padding: 35px;
border-radius: 12px;
box-shadow: 0 8px 25px rgba(0, 0, 0, 0.10);
text-align: center;
}
}
h1 {
.leave-card {
width: 550px;
margin-top: 0;
margin-bottom: 8px;
color: 1f4e79;
font-size: 30px;
}
.subtitle {
margin-top: 0;
margin-bottom: 25px;
color: 777;
font-size: 15px;
}
.calendar-box {
display: flex;
justify-content: center;
margin-bottom: 20px;
}
.date-label {
display: inline-block;
padding: 10px 18px;
background: e8f1fb;
color: 1f4e79;
border-radius: 6px;
font-weight: bold;
}
.form-group {
text-align: left;
  margin-bottom: 20px;
}
.form-group label {
display: block;
margin-bottom: 7px;
font-weight: bold;
color: 444;
}
.input {
width: 100%;
padding: 10px;
border: 1px solid ccd5df;
border-radius: 6px;
box-sizing: border-box;
font-size: 14px;
}
.input:focus {
outline: none;
border-color: 1f4e79;
}
.reason {
resize: vertical;
}
.date-value {
display: inline-block;
padding: 8px 12px;
background: e8f1fb;
color: 1f4e79;
border-radius: 5px;
font-weight: bold;
}
.checkbox-group {
text-align: left;
margin-bottom: 20px;
}
.main-button {
background: 1f4e79;
color: white;
border: none;
padding: 11px 25px;
border-radius: 6px;
font-size: 15px;
cursor: pointer;
}
.main-button:hover {
background: 163a5c;
  }
.message {
margin-top: 20px;
color: 2e7d32;
line-height: 1.7;
}
