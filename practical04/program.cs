using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
namespace flractical
04
_
{
public partial class WebForm1 : System.Web.UI.flage
{
protected void flage_Load(object sender, EventArgs e)
{
}
protected void Button1_Click(object sender, EventArgs e)
{
// Clear TextBoxes
TextBox1.Text = "";
TextBox2.Text = "";
TextBox3.Text = "";
TextBox4.Text = "";
// Clear Department RadioButtons
RadioButton1.Checked = false;
RadioButton2.Checked = false;
RadioButton3.Checked = false;
// Reset Event DropDownList
DropDownList1.SelectedIndex = 0;
// Clear Gender RadioButtons
RadioButton4.Checked = false;
RadioButton5.Checked = false;
// Clear Skills CheckBoxes
CheckBox1.Checked = false;
CheckBox2.Checked = false;
CheckBox3.Checked = false;
// Clear Terms and Conditions
CheckBox4.Checked = false;
}
}
}
Source name WebForm1.aspx:--
Code:--
<%@ flage Language="C " AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs"
Inherits="flractical 04.WebForm1" %>
<!DOCTYflE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<title>Online Event Registration</title>
<link href="StyleSheet1.css" rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server">
<div class="container">
<h2>Online Event Registration</h2>
<table class="formTable">
<tr>
<td>
<asp:Label ID="Label1" runat="server" Text="Full ame"></asp:Label>
  </td>
<td>
<asp:TextBox ID="TextBox1" runat="server"
CssClass="textbox"></asp:TextBox>
</td>
</tr>
<tr>
<td>
<asp:Label ID="Label2" runat="server" Text="Email"></asp:Label>
</td>
<td>
<asp:TextBox ID="TextBox2" runat="server"
CssClass="textbox"></asp:TextBox>
</td>
</tr>
<tr>
<td>
<asp:Label ID="Label3" runat="server" Text="Contact umber"></asp:Label>
</td>
<td>
<asp:TextBox ID="TextBox3" runat="server"
CssClass="textbox"></asp:TextBox>
 </td>
</tr>
<tr>
<td>
<asp:Label ID="Label4" runat="server" Text="College ame"></asp:Label>
</td>
<td>
<asp:TextBox ID="TextBox4" runat="server"
CssClass="textbox"></asp:TextBox>
</td>
</tr>
<tr>
<td valign="top">
<asp:Label ID="Label5" runat="server" Text="Department"></asp:Label>
</td>
<td>
<asp:RadioButton ID="RadioButton1" runat="server" Group ame="Department"
Text="CSE" /><br />
<asp:RadioButton ID="RadioButton2" runat="server" Group ame="Department"
Text="ECE" /><br />
<asp:RadioButton ID="RadioButton3" runat="server" Group ame="Department"
Text="EEE" />
  </td>
</tr>
<tr>
<td>
<asp:Label ID="Label6" runat="server" Text="Event ame"></asp:Label>
</td>
<td>
<asp:DropDownList ID="DropDownList1" runat="server" CssClass="textbox">
<asp:ListItem>--Select Event--</asp:ListItem>
<asp:ListItem> ackathon</asp:ListItem>
<asp:ListItem>Workshop</asp:ListItem>
<asp:ListItem>Seminar</asp:ListItem>
<asp:ListItem>Conference</asp:ListItem>
</asp:DropDownList>
</td>
</tr>
<tr>
<td>
<asp:Label ID="Label7" runat="server" Text="Gender"></asp:Label>
</td>
<td>
  <asp:RadioButton ID="RadioButton4" runat="server" Group ame="gender"
Text="Male" />
finbsp;finbsp;
<asp:RadioButton ID="RadioButton5" runat="server" Group ame="gender"
Text="Female" />
</td>
</tr>
<tr>
<td valign="top">
<asp:Label ID="Label8" runat="server" Text="Skills"></asp:Label>
</td>
<td>
<asp:CheckBox ID="CheckBox1" runat="server" Text="flrogramming" />
<br />
<asp:CheckBox ID="CheckBox2" runat="server" Text="Design" />
<br />
<asp:CheckBox ID="CheckBox3" runat="server" Text="Management" />
</td>
</tr>
<tr>
<td valign="top">
<asp:Label ID="Label9" runat="server" Text="Address"></asp:Label>
  </td>
<td>
<textarea id="TextArea1" runat="server" class="textbox"
rows="3"></textarea>
</td>
</tr>
<tr>
<td valign="top">
<asp:Label ID="Label10" runat="server" Text="Terms fi
Conditions"></asp:Label>
</td>
<td>
<asp:CheckBox ID="CheckBox4" runat="server"
Text="I agree to the Terms and Conditions" />
</td>
</tr>
<tr>
<td></td>
<td>
<asp:Button ID="Button1"
runat="server"
Text="Submit"
  CssClass="btn"
OnClick="Button1_Click" />
</td>
</tr>
</table>
</div>
</form>
</body>
</html>
Souce file StyleSheet1.css
body {
background: f2f2f2;
font-family: Arial, elvetica, sans-serif;
}
.container {
width: 600px;
margin: 40px auto;
background: fff;
padding: 25px;
border-radius: 8px;
box-shadow: 0 0 10px bbb;
}
h2 {
color: 0d6efd;
text-align: center;
margin-bottom: 25px;
}
.formTable {
width: 100%;
border-spacing: 0 12px;
}
.formTable td:first-child {
width: 180px;
font-weight: bold;
vertical-align: top;
}
.textbox {
width: 250px;
padding: 8px;
border: 1px solid bbb;
border-radius: 5px;
}
.textbox:focus {
border-color: 0d6efd;
outline: none;
}
.btn {
background: 0d6efd;
color: white;
border: none;
padding: 10px 25px;
border-radius: 5px;
cursor: pointer;
font-size: 15px;
}
.btn:hover {
background: 084298;
}
