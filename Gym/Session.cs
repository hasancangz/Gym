using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym
{
    internal class Session
    {
        public string Title { get; set; }

        public string TrainerName { get; set; }
        public int Cost { get; set; }
        public int Capacity { get; set; }

       public List<Member>Members= new List<Member>();

        public Session(string title, string trainer, int count,int cost)
        {
            Title = title;
            TrainerName = trainer;
            Capacity = count;
            Cost = cost;
        }


        


    }
}
