using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FINAL_PROJECT_Gonato_Buenbrazo
{
    internal class LOGIN_ADMIN : GAME
    {
       
        public LOGIN_ADMIN(string username, string password)
        {
            this.username = username;
            this.password = password;
        }

        public bool PlayerLogValid() // Check if the username and password are valid
        {
         
            return username == "admin" && password == "admin";
        }
    }
}
