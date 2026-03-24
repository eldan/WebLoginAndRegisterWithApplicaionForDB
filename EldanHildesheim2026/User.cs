using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EldanHildesheim2026
{
  public class User
  {
    private string userName;
    private string password;
    private string fullName;
    private string city;

    public User(string userNamee, string passwordd, string fullNamee, string cityy)
    {
      this.userName = userNamee;
      this.password = passwordd;
      this.fullName = fullNamee;
      this.city = cityy;
    }
    public string GetUserName()
    {
      return this.userName;
    }
    public string GetPassword()
    {
      return this.password;
    }
    public string GetFullName() { 
      return this.fullName;
    }
    public string GetCity()
    {
      return this.city; 
    }
  }
}
