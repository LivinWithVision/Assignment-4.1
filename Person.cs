using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_4._1
{
    public class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int MobilePhone { get; set; }
        public int WorkPhone { get; set; }
        public string Address { get; set; }

    }
    class Data
    {
        public static Dictionary<string, Person> phoneBook = new Dictionary<string, Person>();
    }
}
