using InsertMultple.ViewModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace InsertMultple.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Index()
        {
            var listCategory = new List<VmCategory>();
            string ECommerce = System.Configuration.ConfigurationManager.ConnectionStrings["ECommerce"].ConnectionString;
            using (SqlConnection con = new SqlConnection(ECommerce))
            {
                con.Open();
                using (SqlCommand command = new SqlCommand("SELECT [CategoryId],[CategoryName] FROM Category", con))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var oVmCategory = new VmCategory();
                        oVmCategory.CategoryId = reader["CategoryId"] == null ? 0 : Convert.ToInt32(reader["CategoryId"]);
                        oVmCategory.CategoryName = reader["CategoryName"] == null ? "" : Convert.ToString(reader["CategoryName"]);
                        listCategory.Add(oVmCategory);
                    }
                }
            }

            return View(listCategory);
        }

        [HttpGet]
        public ActionResult GetProduct()
        {
            var listProduct = new List<VmProduct>();
            string ECommerce = System.Configuration.ConfigurationManager.ConnectionStrings["ECommerce"].ConnectionString;
            using (SqlConnection con = new SqlConnection(ECommerce))
            {
                string query = @"SELECT P.ProductId
                , P.ProductName
                , P.Price
                , C.CategoryId
                , C.CategoryName 
                FROM Product P JOIN Category C ON P.CategoryId = C.CategoryId";
                con.Open();
                using (SqlCommand command = new SqlCommand(query, con))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var oVmProduct = new VmProduct();
                        oVmProduct.ProductId = reader["ProductId"].GetType().Name == "DBNull" ? 0 : Convert.ToInt32(reader["ProductId"]);
                        oVmProduct.ProductName = reader["ProductName"].GetType().Name == "DBNull" ? "" : Convert.ToString(reader["ProductName"]);
                        oVmProduct.Price = reader["Price"].GetType().Name == "DBNull" ? 0 : Convert.ToDecimal(reader["Price"]);
                        oVmProduct.CategoryId = reader["CategoryId"].GetType().Name == "DBNull" ? 0 : Convert.ToInt32(reader["CategoryId"]);
                        oVmProduct.CategoryName = reader["CategoryName"].GetType().Name == "DBNull" ? "" : Convert.ToString(reader["CategoryName"]);
                        listProduct.Add(oVmProduct);
                    }
                }
            }

            return Json(listProduct, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult AddProduct(List<VmProduct> ListProduct)
        {
            object result = null;
            string commandText = @"INSERT INTO [dbo].[Product]
                   ([ProductName]
                   ,[Price]
                   ,[CategoryId]
            )
             VALUES
                   (@ProductName
                   ,@Price
                   ,@CategoryId
            )";

            string ECommerce = System.Configuration.ConfigurationManager.ConnectionStrings["ECommerce"].ConnectionString;

            Int32 rowsAffected = 0;
            foreach (var product in ListProduct)
            {
                using (SqlConnection connection = new SqlConnection(ECommerce))
                {
                    SqlCommand command = new SqlCommand(commandText, connection);
                    // Use AddWithValue to assign Demographics.
                    // SQL Server will implicitly convert strings into XML.

                    command.Parameters.Add("@ProductName", SqlDbType.NVarChar);
                    command.Parameters["@ProductName"].Value = product.ProductName;

                    command.Parameters.Add("@Price", SqlDbType.Decimal);
                    command.Parameters["@Price"].Value = product.Price;

                    command.Parameters.Add("@CategoryId", SqlDbType.Int);
                    command.Parameters["@CategoryId"].Value = product.CategoryId;
                    
                    try
                    {
                        connection.Open();
                        rowsAffected += command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }
            }
            result = new { message = rowsAffected + " product(s) added successfully." };
            return Json(result);
        }

        [HttpGet]
        public ActionResult GetProductById(int id)
        {
            var oProduct = new VmProduct();
            string ECommerce = System.Configuration.ConfigurationManager.ConnectionStrings["ECommerce"].ConnectionString;
            using (SqlConnection con = new SqlConnection(ECommerce))
            {
                string query = @"SELECT P.ProductId
                , P.ProductName
                , P.Price
                , C.CategoryId
                , C.CategoryName 
                FROM Product P JOIN Category C ON P.CategoryId = C.CategoryId WHERE P.ProductId  = " + id;
                con.Open();
                using (SqlCommand command = new SqlCommand(query, con))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        oProduct.ProductId = reader["ProductId"].GetType().Name == "DBNull" ? 0 : Convert.ToInt32(reader["ProductId"]);
                        oProduct.ProductName = reader["ProductName"].GetType().Name == "DBNull" ? "" : Convert.ToString(reader["ProductName"]);
                        oProduct.Price = reader["Price"].GetType().Name == "DBNull" ? 0 : Convert.ToDecimal(reader["Price"]);
                        oProduct.CategoryId = reader["CategoryId"].GetType().Name == "DBNull" ? 0 : Convert.ToInt32(reader["CategoryId"]);
                        oProduct.CategoryName = reader["CategoryName"].GetType().Name == "DBNull" ? "" : Convert.ToString(reader["CategoryName"]);
                    }
                }
            }
            return Json(oProduct, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult UpdateProduct(VmProduct product)
        {
            object result = null;
            string commandText = @"UPDATE [dbo].[Product]
               SET [ProductName] = @ProductName
                  ,[Price] = @Price
                  ,[CategoryId] = @CategoryId
             WHERE ProductId = @ProductId";

            string ECommerce = System.Configuration.ConfigurationManager.ConnectionStrings["ECommerce"].ConnectionString;
            using (SqlConnection connection = new SqlConnection(ECommerce))
            {
                SqlCommand command = new SqlCommand(commandText, connection);
                // Use AddWithValue to assign Demographics.
                // SQL Server will implicitly convert strings into XML.
                command.Parameters.AddWithValue("@ProductName", product.ProductName);
                command.Parameters.AddWithValue("@Price", product.Price);
                command.Parameters.AddWithValue("@CategoryId", product.CategoryId);
                command.Parameters.AddWithValue("@ProductId", product.ProductId);

                try
                {
                    connection.Open();
                    Int32 rowsAffected = command.ExecuteNonQuery();
                    result = new { message = " product updated successfully." };
                    return Json(result);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            return Json(result);
        }

        [HttpPost]
        public ActionResult DeleteProduct(int id)
        {
            object result = null;
            string commandText = @"DELETE FROM [Product] WHERE ProductId = @ProductId";

            string ECommerce = System.Configuration.ConfigurationManager.ConnectionStrings["ECommerce"].ConnectionString;
            using (SqlConnection connection = new SqlConnection(ECommerce))
            {
                SqlCommand command = new SqlCommand(commandText, connection);
                //command.Parameters.Add("@ProductId", SqlDbType.Int);
                //command.Parameters["@ProductId"].Value = id;
                command.Parameters.AddWithValue("@ProductId", id);

                try
                {
                    connection.Open();
                    Int32 rowsAffected = command.ExecuteNonQuery();
                    result = new { message = " Product deleted successfully." };
                    return Json(result);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            return Json(result);
        }



    }
}