using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;

namespace EldanHildesheim2026
{
  public class Global : System.Web.HttpApplication
  {

    protected void Application_Start(object sender, EventArgs e)
    {
      User[] yud_users = new User[100];

      yud_users[0] = new User("eldan", "1234", "Eldan Hildesheim", "Tel Aviv");
      yud_users[1] = new User("danny", "1234", "Danny Front", "Bet Itzhak");
      yud_users[2] = new User("liza", "12345", "Liza Shlik", "New York");

      int maxIndex = 2;

      Application["users"] = yud_users;
      Application["maxIndex"] = maxIndex;

    }

    protected void Session_Start(object sender, EventArgs e)
    {

    }

    protected void Application_BeginRequest(object sender, EventArgs e)
    {

    }

    protected void Application_AuthenticateRequest(object sender, EventArgs e)
    {

    }

    protected void Application_Error(object sender, EventArgs e)
    {

    }

    protected void Session_End(object sender, EventArgs e)
    {

    }

    protected void Application_End(object sender, EventArgs e)
    {

    }
  }
}
