using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinkDemo
{
    public class NPC : Human
    {
        public string Occupation {  get; set; }
        public NPC(string name, int age, string city, string occupation) : base(name, age, city)
        {
            Occupation = occupation;
        }
        public override string RoleDescription()
        {
            return $"{Name} working as {Occupation} in {City}";
        }
    }
}
