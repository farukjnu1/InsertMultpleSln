
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InsertMultple.ViewModels
{
    public class VmProduct
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public string ImagePath { get; set; }
        public DateTime? ExpireDate { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public HttpPostedFile ImageFile { get; set; }
    }
}