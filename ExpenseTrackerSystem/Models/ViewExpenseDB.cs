using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ExpenseTrackerSystem.Models
{
    public class ViewExpenseDB
    {
        public int id { get; set; }
        public string description { get; set; }
        public decimal amount { get; set; }
        public System.DateTime date { get; set; }
        public string category { get; set; }

    }
}