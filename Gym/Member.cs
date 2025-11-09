using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym
{
    internal class Member:Person
    {
        private Gym gymobject;
        public Member(string name, string surname, int pın, string username, Gym gym)
            : base(name, surname, pın, username)
        {
            gymobject = gym;
            JoinDate=DateTime.Now;
        }

        List<Session> Sessions=new List<Session>();
        public DateTime JoinDate { get; set; }
        public Session LastSession { get; set; }

        public abstract class Payment
        {
            public abstract void Pay(int amount,string session); 

        }
        public class CardPayment : Payment
        {
            public override void Pay(int amount,string sessionname)
            {
                Console.WriteLine($"{amount} was paid for {sessionname} session ");
                Console.WriteLine($"You have attented the{sessionname} session");
              
            }

        }
        public class BankTransfer:Payment
        {
            string ıban;
            public override void Pay(int amount, string sessionname)
            {
                Random random = new Random();
              
                for (int i = 0; i < 25; i++)
                {
                    ıban += random.Next(1, 10);
                }
                Console.WriteLine($"The Iban:{ıban}");
                Console.WriteLine($"{amount} was paid for the {sessionname} session");

                
            }
        }








        public void JoinSession(Member member)
        {
            string ıd;
            int realıd;


            try
            {

            

                    Console.WriteLine("-----------------------------------------");
                    Console.Write("Please enter the ID of session that you want to enroll:");
                    ıd = Console.ReadLine();
                    if (string.IsNullOrEmpty(ıd)) { throw new ArgumentNullException("Please dont leave empty the ID"); }
                    realıd = int.Parse(ıd);
                    Session session = gymobject.session.FirstOrDefault(s => s.Key == realıd).Value;
                    if (session == null) { throw new PrivateException.NotFoundSession(); }
                    if (Sessions.Contains(session)) { throw new PrivateException.SessionsExisting(); }
                    if (session.Members.Count == session.Capacity) { throw new PrivateException.CapacityFull(); }
                member.Pay(session,member);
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
        
        public void Pay(Session session,Member member)
        {

          
            try
            {
                Console.WriteLine("1. Card payment");
                Console.WriteLine("2. Bank transfer");
                Console.WriteLine("------------------------");
                Console.Write("Which way do you want to pay: ");

                string choice = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(choice))
                    throw new Exception("Please choose a payment method.");

                int option = int.Parse(choice);

                switch (option)
                {
                    case 1:
                        new Member.CardPayment().Pay(session.Cost, session.Title);
                        


                        break;
                    case 2:
                        new Member.BankTransfer().Pay(session.Cost, session.Title);
                        break;
                    default:
                        Console.WriteLine("Payment failed. Invalid option.");
                        return;
                }


              session.Members.Add(member);
                member.Sessions.Add(session);
                member.LastSession = session;
                session.Members.Add(member);
                Console.WriteLine("Payment successful. You have joined the session.");
                Gym.WaitAndClear();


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

        public void LeaveSession(Member member)
        {
            string sessionname;
            
            try
            {
                Console.WriteLine("Attention!! The money will not be refunded if you leave the session earlier");
                Console.Write("Please enter the name of session that you want to leave:");
                sessionname = Console.ReadLine();
                if (string.IsNullOrEmpty(sessionname)) { throw new ArgumentNullException("Please dont leave empty the session's name"); }
                Session session = Sessions.FirstOrDefault(s => s.Title.Trim().Equals(sessionname, StringComparison.OrdinalIgnoreCase));
                if (session == null) { throw new PrivateException.NotFoundSession(); }
                member.Sessions.Remove(session);
                session.Members.Remove(member);
               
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
        public void ConfirmPın(Member member)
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
                    if (member.PIN != realpın) { throw new PrivateException.WrongPIN(); }
                   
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
            Console.WriteLine($"Member's name:{Name}");
            Console.WriteLine($"Member's surname:{Surname}");
            Console.WriteLine($"Member's username:{Username}");
        }


        public void Login(Member member)
        {
            member.ConfirmPın(member);
                    Console.Clear();

            bool devam =true;
            while (devam)
            {
                
                int realoption;
                Console.WriteLine("Welcome to member menu");
                Console.WriteLine("1.Showing the information of member");
                Console.WriteLine("2.Enroling a session");
                Console.WriteLine("3.Leaving from a session");
                Console.WriteLine("4.Showing information of subscription");
                Console.WriteLine("5.My sessions");
                Console.WriteLine("6.Exit");
                Console.WriteLine("Choose the process that you want to do:");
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
                    member.ShowInfo();
                        Gym.WaitAndClear();
                        break;

                    case 2:
                        if(gymobject.session.Count== 0)
                        {
                            Console.WriteLine("There is no session");
                            Gym.WaitAndClear();
                            break;
                        } 

                    foreach (var g in gymobject.session)
                        {
                            Console.WriteLine($"ID:{g.Key}||whose name:{g.Value.Title}");
                        }
                    member.JoinSession(member);
                        break;

                        case 3:
                        if (member.Sessions.Count == 0)
                        {
                            Console.WriteLine("There is no session");
                            Gym.WaitAndClear();
                            break;
                        }

                        foreach (var g in member.Sessions)
                        {
                            Console.WriteLine($"Name:{g.Title}");
                        }
                        member.LeaveSession(member);
                        Console.WriteLine("---------------------");

                        Console.WriteLine("Process was succesfull");
                        Gym.WaitAndClear();
                        break;

                        case 4:
                        if (member.Sessions.Count == 0)
                        {
                            Console.WriteLine("There is no session");
                            Gym.WaitAndClear();
                            break;
                        }

                        var totalcost=Sessions.Sum(b=>b.Cost);
                        var sessioncount = Sessions.Count();
                        var lastsession = member.LastSession;
                        var generalinfo = Sessions.GroupBy(nn => nn.TrainerName)
                                       .Select(b => new
                                       {
                                           trainername = b.Key,
                                           sessioncount = b.Count(),
                                           sessionsName = b.Select(kk => kk.Title).ToList()
                                       });
                        var favoriteTrainer = Sessions.GroupBy(nn => nn.TrainerName)
                                                    .Select(p => new
                                                    {
                                                        trainername = p.Key,
                                                        sessioncount = p.Count(),
                                                    }).OrderByDescending(g => g.sessioncount)
                                                    .First();

                        var mostexpensiveSession=Sessions.OrderByDescending(c=>c.Cost).First();
                  

                        Console.WriteLine($"Total Cost:{totalcost}");
                        Console.WriteLine($"The last session that member attented:{lastsession.Title}");
                        Console.WriteLine($"The count of session that member attented:{sessioncount}");
        
                        Console.WriteLine($"Most expensive session:{mostexpensiveSession.Cost}");
                        Console.WriteLine($"Your favorite trainer:{favoriteTrainer}");
                        Console.WriteLine("-----------------------------------");

                        foreach (var item in generalinfo)
                        {
                            Console.WriteLine($"Trainer name:{item.trainername}");
                            Console.WriteLine($"The count of session of trainer that you took session from:{item.sessioncount}");
                            

                            foreach (var name in item.sessionsName)
                            {
                                Console.WriteLine($"Session name:{name}");
                            }
                            Console.WriteLine("-----------------------------------");


                        }
                        Gym.WaitAndClear();
                        break;

                    case 5:
                        if (member.Sessions.Count == 0)
                        {
                            Console.WriteLine("There is no session");
                            Gym.WaitAndClear();
                            break;
                        }
                        foreach (var my in member.Sessions)
                        {
                            Console.WriteLine($"Session's name:{my.Title}||its trainer name:{my.TrainerName}");
                        }
                            Console.WriteLine("-----------------------------------");

                        Gym.WaitAndClear();
                        break ;

                    case 6:
                       devam=false;
                        Console.Clear();

                    break;

                        

                }

            }
        }



























    }
}
