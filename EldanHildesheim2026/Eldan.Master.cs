using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EldanHildesheim2026
{
  public partial class Eldan : System.Web.UI.MasterPage
  {
    protected void Page_Load(object sender, EventArgs e)
    {
      if ("ok" != Session["isLogin"])
      {
        Response.Redirect("LoginPage.aspx");
      }
    }
  }
}
