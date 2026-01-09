using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Security;
using System.Web.SessionState;
using System.Collections.Specialized;
using System.Threading.Tasks;
namespace Sample
{
    public class Global : System.Web.HttpApplication
    {

        protected void Application_Start(object sender, EventArgs e)
        {
           
            
            
        }
        protected void Application_AcquireRequestState(object sender, EventArgs e)
        {
            if (Request.Cookies["AuthToken"] != null)
            {
                var value = Request.Cookies["AuthToken"].Value;
            }
            SessionStateSection sessionStateSection = (SessionStateSection)ConfigurationManager.GetSection("system.web/sessionState");
            string _sessionIPAddress = string.Empty;
            string _encryptedString = string.Empty;
            //string _sessionBrowserInfo = string.Empty;
            if (HttpContext.Current.Session != null)
            {
                _encryptedString = Convert.ToString(Session["encryptedSession"]);
                byte[] _encodedAsBytes = System.Convert.FromBase64String(_encryptedString);
                string _decryptedString = System.Text.ASCIIEncoding.ASCII.GetString(_encodedAsBytes);

                char[] _separator = new char[] { '^' };
                if (_decryptedString != string.Empty && _decryptedString != "" && _decryptedString != null)
                {
                    string[] _splitStrings = _decryptedString.Split(_separator);
                    if (_splitStrings.Count() > 0)
                    {
                        //string UserId = _splitStrings[0];
                        //string Ticks = _splitStrings[1];
                        //string dummyGuid = _splitStrings[3];

                        if (_splitStrings[2].Count() > 0)
                        {
                            string[] _userBrowserInfo = _splitStrings[2].Split('~');
                            if (_userBrowserInfo.Count() > 0)
                            {
                                //_sessionBrowserInfo = _userBrowserInfo[0];
                                _sessionIPAddress = _userBrowserInfo[1];
                            }
                        }
                    }
                }

                string _currentUseripAddress;
                if (string.IsNullOrEmpty(Request.ServerVariables["HTTP_X_FORWARDED_FOR"]))
                {
                    _currentUseripAddress = Request.ServerVariables["REMOTE_ADDR"];
                }
                else
                {
                    _currentUseripAddress =
                    Request.ServerVariables["HTTP_X_FORWARDED_FOR"].Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
                }

                System.Net.IPAddress result;
                if (!System.Net.IPAddress.TryParse(_currentUseripAddress, out result))
                {
                    result = System.Net.IPAddress.None;
                }

                if (_sessionIPAddress != "" && _sessionIPAddress != string.Empty)
                {
                    //Same way we can validate browser info also...
                    //string _currentBrowserInfo = Request.Browser.Browser + Request.Browser.Version + Request.UserAgent;
                    if (_sessionIPAddress != _currentUseripAddress)
                    {
                        Session.RemoveAll();
                        Session.Clear();
                        Session.Abandon();
                        Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddSeconds(-30);
                        Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", ""));
                        Response.Redirect("Default.aspx");
                    }
                    else
                    {
                        //Valid User
                    }
                }
            }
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
        protected void Application_PreSendRequestHeaders(object sender, EventArgs e)
        {
            // Remove the "Server" HTTP Header from response
            HttpApplication app = sender as HttpApplication;
            if (null != app && null != app.Request && !app.Request.IsLocal &&
                null != app.Context && null != app.Context.Response)
            {
                //NameValueCollection headers = app.Context.Response.Headers;
                //if (null != headers)
                //{
                //    headers.Remove("Server");
                //    headers.Remove("X-Powered-By");
                //    headers.Remov e("Date");
                //}
                Response.Headers.Remove("Server");
                Response.Headers.Remove("X-AspNet-Version");
                //Response.Headers.Remove("Date");
                //Response.Headers.Remove("X-Powered-By");
            }
        }
    }
}