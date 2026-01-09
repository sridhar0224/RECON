using Sample.App_Class;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DocumentFormat.OpenXml.Math;

namespace Sample
{
    public partial class ForgetPassword : System.Web.UI.Page
    {
        string alertType, alertMessage;
        User userdet = new User();
        forgetpwd forgetpwd = new forgetpwd();
        DataTable dtSalt = new DataTable();
        string script = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnsendlink_Click(object sender, EventArgs e)
        {
            try
            {
                alertLiteral.Visible = true;
                if (txtusername.Text == "")
                {
                    alertMessage = "Enter Username!";
                    alertType = "alert-danger";
                    alertLiteral.Text = $"<div class='alert {alertType}' role='alert'>{alertMessage}</div>";
                    return;
                }
                dtSalt = userdet.checkuser(txtusername.Text.ToUpper());
                if (dtSalt.Rows.Count > 0)
                {
                   
                    string email = MaskEmail(dtSalt.Rows[0]["USER_MAILID"].ToString());
                    Random random = new Random();
                    string randomNumber = random.Next(100000, 999999).ToString() + random.Next(100000, 999999).ToString();
                    forgetpwd.Passwprdresetupdate(dtSalt.Rows[0]["USER_ID"].ToString(), dtSalt.Rows[0]["USER_NAME"].ToString(), randomNumber);
                    //SendMail_Click(randomNumber);
                    alertMessage = "Verification code sent to your email. Email Id : "+ email;
                    alertType = "alert-success";
                    alertLiteral.Text = $"<div class='alert {alertType}' role='alert'>{alertMessage}</div>";
                    txtusername.Text = "";
                    return;
                }
                else
                {
                    alertMessage = "Invalid Username!";
                    alertType = "alert-danger";
                    alertLiteral.Text = $"<div class='alert {alertType}' role='alert'>{alertMessage}</div>";
                    return;
                }
            }
            catch(Exception ex)
            {
            }
        }


        public string MaskEmail(string email)
        {
            if (string.IsNullOrEmpty(email) || !email.Contains("@"))
                return email; // Return as is if it's not a valid email

            var parts = email.Split('@');
            string username = parts[0];
            string domain = parts[1];

            // Mask username (show first 3 characters)
            string maskedUsername = username.Length > 3 ? username.Substring(0, 3) + new string('*', username.Length - 3) : new string('*', username.Length);

            // Mask domain (show first 3 characters of domain part before ".")
            var domainParts = domain.Split('.');
            string maskedDomain = domainParts[0].Length > 3 ? domainParts[0].Substring(0, 3) + new string('*', domainParts[0].Length - 3) : new string('*', domainParts[0].Length);

            // Reassemble the email
            return $"{maskedUsername}@{maskedDomain}.{domainParts[1]}";
        }
        public void SendMail_Click(string ramnumber)
        {

            string body = string.Empty;
            string attach = string.Empty;

            String[] TOCC = { "sridhar@cashlinkglobal.com" };             
            using (SmtpClient smtpClient = new SmtpClient())
            {
                var basicCredential = new NetworkCredential("arulmartin@cashlinkglobal.com", "Feb@122018");
                using (MailMessage message = new MailMessage())
                {
                    body = createEmailBody(ramnumber, "CGS");
                    MailAddress fromAddress = new MailAddress("arulmartin@cashlinkglobal.com");
                    smtpClient.Host = "mail.cashlinkglobal.com";
                    smtpClient.Port = 587;
                    smtpClient.UseDefaultCredentials = false;
                    smtpClient.Credentials = basicCredential;
                    smtpClient.EnableSsl = true;
                    message.From = fromAddress;
                    message.Subject = "Settlement Report";
                    message.Body = body;
                    message.IsBodyHtml = true;
                 
                    
                    string[] ToMuliId = TOCC;
                    foreach (string ToEMailId in ToMuliId)
                    {
                        message.To.Add(new MailAddress(ToEMailId.Trim()));
                    }
                    smtpClient.Timeout = 100000;
                    try
                    {
                        smtpClient.Send(message);
                    }
                    catch (Exception ex)
                    {
            
                    }
                }
            }

        }

        private string createEmailBody(string mbody, string Bankname)
        {

            string body = mbody;
            using (StreamReader reader = new StreamReader(Server.MapPath("EmailBody.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{UserName}", Bankname); //replacing the required things 
            body = body.Replace("{message}", mbody);
            return body;

        }
    }
}