RouteConfig.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
namespace practical_07
{
public class RouteConfig
{
public static void RegisterRoutes(RouteCollection routes)
{
routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
routes.MapRoute(
name: "Default",
url: "{controller}/{action}/{id}",
defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
);
}
}
}
FeedBackController.js
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using practical_07.Models;
namespace practical_07.Controllers
{
public class FeedbackController : Controller
{
// Temporary storage for submitted feedback
private static List<Feedback> feedbackList =
new List<Feedback>();
// Display the feedback form
[HttpGet]
public ActionResult Create()
{
return View();
}
// Process the submitted feedback
[HttpPost]
[ValidateAntiForgeryToken]
public ActionResult Create(Feedback feedback)
{
if (ModelState.IsValid)
{
feedback.Id = feedbackList.Count + 1;
feedback.SubmittedAt = DateTime.Now;
feedbackList.Add(feedback);
TempData["SuccessMessage"] =
"Feedback submitted successfully!";
return RedirectToAction("Create");
}
return View(feedback);
}
}
}
Feedback.cs
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace practical_07.Models
{
public class Feedback
{
  public int Id { get; set; }
[Required(ErrorMessage = "Please enter your name.")]
[StringLength(50, ErrorMessage = "Name cannot exceed 50 characters.")]
public string StudentName { get; set; }
[Required(ErrorMessage = "Please enter your email.")]
[EmailAddress(ErrorMessage = "Please enter a valid email address.")]
public string Email { get; set; }
[Required(ErrorMessage = "Please enter the subject.")]
public string Subject { get; set; }
[Required(ErrorMessage = "Please select a rating.")]
[Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
public int Rating { get; set; }
[Required(ErrorMessage = "Please enter your comments.")]
[StringLength(500, ErrorMessage = "Comments cannot exceed 500 characters.")]
public string Comments { get; set; }
public DateTime SubmittedAt { get; set; }
}
}
Create.cshtml
@model practical_07.Models.Feedback
@{
}
ViewBag.Title = "Submit Feedback";
<style>
.feedback-card {
max-width: 700px;
margin: auto;
padding: 30px;
background: white;
border-radius: 14px;
box-shadow: 0 8px 25px rgba(0, 0, 0, 0.08);
}
.feedback-card h2 {
color: #4f46e5;
margin-top: 0;
}
.form-group {
margin-bottom: 18px;
}
.form-group label {
display: block;
margin-bottom: 7px;
font-weight: bold;
}
.form-control {
width: 100%;
padding: 11px;
border: 1px solid #d1d5db;
border-radius: 7px;
font-size: 15px;
}
textarea.form-control {
min-height: 110px;
resize: vertical;
}
.submit-btn {
background: #4f46e5;
color: white;
border: none;
padding: 12px 24px;
border-radius: 7px;
cursor: pointer;
font-weight: bold;
}
.submit-btn:hover {
background: #3730a3;
}
.field-validation-error,
.validation-summary-errors {
color: #dc2626;
font-size: 14px;
  }
.input-validation-error {
border-color: #dc2626;
}
</style>
<div class="feedback-card">
<h2>‘ ) ¸
• Student Feedback Form</h2>
<p>Share your experience with us.</p>
@Html.Partial("_FeedbackMessage")
@using (Html.BeginForm("Create", "Feedback", FormMethod.Post))
{
@Html.AntiForgeryToken()
@Html.ValidationSummary(false, "", new { @class = "validation-summary-errors" })
<div class="form-group">
@Html.LabelFor(m => m.StudentName)
@Html.TextBoxFor(m => m.StudentName,
new { @class = "form-control", placeholder = "Enter your name" })
@Html.ValidationMessageFor(m => m.StudentName)
</div>
<div class="form-group">
@Html.LabelFor(m => m.Email)
@Html.TextBoxFor(m => m.Email,
new { @class = "form-control", placeholder = "Enter your email", type = "email" })
@Html.ValidationMessageFor(m => m.Email)
</div>
<div class="form-group">
@Html.LabelFor(m => m.Subject)
@Html.TextBoxFor(m => m.Subject,
new { @class = "form-control", placeholder = "Feedback subject" })
@Html.ValidationMessageFor(m => m.Subject)
</div>
<div class="form-group">
@Html.LabelFor(m => m.Rating)
@Html.DropDownListFor(m => m.Rating,
new SelectList(new[]
{
  new { Value = 0, Text =
"
-- Select Rating --
" },
new { Value = 1, Text = "1 - Poor" },
new { Value = 2, Text = "2 - Fair" },
new { Value = 3, Text = "3 - Good" },
new { Value = 4, Text = "4 - Very Good" },
new { Value = 5, Text = "5 - Excellent" }
}, "Value", "Text"),
new { @class = "form-control" })
@Html.ValidationMessageFor(m => m.Rating)
</div>
<div class="form-group">
@Html.LabelFor(m => m.Comments)
@Html.TextAreaFor(m => m.Comments,
new { @class = "form-control", placeholder = "Write your feedback here..." })
@Html.ValidationMessageFor(m => m.Comments)
</div>
<button type="submit" class="submit-btn">Submit Feedback</button>
}
</div>
_FeedBackMessage.cshtml
@if (TempData["SuccessMessage"] != null)
{
<div class="success-message">
@TempData["SuccessMessage"]
</div>
}
<style>
.success-message {
background-color: #d1fae5;
color: #065f46;
border: 1px solid #6ee7b7;
padding: 14px 18px;
border-radius: 8px;
margin-bottom: 20px;
font-weight: bold;
}
</style>
               }
nav a:hover {
color: #7c3aed;
}
main {
max-width: 1000px;
margin: 35px auto;
padding: 0 20px;
min-height: 350px;
}
footer {
background: #1f2937;
color: white;
text-align: center;
padding: 20px;
}
</style>
</head>
<body>
<header>
<h1>Feedback Management System</h1>
<p>We value your feedback!</p>
</header>
<nav>
</nav>
<a href="@Url.Action("Create", "Feedback")">Submit Feedback</a>
<a href="@Url.Action("Index", "Home")">Home</a>
<main>
@RenderBody()
</main>
<footer>
</footer>
</body>
</html>
               
