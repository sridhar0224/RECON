using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;
using Sample.App_Class;
using Microsoft.VisualBasic.Logging;

namespace GMMS
{
    public partial class MainMaster : System.Web.UI.MasterPage
    {
        string Query;
        string value;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();
                Validate(this.Page, forgeryToken);
                // Mainthread();
                if (Request.Cookies["AuthToken"] != null)
                {
                    value = Request.Cookies["AuthToken"].Value;
                }
                if (Session["AuthToken"].ToString() == value)
                {
                }
                else if (value == "")
                {
                    checksession();
                    Session.Abandon();
                    Response.Redirect("Default.aspx");
                    return;
                }
                else if (value == "null" || value == "Null")
                {
                    checksession();
                    Session.Abandon();
                    Response.Redirect("Default.aspx");
                    return;
                }
                else
                {
                    checksession();
                    Session.Abandon();
                    Response.Redirect("Default.aspx");
                    return;
                }
                if (!IsPostBack)
                {
                    Session["LogFileName"] = "E:\\MAY2023\\OLD08-JUL-23\\FILESS\\FILESS\\Sample\\Sample\\Sample\\Files\\sri.txt";
                    dt = Menudetails();
                    DynamicMenuControlPopulation(dt, 0, null);
                    lblUser.Text = "NexRECON";
                    Session["FinId"] = "F2";
                    Session["General_DB"] = "1";
                    Session["FinName"] = "F2";
                    Session["PFinId"] = "F2";
                    Session["UserId"] = "122";
                    Session["USER_TYPE"] = "D";
                    Session["LogFileName"] = "E:\\MAY2023\\OLD08-JUL-23\\FILESS\\FILESS\\Sample\\Sample\\Sample\\Files\\sri.txt";
                }
            }
            catch (Exception ex)
            {
                checksession();
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
        }


        //private void PopulateMenu(DataTable dt, int parentMenuId, MenuItem parentMenuItem)
        //{
        //    string currentPage = Path.GetFileName(Request.Url.AbsolutePath);
        //    foreach (DataRow row in dt.Rows)
        //    {
        //        MenuItem menuItem = new MenuItem
        //        {
        //            Value = row["MENU_ID"].ToString(),
        //            Text = row["MENU_NAME"].ToString(),
        //            NavigateUrl = row["MENU_URL"].ToString(),
        //            Selected = row["MENU_URL"].ToString().EndsWith(currentPage, StringComparison.CurrentCultureIgnoreCase)
        //        };
        //        if (parentMenuId == 0)
        //        {
        //            menuBar.Items.Add(menuItem);
        //            DataTable dtChild = this.gridd(int.Parse(menuItem.Value));
        //            DynamicMenuControlPopulation(dtChild, int.Parse(menuItem.Value), menuItem);                   
        //        }
        //        else
        //        {

        //            parentMenuItem.ChildItems.Add(menuItem);
        //            DataTable dtChild = this.gridd(int.Parse(menuItem.Value));
        //            DynamicMenuControlPopulation(dtChild, int.Parse(menuItem.Value), menuItem);
        //        }
        //    }
        //}
        public void checksession()
        {
            if (Session["LoggedIn"] != null && Session["AuthToken"] != null
           && Request.Cookies["AuthToken"] != null)
            {
                if (!Session["AuthToken"].ToString().Equals(
                   Request.Cookies["AuthToken"].Value))
                {
                    Session.Clear();
                    Session.Abandon();
                    Session.RemoveAll();

                    if (Request.Cookies["ASP.NET_SessionId"] != null)
                    {
                        Response.Cookies["ASP.NET_SessionId"].Value = string.Empty;
                        Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddMonths(-20);
                    }

                    if (Request.Cookies["AuthToken"] != null)
                    {
                        Response.Cookies["AuthToken"].Value = string.Empty;
                        Response.Cookies["AuthToken"].Expires = DateTime.Now.AddMonths(-20);
                    }
                    UpdateLogOut();
                    
                }
            }
        }

