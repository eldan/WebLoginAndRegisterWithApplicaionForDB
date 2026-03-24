using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EldanHildesheim2026
{
  public class Utils
  {
    public static User[] GetYudUsers()
    {
      return (User[])HttpContext.Current.Application["users"];
    }
    public static int GetMaxIndex()
    {
      return (int)HttpContext.Current.Application["maxIndex"];
    }
    public static void AddUser(string userName, string password, string fullName, string city)
    {
      HttpContext.Current.Application.Lock();

      int maxIndex = GetMaxIndex();
      User[] yud_users = GetYudUsers();

      maxIndex++;
      yud_users[maxIndex] = new User(userName, password, fullName, city);

      HttpContext.Current.Application["users"] = yud_users;
      HttpContext.Current.Application["maxIndex"] = maxIndex;

      HttpContext.Current.Application.UnLock();
    }
  }
}
