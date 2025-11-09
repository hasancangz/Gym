using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym
{
    internal class Gym
    {

        string name;
        int realpın;
        string surname;
        string username;
        string pın;
        public Dictionary<int, Member> members = new Dictionary<int, Member>();
        public Dictionary<int, Trainer> trainers = new Dictionary<int, Trainer>();
        public Dictionary<int, Session> session = new Dictionary<int, Session>();
        int sayac = 1;
        int trainersayaç = 1;









        public Member CreateMember(Gym gymobject)
        {
            int step = 0;


            while (true)
            {
                try
                {
                    if (step == 0)
                    {
                        Console.Write("Please enter your name:");
                        name = Console.ReadLine();
                        if (string.IsNullOrEmpty(name)) { throw new ArgumentNullException("Please dont leave name empty"); }
                        foreach (char c in name)
                        {
                            if (!char.IsLetter(c) && c != ' ')
                            {
                                throw new Exception("Please enter valid name");
                            }
                        }
                        step++;
                    }
                    if (step == 1)
                    {
                        Console.Write("Please enter your surname:");
                        surname = Console.ReadLine();
                        if (string.IsNullOrEmpty(surname)) { throw new ArgumentNullException("Please dont leave surname empty"); }
                        foreach (char c in surname)
                        {
                            if (!char.IsLetter(c) && c != ' ')
                            {
                                throw new Exception("Please enter valid surname");
                            }
                        }
                        step++;


                    }
                    if (step == 2)
                    {
                        Console.Write("Please enter a username:");
                        username = Console.ReadLine();
                        if (string.IsNullOrEmpty(username)) { throw new ArgumentNullException("Please enter leave username empty"); }
                        step++;

                    }
                    if (step == 3)
                    {

                        Console.Write("Please enter a 4-digit PIN:");
                        pın = Console.ReadLine();
                        if (string.IsNullOrEmpty(pın)) { throw new ArgumentNullException("Please dont leave pın empty"); }
                        if (pın.Length != 4) { throw new PrivateException.RightPIN(); }
                        realpın = int.Parse(pın);
                        step++;


                    }
                    return new Member(name, surname, realpın, username, gymobject);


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

        }

        public Trainer CreateTrainer(Gym gymobject)
        {
            int stepp = 0;

            while (true)
            {
                try
                {
                    if (stepp == 0)
                    {
                        Console.Write("Please enter your name:");
                        name = Console.ReadLine();
                        if (string.IsNullOrEmpty(name)) throw new ArgumentNullException("Please dont leave name empty");
                        foreach (char c in name)
                        {
                            if (!char.IsLetter(c) && c != ' ')
                            {
                                throw new Exception("Please enter valid name");
                            }
                        }
                        stepp++;

                    }

                    if (stepp == 1)
                    {
                        Console.Write("Please enter your surname:");
                        surname = Console.ReadLine();
                        if (string.IsNullOrEmpty(surname)) { throw new ArgumentNullException("Please dont leave surname empty"); }
                        foreach (char c in surname)
                        {
                            if (!char.IsLetter(c) && c != ' ')
                            {
                                throw new Exception("Please enter valid surname");
                            }
                        }
                        stepp++;


                    }
                    if (stepp == 2)
                    {

                        Console.Write("Please enter a 4-digit PIN:");
                        pın = Console.ReadLine();
                        if (string.IsNullOrEmpty(pın)) { throw new ArgumentNullException("Please dont leave pın empty"); }
                        if (pın.Length != 4) { throw new PrivateException.RightPIN(); }
                        realpın = int.Parse(pın);
                        stepp++;


                    }
                    return new Trainer(name, surname, realpın, gymobject);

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
        }
        public Member FindMember()
        {
            while (true)
            {
                string ıd;
                int realId;
                try
                {
                    Console.Write("Please enter the ID of member that you want to enter:");
                    ıd = Console.ReadLine();
                    if (string.IsNullOrEmpty(ıd)) { throw new ArgumentNullException("Please dont leave ID empty"); }
                    realId = int.Parse(ıd);
                    Member member = members.FirstOrDefault(a => a.Key == realId).Value;
                    if (member == null) { throw new PrivateException.NotFoundMember(); }
                    return member;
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


        }

        public static void WaitAndClear()
        {
            Console.WriteLine("\nPress any key to try again...");
            Console.ReadKey();
            Console.Clear();
        }
        public Trainer FindTranier()
        {


            string ıd;
            int realId;
            try
            {
                Console.Write("Please enter the ID of trainer that you want to enter:");
                ıd = Console.ReadLine();
                if (string.IsNullOrEmpty(ıd)) { throw new ArgumentNullException("Please dont leave ID empty"); }
                realId = int.Parse(ıd);
                Trainer trainer = trainers.FirstOrDefault(a => a.Key == realId).Value;
                if (trainer == null) { throw new PrivateException.NotFoundMember(); }
                return trainer;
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
           


        
        public void MainMenu(Gym gymobject)
        {
            bool devam = true;
            while (devam)
            {

                int realoption;
                Console.WriteLine("Welcome to member menu");
                Console.WriteLine("1.Member entry");
                Console.WriteLine("2.Trainer entry");
                Console.WriteLine("3.New member enrollment");
                Console.WriteLine("4.New trainer enrollment");
                Console.WriteLine("5.Showing all of session");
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


                        if (gymobject.members.Count == 0)
                        {
                            Console.WriteLine("There is no member");
                            Gym.WaitAndClear();
                            break;
                        }
                       

                        foreach (var b in gymobject.members)
                        {
                            Console.WriteLine($"Member's name:{b.Value.Name}||Whose ID:{b.Key}");
                        }
                        Member member = gymobject.FindMember();

                        if (member != null)
                        {
                            member.Login(member);

                        }
                        else
                        {
                            Console.WriteLine("Error!!");
                        }
                        break;

                    case 2:

                        if (gymobject.trainers.Count == 0)
                        {
                            Console.WriteLine("There is no trainer");
                            Gym.WaitAndClear();
                            break;
                        }

                        foreach (var b in gymobject.trainers)
                        {
                            Console.WriteLine($"Trainer's name:{b.Value.Name}||Whose ID:{b.Key}");
                        }
                        Trainer trainer = gymobject.FindTranier();
                        if (trainer != null)
                        {
                            trainer.Login(trainer);

                        }
                        else
                        {
                            Console.WriteLine("Error!!");
                        }
                        break;

                    case 3:

                        Member mem = gymobject.CreateMember(gymobject);
                        gymobject.members.Add(sayac, mem);
                        mem.Login(mem);
                        sayac++;

                        break;

                    case 4:
                        Trainer trainerr = gymobject.CreateTrainer(gymobject);
                        gymobject.trainers.Add(trainersayaç, trainerr);
                        trainerr.Login(trainerr);
                        trainersayaç++;
                        break;


                        case 5:

                        if(gymobject.session.Count==0)
                        {
                            Console.WriteLine("There is no session");
                            Gym.WaitAndClear();
                            break;
                        }
                        else
                        {

                            foreach (var b in gymobject.session)
                            {
                                Console.WriteLine($"Name of session:{b.Value.Title}");

                            }
                            Gym.WaitAndClear();
                            break;

                        }



                    case 6:
                        devam = false;
                        break;
                }       
            }
        }
    }
}
                


            



















        