        public void UpdateLogOut()
        {
            try
            {
                string[] Query = new string[2];
                Query[0] = "UPDATE RECON_USER_LOG_INFORMATION SET USER_LOGOUT_TIME=CURRENT_TIMESTAMP,USER_LOGINSTATUS=0 WHERE USER_ID='" + HttpContext.Current.Session["UserId"].ToString() + "' and USER_LOGINSTATUS=1";
                Query[1] = "update RECON_USER_INFORMATION set user_loginstatus=0 where USER_ID='" + HttpContext.Current.Session["UserId"].ToString() + "' and user_loginstatus=1";

                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ExecuteDML(Query[0], CommandType.Text);
                    DAL.ExecuteDML(Query[1], CommandType.Text);
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ExecuteDML(Query[0], CommandType.Text);
                    DAL.ExecuteDML(Query[1], CommandType.Text);
                }

            }
            catch (Exception Ex)
            {
                
            }
        }
        public static void Validate(Page page, HiddenField forgeryToken)
        {
            if (!page.IsPostBack)
            {
                Guid antiforgeryToken = Guid.NewGuid();
                page.Session["AntiforgeryToken"] = antiforgeryToken;
                forgeryToken.Value = antiforgeryToken.ToString();
            }
            else
            {
                Guid stored = (Guid)page.Session["AntiforgeryToken"];
                Guid sent = new Guid(forgeryToken.Value);
                if (sent != stored)
                {
                    // you can throw an exception, in my case I'm just logging the user out
                    page.Session.Abandon();
                    page.Response.Redirect("~/Default.aspx");
                }
            }
        }

        public string GetSessionID()
        {
            try
            {
                string Session_Val = string.Empty;
                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    Session_Val = DAL.ReturnScalar("SELECT SESSION_ID FROM recon_user_information WHERE USER_NAME = '" + HttpContext.Current.Session["UserName"] + "' and USER_LOGINSTATUS = 1", CommandType.Text);
                }
                else
                {

                }
                return Session_Val;
            }
            catch (Exception Ex)
            {
                
                return "";
            }
        }
        protected void DynamicMenuControlPopulation(DataTable dt, int parentMenuId, MenuItem parentMenuItem)
        {
            string currentPage = Path.GetFileName(Request.Url.AbsolutePath);
            foreach (DataRow row in dt.Rows)
            {
                MenuItem menuItem = new MenuItem
                {
                    Value = row["MENU_ID"].ToString(),
                    Text = row["MENU_NAME"].ToString(),
                    NavigateUrl = row["MENU_URL"].ToString(),
                    Selected = row["MENU_URL"].ToString().EndsWith(currentPage, StringComparison.CurrentCultureIgnoreCase)
                };
                
                if (parentMenuId == 0)
                {
                    menuBar.Items.Add(menuItem);
                    DataTable dtChild = this.gridd(int.Parse(menuItem.Value));
                    DynamicMenuControlPopulation(dtChild, int.Parse(menuItem.Value), menuItem);
                }
                else
                {

                    parentMenuItem.ChildItems.Add(menuItem);
                    DataTable dtChild = this.gridd(int.Parse(menuItem.Value));
                    DynamicMenuControlPopulation(dtChild, int.Parse(menuItem.Value), menuItem);

                }
            }
        }


        public DataTable Menudetails()
        {
            DataTable dt = new DataTable();
            try
            {

                Query = "select MENU_ID,MENU_NAME,MENU_URL,MENU_PID from RECON_MENU_INFORMATION where MENU_STATUS='E' and MENU_PID='0'  order by MENU_ID  ";
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                return dt;

            }
            catch (Exception ex)
            {

            }
            return dt;

        }

        public DataTable gridd(int parentMenuId)
        {
            DataTable dt = new DataTable();
            Query = "select MENU_ID,MENU_NAME,MENU_URL,MENU_PID from RECON_MENU_INFORMATION where MENU_PID='" + parentMenuId + "' and MENU_STATUS='E' ";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DAL.ReturnDataTable(Query, CommandType.Text, dt);
            return dt;
        }

        public void GenerateMenu(DataTable dt)
        {
            try
            {


                string Qry = string.Empty;
                Qry = "<ul class=\"navbar-nav bg-gradient-primary sidebar sidebar-dark accordion\" id=\"accordionSidebar\">";
                //Sidebar - Brand 
                Qry = Qry + "<a class=\"sidebar-brand d-flex align-items-center justify-content-center\" href=\"Home.aspx\"> <div class=\"sidebar-brand-icon rotate-n-15\"></div> <div class=\"sidebar-brand-text mx-3\">RECON</div></a>";
                //Divider
                Qry = Qry + "<hr class=\"sidebar-divider my-0\">";
                //Nav Item - Dashboard
                Qry = Qry + "<li class=\"nav-item active\"><a class=\"nav-link\" href=\"Home.aspx\"><i class=\"fas fa-fw fa-tachometer-alt\"></i><span>Dashboard</span></a></li>";

                //Divider 
                Qry = Qry + "<hr class=\"sidebar-divider\">";
                //Nav Item - Pages Collapse Menu
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow drMain in dt.Rows)
                    {
                        
                            Qry = Qry + "<li><a href=\"" + drMain["MENU_URL"] + "\" class=\"parent\"><span>" + drMain["MENU_NAME"] + "</span></a>";
                            DataRow[] drSubFilter1 = dt.Select("MENU_PID=" + drMain["MENU_ID"].ToString(), "MENU_ORDER ASC");
                            if (drSubFilter1 != null)
                            {
                                if (drSubFilter1.Length > 0)
                                {
                                    Qry = Qry + "<div><ul>";
                                    foreach (DataRow drSub1 in drSubFilter1)
                                    {
                                        DataRow[] drSubFilter2 = dt.Select("MENU_PID=" + drSub1["MENU_ID"].ToString(), "MENU_ORDER ASC");
                                        if (drSubFilter2 != null && drSubFilter2.Length > 0)




                                            Qry = Qry + " <li class=\"nav-item\">";
                                        Qry = Qry + " <a class=\"nav-link collapsed\" href=\"#\" data-toggle=\"collapse\" data-target=\"#collapseTwo\" aria-expanded=\"true\" aria-controls=\"collapseTwo\">";
                                        Qry = Qry + " <i class=\"fas fa-fw fa-cog\"></i>";
                                        Qry = Qry + "<span>" + drMain["MENU_NAME"] + "</span></a>";

                                        Qry = Qry + " <div id=\"collapseTwo\" class=\"collapse\" aria-labelledby=\"headingTwo\" data-parent=\"#accordionSidebar\">";
                                        Qry = Qry + " <div class=\"bg-white py-2 collapse-inner rounded\">";
                                        Qry = Qry + "  <h6 class=\"collapse-header\">" + drMain["MENU_NAME"] + "</h6>";
                                        Qry = Qry + "  <a class=\"collapse-item\" href=\"AllGenerators.aspx\">Generator List</a>";
                                        Qry = Qry + " <a class=\"collapse-item\" href=\"" + drSub1["MENU_URL"] + "\">" + drSub1["MENU_NAME"] + "</a></div></div></li>";

                                        // Divider

                                    }
                                    Qry = Qry + "<hr class=\"sidebar-divider d-none d-md-block\">";

                                }
                            }

                        

                    }
                    //Sidebar Toggler (Sidebar)
                    Qry = Qry + "<div class=\"text-center d-none d-md-inline\">";

                    Qry = Qry + "<div class=\"text-center d-none d-md-inline\">";
                    Qry = Qry + "<button class=\"rounded-circle border-0\" id=\"sidebarToggle\" type=\"button\"></button></div>";
                    Qry = Qry + "</ul>";

                }

            }
            catch (Exception ex)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
        }
    }
}