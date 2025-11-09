using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym
{
    internal class PrivateException:Exception
    {
        public PrivateException(string message)
            : base(message) { }

        public class RightPIN:PrivateException
        {
            public RightPIN()
                :base("Error!! Please  enter a 4-digit PIN ") { }
        }
        public class WrongPIN:PrivateException
        {
            public WrongPIN()
                :base("Wrong PIN!!") { }
        }

        public class NotFoundSession:PrivateException
        {
            public NotFoundSession()
                :base("Not found the session that you entered") { }
        }
        public class RightRangeMember:PrivateException
        {
            public RightRangeMember()
                : base("Please choose a number that is amoung right range") { }
        }

        public class NotFoundMember:PrivateException
        {
            public NotFoundMember()
                :base("Not found the member") { }
        }
        public class SessionsExisting:PrivateException
        {
            public SessionsExisting()
                : base("This session still is in member's list") { }

        }
        public class CapacityFull : PrivateException
        {
            public CapacityFull()
                : base("The capacity of session is full") { }
        }
    }
}
