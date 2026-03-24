using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static System.Collections.Specialized.BitVector32;

namespace EldanHildesheim2026
{
  public partial class LoginPage : System.Web.UI.Page
  {
    public string errMsg = "";
    public string msg = "";
    protected void Page_Load(object sender, EventArgs e)
    {
     
      // בודק אם הטופס נשלח
      if (!IsPostBack)
      {
        msg = "Enter User Name and Password";
      }
      else
      {
        msg = "Re-enter credential";
        string username = Request.Form["userNameInput"];
        string password = Request.Form["userPasswordInput"];
        // בודק אם שם משתמש וסיסמא הם נכונים
       
        int usersCount = Utils.GetMaxIndex();
        for (int i = 0; i <= usersCount; i++)
        {
          User comparedUser = Utils.GetYudUsers()[i];
          if (username == comparedUser.GetUserName() && password == comparedUser.GetPassword())
          {
            Session["isLogin"] = "ok";
            Session["fullName"] = comparedUser.GetFullName();
            Session["city"] = comparedUser.GetCity();
            Response.Redirect("WelcomePage.aspx");
          }
        }
        // here
        errMsg = "User name not found or password not correct";
      }
    }
  }
}
