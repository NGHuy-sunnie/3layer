using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
namespace DAL.moder
{
    public class Students

    {
        public int id { get; set; }
        public string name { get; set; }
        public double diem { get; set; }
    }
}