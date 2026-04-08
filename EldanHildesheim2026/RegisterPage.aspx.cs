using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EldanHildesheim2026
{
  public partial class RegisterPage : System.Web.UI.Page
  {
    protected void Page_Load(object sender, EventArgs e)
    {
      // This is just for testing, you can remove it later
      Utils.AddUser("david", "1234", "David Ben Yshay", "Jerusalem");
    }
  }
}
