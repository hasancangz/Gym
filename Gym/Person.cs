using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym
{
    abstract class Person
    {

        public string Name { get; set; }
        public string Surname { get; set; }
        public string Username { get; set; }
        private int pın;
        public int PIN
        {
            get
            {
                return pın;
            }

            set
            {
                pın = value;
            }
        }

        

        public Person(string name, string surname, int pınn, string username)
        {
            Name = name;
            Surname = surname;
            Username = username;
            pın=pınn;
        }
        public Person(string name, string surname, int pınn)
        {
            Name = name;
            Surname = surname;
            pın = pınn;
        }


        public abstract void ShowInfo();
       
    }
}
