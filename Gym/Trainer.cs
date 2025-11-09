using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym
{
    internal class Trainer : Person
    {
        private Gym gymobject;
        public Trainer(string name, string surname, int pın, Gym gym)
            : base(name, surname, pın)
        {
            gymobject = gym;
        }


    Dictionary<int,Session>sessions=new Dictionary<int,Session>();


        static int sayac = 0;




        public Session CreateSession(Trainer trainer)
        {
            string nameofsession = "";
           
            string count = "";
            string cost = "";
            int realcost = 0;

            int realcount = 0;


            int step = 0;
            
            
                try
                {
                    if (step == 0)
                    {
                        Console.Write("Please enter the name of session:");
                        nameofsession = Console.ReadLine();
                        if (string.IsNullOrEmpty(nameofsession)) { throw new ArgumentNullException("Please dont leave nameofsession empty"); }
                        foreach (char c in nameofsession)
                        {
                            if (!char.IsLetter(c) && c != ' ')
                            {
                                throw new Exception("Please enter valid nameofsession");
                            }
                        }
                        step++;
                    }
         
                    if (step == 1)
                    {
                        Console.Write("Please enter the count of people in session:");
                        count = Console.ReadLine();
                        if (string.IsNullOrEmpty(count)) { throw new ArgumentNullException("Please dont leave the count of people in session"); }
                        realcount = int.Parse(count);
                        if (realcount > 100) { throw new Exception("Plase dont enter the count of people in session more than 100"); }
                        step++;


                    }
                    if (step == 2)
                    {
                        Console.Write("Please determine the cost of joining to session:");
                        cost = Console.ReadLine();
                        if (string.IsNullOrEmpty(cost)) { throw new ArgumentNullException("Please dont leave empty the cost of session"); }
                        realcost = int.Parse(cost);
                        step++;


                    }

                       return new Session(nameofsession,trainer.Name , realcount,realcost);

                }
                catch (PrivateException ex)
                {
                    Console.WriteLine($"Message:{ex.Message}");
                    if (ex.InnerException != null)
                    {
                        Console.WriteLine($"System message:{ex.InnerException.Message}");
                    }
                    Gym.WaitAndClear();

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Message:{ex.Message}");
                    if (ex.InnerException != null)
                    {
                        Console.WriteLine($"System message:{ex.InnerException.Message}");
                    }
                    Gym.WaitAndClear();

                }

            return null;
            
        }
        public void RemoveMember()
        {
            string ıd;
            int realId;
            try
            {
                Console.Write("Please enter the ID of member that you want to remove:");
                ıd = Console.ReadLine();
                if (string.IsNullOrEmpty(ıd)) { throw new ArgumentNullException("Please dont leave ID empty"); }
                realId = int.Parse(ıd);
                Member member = gymobject.members.FirstOrDefault(a => a.Key == realId).Value;
                if (member == null) { throw new PrivateException.NotFoundMember(); }
                gymobject.members.Remove(realId);
                Console.WriteLine("The member was removed succesfully");
            }
            catch (PrivateException ex)
            {
                Console.WriteLine($"Message:{ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"System message:{ex.InnerException.Message}");
                }
                Gym.WaitAndClear();

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message:{ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"System message:{ex.InnerException.Message}");
                }
                Gym.WaitAndClear();

            }

        }


        public int CancelSession(Trainer trainer)
        {
            string sessionn;
            int realsession;


            try
            {
                Console.Write("Please enter ID of session that you want to delete:");
                sessionn = Console.ReadLine();
                if (string.IsNullOrEmpty(sessionn)) { throw new ArgumentNullException("Please dont leave session part empty"); }
                realsession = int.Parse(sessionn);
                Session session =trainer.sessions.FirstOrDefault(a => a.Key == realsession).Value;
                if (session == null) { throw new PrivateException.NotFoundSession(); }
                return realsession;




            }
            catch (PrivateException ex)
            {
                Console.WriteLine($"Message:{ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"System message:{ex.InnerException.Message}");
                }
                Gym.WaitAndClear();
                return 0;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message:{ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"System message:{ex.InnerException.Message}");
                }
                Gym.WaitAndClear();
                return 0;
            }

        }

        

        public void ConfirmPın(Trainer trainer)
        {
            int attempt = 0;
            string pın;
            int realpın;

            while (attempt < 3)
            {
                try
                {
                    Console.Write("Please confirm your pın to continue to menu:");
                    pın = Console.ReadLine();
                    if (string.IsNullOrEmpty(pın)) { throw new ArgumentNullException("Please dont leave empty"); }
                    if (pın.Length != 4) { throw new PrivateException.RightPIN(); }
                    
                    realpın = int.Parse(pın);
                    if (trainer.PIN != realpın) { throw new PrivateException.WrongPIN(); }
         

                    break;
                    
                }
                catch (PrivateException ex)
                {
                    attempt++;
                    Console.WriteLine($"Message:{ex.Message}");
                    Console.WriteLine("---------------------");

                    Console.WriteLine($"You have {3 - attempt} attepmpts to confirm");
                    if (ex.InnerException != null)
                    {
                        Console.WriteLine($"System message:{ex.InnerException.Message}");
                    }

                    Gym.WaitAndClear();

                }
                catch (Exception ex)
                {
                    attempt++;


                    Console.WriteLine($"Message:{ex.Message}");
                    Console.WriteLine("---------------------");
                    Console.WriteLine($"You have {3 - attempt} attepmpts to confirm");

                    if (ex.InnerException != null)
                    {
                        Console.WriteLine($"System message:{ex.InnerException.Message}");
                    }
                    Gym.WaitAndClear();



                }
                if (attempt == 3)
                {
                    Environment.Exit(0);
                }
            }
        }
        public override void ShowInfo()
        {
            Console.WriteLine($"Trainer's name:{Name}");
            Console.WriteLine($"Trainer's surname:{Surname}");

        }
        public void Login(Trainer trainer)
        {

            trainer.ConfirmPın(trainer);

            Console.Clear();
            bool devam = true;

            while (devam)
            {
       
                int realoption;
                Console.WriteLine("Welcome to trainer menu");
                Console.WriteLine("1.Creating a session");
                Console.WriteLine("2.Removing a member from session");
                Console.WriteLine("3.Canceling a session");
                Console.WriteLine("4.Showing my sessions");
                Console.WriteLine("5.Member participation rate");
                Console.WriteLine("6.Exit");
                Console.Write("Choose the process that you want to do:");
                string a = Console.ReadLine();
                try
                {
                    if (string.IsNullOrEmpty(a)) { throw new ArgumentNullException("Please dont leave empty"); }
                    realoption = int.Parse(a);
                    if (realoption < 0 || realoption > 6) { throw new PrivateException.RightRangeMember(); }

                }
                catch (PrivateException ex)
                {
                    Console.WriteLine($"Message:{ex.Message}");
                    if (ex.InnerException != null)
                    {
                        Console.WriteLine($"System message:{ex.InnerException.Message}");
                    }
                    Gym.WaitAndClear();
                    continue;

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Message:{ex.Message}");
                    if (ex.InnerException != null)
                    {
                        Console.WriteLine($"System message:{ex.InnerException.Message}");
                    }
                    Gym.WaitAndClear();
                    continue;

                }
                switch (realoption)
                {
                    case 1:
                        Session sessio= trainer.CreateSession(trainer);
                        if (sessio == null)
                        {
                            Console.WriteLine("Error");
                            Gym.WaitAndClear();
                            break;
                        }
                        sayac++;

                        trainer.sessions.Add(sayac,sessio);
                      
                        gymobject.session.Add(sayac,sessio);
                   
                        Console.WriteLine("Process was succesfully");
                        Gym.WaitAndClear();
                        break;

                     
                    case 2:
                        if(gymobject.members.Count==0)
                        {
                            Console.WriteLine("There is no members");
                            Gym.WaitAndClear();
                            break;
                        }

                        foreach (var g in gymobject.members)
                        {
                            Console.WriteLine($"ID:{g.Key}||whose name {g.Value.Name}");
                        }
                        Console.WriteLine("--------------------------------");
                        trainer.RemoveMember();
                        Gym.WaitAndClear();
                        break;

                        case 3:
                        if(trainer.sessions.Count==0)
                        {
                            Console.WriteLine("There is no session");
                            Gym.WaitAndClear();
                            break;


                        }
                        foreach (var g in trainer.sessions )
                        {
                            Console.WriteLine($"ID:{g.Key}||whose name:{g.Value.Title}");
                        }
                        Console.WriteLine("------------------------------");
                        int ID=trainer.CancelSession(trainer);
                        if(ID==0)
                        {
                            Console.WriteLine("Error");
                            Gym.WaitAndClear();
                        break;
                        }
                        var value=sessions[ID];
                        var gymkey=gymobject.session.FirstOrDefault(x=>x.Value==value).Key;
                        gymobject.session.Remove(gymkey);
                        trainer.sessions.Remove(ID);


                        Console.WriteLine("Removing process was succesfully");
                        Gym.WaitAndClear();
                        break;

                        case 4:
                        
                       
                        if (sessions.Count == 0)
                        {
                            Console.WriteLine("There is no session");
                            Gym.WaitAndClear();
                            break;
                        }
                        var mysession = sessions.Select(g => g.Value.Title);
                        foreach (var g in mysession)
                        {
                            Console.WriteLine("Session's name:" + g);
                        }
                        Gym.WaitAndClear();
                        break;

                        case 5:
                        if (sessions.Count == 0)
                        {
                            Console.WriteLine("There is no attending");
                            Gym.WaitAndClear();
                            break;
                        }

                        double totalcost = 0;
                        var averagesessionrate = sessions.Average(s => (double)s.Value.Members.Count / s.Value.Capacity * 100);
                        var countt=sessions.Count;
                        foreach (var g in sessions)
                        {
                            int     count=g.Value.Members.Count();
                             double earing= count * g.Value.Cost;
                            totalcost += earing;

                        }
                        Console.WriteLine("Total earning:"+totalcost);


                        var b = sessions.Select(l => new
                        {
                            sessionName = l.Value.Title,
                            average = l.Value.Members.Count / l.Value.Capacity * 100

                        });
                        foreach (var l in b)
                        {
                            Console.WriteLine("Session name:" + l.sessionName);
                            Console.WriteLine("Average of attending:"+l.average);
                            Console.WriteLine("------------------------");

                        }
                        Console.WriteLine($"Average session rate:{averagesessionrate}");
                        Gym.WaitAndClear();
                        break;

                        case 6:
                        devam = false;
                        Console.Clear();


                        break;





                }
            }
        }

    }
}










      

