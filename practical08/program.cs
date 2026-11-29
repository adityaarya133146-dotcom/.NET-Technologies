RouteConfig.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
namespace practical_08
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
InventoryController.cs
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;
using practical_08.Models;
namespace practical_08.Controllers
{
public class InventoryController : Controller
{
private string connectionString =
ConfigurationManager.ConnectionStrings["InventoryConnection"].ConnectionString;
// READ: Display all inventory products
public ActionResult Index()
{
List<Inventory> products = new List<Inventory>();
using (SqlConnection con = new SqlConnection(connectionString))
{
string query = "SELECT * FROM Inventory";
SqlCommand cmd = new SqlCommand(query, con);
con.Open();
SqlDataReader reader = cmd.ExecuteReader();
while (reader.Read())
{
Inventory item = new Inventory();
item.ProductId = (int)reader["ProductId"];
item.ProductName = reader["ProductName"].ToString();
item.Category = reader["Category"].ToString();
item.Quantity = (int)reader["Quantity"];
item.Price = (decimal)reader["Price"];
products.Add(item);
}
}
return View(products);
}
// CREATE: Display the form
public ActionResult Create()
{
return View();
}
// CREATE: Save the new product
[HttpPost]
public ActionResult Create(Inventory item)
{
if (ModelState.IsValid)
{
using (SqlConnection con = new SqlConnection(connectionString))
{
string query = @"INSERT INTO Inventory
(ProductName, Category, Quantity, Price)
VALUES
(@ProductName, @Category, @Quantity, @Price)";
SqlCommand cmd = new SqlCommand(query, con);
cmd.Parameters.AddWithValue("@ProductName", item.ProductName);
cmd.Parameters.AddWithValue("@Category", item.Category);
cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
cmd.Parameters.AddWithValue("@Price", item.Price);
con.Open();
cmd.ExecuteNonQuery();
}
return RedirectToAction("Index");
}
return View(item);
}
// UPDATE: Display the existing product
public ActionResult Edit(int id)
{
Inventory item = null;
using (SqlConnection con = new SqlConnection(connectionString))
{
string query = @"SELECT * FROM Inventory
WHERE ProductId = @ProductId";
SqlCommand cmd = new SqlCommand(query, con);
cmd.Parameters.AddWithValue("@ProductId", id);
con.Open();
using (SqlDataReader reader = cmd.ExecuteReader())
{
if (reader.Read())
{
item = new Inventory
{
ProductId = (int)reader["ProductId"],
ProductName = reader["ProductName"].ToString(),
Category = reader["Category"].ToString(),
Quantity = (int)reader["Quantity"],
Price = (decimal)reader["Price"]
};
}
}
}
if (item == null)
return HttpNotFound();
return View(item);
}
// UPDATE: Save the edited product
[HttpPost]
public ActionResult Edit(Inventory item)
{
if (ModelState.IsValid)
{
using (SqlConnection con = new SqlConnection(connectionString))
{
string query = @"UPDATE Inventory
SET ProductName = @ProductName,
Category = @Category,
Quantity = @Quantity,
Price = @Price
WHERE ProductId = @ProductId";
SqlCommand cmd = new SqlCommand(query, con);
cmd.Parameters.AddWithValue("@ProductId", item.ProductId);
cmd.Parameters.AddWithValue("@ProductName", item.ProductName);
cmd.Parameters.AddWithValue("@Category", item.Category);
cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
cmd.Parameters.AddWithValue("@Price", item.Price);
con.Open();
cmd.ExecuteNonQuery();
}
return RedirectToAction("Index");
}
return View(item);
}
// DELETE: Display confirmation page
public ActionResult Delete(int id)
{
Inventory item = null;
using (SqlConnection con = new SqlConnection(connectionString))
{
string query = "SELECT * FROM Inventory WHERE ProductId = @ProductId";
SqlCommand cmd = new SqlCommand(query, con);
cmd.Parameters.AddWithValue("@ProductId", id);
con.Open();
using (SqlDataReader reader = cmd.ExecuteReader())
{
if (reader.Read())
{
item = new Inventory
{
ProductId = (int)reader["ProductId"],
ProductName = reader["ProductName"].ToString(),
Category = reader["Category"].ToString(),
Quantity = (int)reader["Quantity"],
Price = (decimal)reader["Price"]
};
}
}
}
f (item == null)
return HttpNotFound();
return View(item);
}
// DELETE: Remove the product from the database
[HttpPost]
public ActionResult DeleteConfirmed(int id)
{
using (SqlConnection con = new SqlConnection(connectionString))
{
string query = "DELETE FROM Inventory WHERE ProductId = @ProductId";
SqlCommand cmd = new SqlCommand(query, con);
cmd.Parameters.AddWithValue("@ProductId", id);
con.Open();
cmd.ExecuteNonQuery();
}
return RedirectToAction("Index");
}
}
}
Inventory.cs
namespace practical_08.Models
{
public class Inventory
{
public int ProductId { get; set; }
public string ProductName { get; set; }
public string Category { get; set; }
public int Quantity { get; set; }
public decimal Price { get; set; }
}
}
Create.cshtml
@model practical_08.Models.Inventory
@{
}
ViewBag.Title = "Add Product";
<div style="max-width:650px; margin:40px auto; padding:30px;
background:#fff; border-radius:15px;
box-shadow:0 5px 20px #ddd;">
<h2 style="color:#4f46e5; text-align:center;">
Add New Product
</h2>
@using (Html.BeginForm())
{
<p>Product Name</p>
@Html.TextBoxFor(m => m.ProductName,
new { @class = "form-control", required = "required" })
<p style="margin-top:15px;">Category</p>
@Html.TextBoxFor(m => m.Category,
new { @class = "form-control", required = "required" })
<p style="margin-top:15px;">Quantity</p>
@Html.TextBoxFor(m => m.Quantity,
new { @class = "form-control", type = "number", min = "0", required = "required" })
<p style="margin-top:15px;">Price (₹)</p>
@Html.TextBoxFor(m => m.Price,
new { @class = "form-control", type = "number", step = "0.01", min = "0", required = "required" })
<br />
  <button type="submit"
style="background:#4f46e5; color:white;
padding:12px 25px; border:0;
border-radius:8px; cursor:pointer;">
Save Product
</button>
@Html.ActionLink("Back to Inventory", "Index", null,
new { style = "margin-left:15px;" })
}
</div>
Edit.cshtml
@model practical_08.Models.Inventory
@{
}
ViewBag.Title = "Edit Product";
<div style="max-width:650px; margin:40px auto; padding:30px;
background:#fff; border-radius:15px;
box-shadow:0 5px 20px #ddd;">
<h2 style="color:#4f46e5; text-align:center;">Edit Product</h2>
@using (Html.BeginForm())
{
@Html.HiddenFor(m => m.ProductId)
<p>Product Name</p>
@Html.TextBoxFor(m => m.ProductName,
new { @class = "form-control", required = "required" })
<p style="margin-top:15px;">Category</p>
@Html.TextBoxFor(m => m.Category,
new { @class = "form-control", required = "required" })
<p style="margin-top:15px;">Quantity</p>
@Html.TextBoxFor(m => m.Quantity,
new { @class = "form-control", type = "number", min = "0", required = "required" })
  <p style="margin-top:15px;">Price (₹)</p>
@Html.TextBoxFor(m => m.Price,
new { @class = "form-control", type = "number", step = "0.01", min = "0", required = "required" })
<br />
<button type="submit"
style="background:#4f46e5; color:white; padding:12px 25px;
border:0; border-radius:8px; cursor:pointer;">
Update Product
</button>
@Html.ActionLink("Back to Inventory", "Index", null,
new { style = "margin-left:15px;" })
}
</div>
Delete.cshtml
@model practical_08.Models.Inventory
@{
}
ViewBag.Title = "Delete Product";
<div style="max-width:600px; margin:50px auto; padding:30px;
background:white; border-radius:15px;
box-shadow:0 5px 20px #ddd;">
<h2 style="color:#dc2626;">Delete Product</h2>
<p>Are you sure you want to delete this product?</p>
<hr />
<p><strong>Product ID:</strong> @Model.ProductId</p>
<p><strong>Name:</strong> @Model.ProductName</p>
<p><strong>Category:</strong> @Model.Category</p>
<p><strong>Quantity:</strong> @Model.Quantity</p>
<p><strong>Price:</strong> ₹@Model.Price</p>
@using (Html.BeginForm("DeleteConfirmed", "Inventory",
new { id = Model.ProductId },
FormMethod.Post))
{
<button type="submit"
style="background:#dc2626; color:white; padding:10px 20px;
border:0; border-radius:6px; cursor:pointer;">
Yes, Delete
</button>
@Html.ActionLink("Cancel", "Index", null,
new { style = "margin-left:15px;" })
}
</div>
Index.cshtml
@model IEnumerable<practical_08.Models.Inventory>
@{
}
ViewBag.Title = "Inventory Management";
<div style="max-width:1200px; margin:40px auto; padding:30px;
background:white; border-radius:15px;
box-shadow:0 5px 20px #ddd;">
<h2 style="text-align:center; color:#4f46e5; margin-bottom:25px;">
J ´
u , ◆ Inventory Management
</h2>
<p>
@Html.ActionLink("+ Add New Product", "Create", "Inventory",
null, new
{
style = "display:inline-block; background:#4f46e5; color:white; padding:12px 20px; border-
radius:8px; text-decoration:none; margin-bottom:20px;"
})
</p>
<table style="width:100%; border-collapse:collapse; text-align:center;">
<thead>
<tr style="background:#4f46e5; color:white;">
<th style="padding:14px;">Product ID</th>
<th style="padding:14px;">Product Name</th>
<th style="padding:14px;">Category</th>
<th style="padding:14px;">Quantity</th>
<th style="padding:14px;">Price (₹)</th>
<th style="padding:14px;">Actions</th>
</tr>
</thead>
<tbody>
{
@foreach (var item in Model)
<tr style="border-bottom:1px solid #ddd;">
<td style="padding:14px;">@item.ProductId</td>
<td style="padding:14px;">@item.ProductName</td>
<td style="padding:14px;">@item.Category</td>
<td style="padding:14px;">@item.Quantity</td>
<td style="padding:14px;">@item.Price.ToString("N2")</td>
<td style="padding:14px; white-space:nowrap;">
@Html.ActionLink("✏ Edit", "Edit",
new { id = item.ProductId },
new
{
style = "display:inline-block; background:#16a34a; color:white; padding:8px 12px;
border-radius:6px; text-decoration:none; margin:3px;"
})
@Html.ActionLink(" ¯
_ Delete", "Delete",
new { id = item.ProductId },
new
{
style = "display:inline-block; background:#dc2626; color:white; padding:8px 12px;
border-radius:6px; text-decoration:none; margin:3px;"
})
</td>
</tr>
}
</tbody>
</table>
</div>
_Layout.cshtml
<!DOCTYPE html>
<html>
<head>
<meta charset="utf-8" />
<meta name="viewport" content="width=device-width, initial-scale=1.0" />
<title>@ViewBag.Title - Inventory Management</title>
<style>
* {
box-sizing: border-box;
}
body {
margin: 0;
font-family: Arial, sans-serif;
background: #f1f5f9;
color: #1e293b;
}
.navbar {
background: #4338ca;
padding: 18px 6%;
display: flex;
justify-content: space-between;
align-items: center;
flex-wrap: wrap;
gap: 15px;
box-shadow: 0 3px 10px rgba(0,0,0,0.12);
}
.brand {
color: white;
font-size: 23px;
font-weight: bold;
text-decoration: none;
}
.nav-links {
display: flex;
gap: 22px;
flex-wrap: wrap;
}
.nav-links a {
color: white;
text-decoration: none;
font-weight: bold;
}
}
.nav-links a:hover {
color: #c7d2fe;
.main-content {
width: 92%;
max-width: 1250px;
min-height: 65vh;
margin: 35px auto;
}
.footer {
text-align: center;
padding: 22px;
color: #64748b;
border-top: 1px solid #cbd5e1;
margin-top: 35px;
}
}
input, select, textarea {
max-width: 100%;
@@media (max-width: 600px) {
.navbar {
flex-direction: column;
align-items: flex-start;
}
}
.main-content {
width: 96%;
}
</style>
</head>
<body>
<header class="navbar">
<a href="@Url.Action("Index", "Inventory")" class="brand">
, J ◆ u
´ Inventory Management
</a>
<nav class="nav-links">
<a href="@Url.Action("Index", "Inventory")">Home</a>
<a href="@Url.Action("Create", "Inventory")">Add Product</a>
</nav>
</header>
<main class="main-content">
@RenderBody()
</main>
<footer class="footer">
&copy; @DateTime.Now.Year Inventory Management System
| Built with ASP.NET MVC &amp; ADO.NET
</footer>
</body>
</html>
