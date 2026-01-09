using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Sample.App_Class;
using System.Data.OracleClient;
using AjaxControlToolkit.HTMLEditor.ToolbarButton;
using Microsoft.VisualBasic.Logging;


namespace Sample
{
    public partial class Default : System.Web.UI.Page
    {
        private string beforeLoginLog = "";
        string alertType, alertMessage;
        string Query;
        OracleDAL OraDAL;
        OracleDataReader OraDr;
        
        EncryptDecrypt.EncryptDecrypt ed = new EncryptDecrypt.EncryptDecrypt();
        User userdet= new User();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Page.Request.Cookies["ASP.NET_SessionId"] != null)
                {
                    //=====================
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
                    //=======================
                    userdet.ExpireAllCookies();
                    Session.Clear();
                    Session.RemoveAll();
                    Session.Abandon();
                    Response.Cookies["ASP.NET_SessionId"].Secure = true;
                    Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddYears(-30);
                    Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", ""));
                    // BindFin(ddlFinancial);
                }
                Session["FinId"] = "F2";
                Session["General_DB"] = "1";
                Session["PFinId"] = "";
                Session["FinName"] = "DB";
                Session["UserId"] = "122"; 
                Session["USER_TYPE"] = "S";
                Session["UserGroup"] = "122";
                beforeLoginLog = Request.PhysicalApplicationPath + "Activity\\" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy^") + "Login.txt";
                //VerifyPasswordExample();
            }
        }
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            alertLiteral.Visible = true;
            //alert-danger, alert-warning, alert-info
            DataTable dt = new DataTable();
            DataTable dtSalt = new DataTable();
            if (txtusername.Text == "" || txtpassword.Text == "")
            {
                alertMessage = "Enter Username or Password!";
                alertType = "alert-warning";
                alertLiteral.Text = $"<div class='alert {alertType}' role='alert'>{alertMessage}</div>";
                return;
            }
            userdet.AuditTrail("F2", "112", "112", "Default Login Page", "FIRST LOGIN");
            dtSalt = userdet.checkuser(txtusername.Text.ToUpper());
            if (dtSalt.Rows.Count > 0)
            {
                if (dtSalt.Rows[0]["PWD_RESET_FLAG"].ToString()=="Y")
                {
                    if (dtSalt.Rows[0]["PWD_KEY"].ToString() == txtpassword.Text)
                    {
                        Session["UserId"] = "122";
                        Response.Redirect("ChangePassword.aspx", false);
                    }
                    else
                    {
                        alertMessage = "Invalid Username or Verification code!";
                        alertType = "alert-danger";
                        alertLiteral.Text = $"<div class='alert {alertType}' role='alert'>{alertMessage}</div>";
                    }
                }
                else
                {
                    bool isPasswordCorrect = PBKDF2Helper.VerifyPassword(txtpassword.Text, dtSalt.Rows[0]["USER_PWD"].ToString(), dtSalt.Rows[0]["SALT_VALUE"].ToString());

                    if (isPasswordCorrect == true)
                    {

                        sessiondetails(txtusername.Text.ToUpper());
                        Response.Redirect("Home.aspx", false);


                    }
                    else
                    {
                        alertMessage = "Invalid Username or Password!";
                        alertType = "alert-danger";
                        alertLiteral.Text = $"<div class='alert {alertType}' role='alert'>{alertMessage}</div>";
                    }

                }
            }
            else
            {
                alertMessage = "Invalid Username or Password!";
                alertType = "alert-danger";
                alertLiteral.Text = $"<div class='alert {alertType}' role='alert'>{alertMessage}</div>";
            }
        }

        public void sessiondetails(string username)
        {
            string _browserInfo = Request.Browser.Browser
                        + Request.Browser.Version
                        + Request.UserAgent + "~"
                        + Request.ServerVariables["REMOTE_ADDR"];

            string _sessionValue = Convert.ToString(Session["UserId"]) + "^"
                                    + DateTime.Now.Ticks + "^"
                                    + _browserInfo + "^"
                                    + System.Guid.NewGuid();
            string guid1 = Guid.NewGuid().ToString();

            byte[] _encodeAsBytes = System.Text.ASCIIEncoding.ASCII.GetBytes(_sessionValue);
            string _encryptedString = System.Convert.ToBase64String(_encodeAsBytes);
            Session["encryptedSession"] = _encryptedString;

            //=========================

            Session["LoggedIn"] = username;
            Session["UserName"] = username;
            string guid = Guid.NewGuid().ToString();
            Session["AuthToken"] = guid;
            // now create a new cookie with this guid value  
            Response.Cookies.Add(new HttpCookie("AuthToken", guid));
        }
        

       
    }
}