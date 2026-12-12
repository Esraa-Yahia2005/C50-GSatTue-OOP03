using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment3_OOP
{
    public class Driver
    {

        public int Id { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }

        public Driver(int id, string fullName, string phone)   // نفس اسم الكلاس
        {
            Id = id;
            FullName = fullName;
            Phone = phone;
        }
    }
}