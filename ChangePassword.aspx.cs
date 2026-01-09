using AjaxControlToolkit.HTMLEditor.ToolbarButton;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using iTextSharp.text;
using Sample.App_Class;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OracleClient;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Sample
{
    public partial class ChangePassword : System.Web.UI.Page
    {
        string alertType, alertMessage;
        OracleDataReader reader;
        int MinLength, MaxLength;
        string RequireUppercase, RequireLowercase, RequireDigit, RequireSpecialChar, SpecialCharPattern;
        string salt, encryptpwd;
        forgetpwd forgetpwd = new forgetpwd();
        protected void Page_Load(object sender, EventArgs e)
        {


        }
        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            try
            {

                alertLiteral.Visible = true;
                if (txtCurrentPassword.Text == "")
                {
                    alertMessage = "Enter Current Password!";
                    alertType = "alert-danger";
                    alertLiteral.Text = $"<div class='alert {alertType}' role='alert'>{alertMessage}</div>";
                    return;
                }
                if (txtNewPassword.Text == "")
                {
                    alertMessage = "Enter New Password!";
                    alertType = "alert-danger";
                    alertLiteral.Text = $"<div class='alert {alertType}' role='alert'>{alertMessage}</div>";
                    return;
                }
                if (txtConfirmPassword.Text == "")
                {
                    alertMessage = "Enter Confirm Password!";
                    alertType = "alert-danger";
                    alertLiteral.Text = $"<div class='alert {alertType}' role='alert'>{alertMessage}</div>";
                    return;
                }
                if (txtConfirmPassword.Text != txtConfirmPassword.Text)
                {
                    alertMessage = "New and Confirm Password Not same!";
                    alertType = "alert-danger";
                    alertLiteral.Text = $"<div class='alert {alertType}' role='alert'>{alertMessage}</div>";
                    return;
                }
                if (ValidatePassword(txtConfirmPassword.Text))
                {
                    var result = PBKDF2Helper.HashPassword(txtConfirmPassword.Text);
                    encryptpwd = result.HashedPassword;
                    salt = result.Salt;
                    forgetpwd.Passwprdupdate(Session["UserId"].ToString(), salt, encryptpwd);
                    string message = "Password changed successfully! Please log in with your new password.";
                    string redirectUrl = "Default.aspx"; // Replace with your login page URL
                    string script = $@"
                             Swal.fire({{
                              title: 'Success!',
                          text: '{message}',
                           icon: 'success',
                              confirmButtonText: 'OK'
                         }}).then((result) => {{
                               if (result.isConfirmed) {{
                                   window.location.href = '{redirectUrl}';
                             }}
                             }});
                                ";
                    ClientScript.RegisterStartupScript(this.GetType(), "SweetAlertRedirect", script, true);

                }
                else
                {
                 
                    alertMessage = "Password does not meet the required policy.";
                    alertType = "alert-danger";
                    alertLiteral.Text = $"<div class='alert {alertType}' role='alert'>{alertMessage}</div>";
                    return;
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.ToString();
                alertType = "alert-danger";
                alertLiteral.Text = $"<div class='alert {alertType}' role='alert'>{alertMessage}</div>";
                return;

            }

        }

        public DataTable GetPasswordPolicy()
        {
            string query;  // Replace with your connection string.
            PasswordPolicy policy = null;
            DataTable dt=new DataTable();
            query = "SELECT MinLength,MaxLength, ContainsUppercase, ContainsLowercase, ContainsNumber,ContainsSpecialCharacter FROM PasswordPolicies ";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DAL.ReturnDataTable(query, CommandType.Text, dt);       
            return dt;
        }

     

        public bool ValidatePassword(string password)
        {
            // Retrieve password policy from the database
            DataTable policy = GetPasswordPolicy();
            if (policy.Rows.Count > 0)
            {

                MinLength = Convert.ToInt32(policy.Rows[0]["MinLength"].ToString());
                MaxLength = Convert.ToInt32(policy.Rows[0]["MaxLength"].ToString());
                RequireUppercase = policy.Rows[0]["ContainsUppercase"].ToString();
                RequireLowercase = policy.Rows[0]["ContainsLowercase"].ToString();
                RequireDigit = policy.Rows[0]["ContainsNumber"].ToString();
                RequireSpecialChar = policy.Rows[0]["ContainsSpecialCharacter"].ToString();
                // Check password length
                if (password.Length < MinLength || password.Length > MaxLength)
                {
                    alertMessage = $"Password must be between {MinLength} and {MaxLength} characters.";
                    alertType = "alert-warning";
                    alertLiteral.Text = $"<div class='alert {alertType}' role='alert'>{alertMessage}</div>";
                    return false;
                }

                // Check for uppercase letter requirement
                if (RequireUppercase == "1" && !Regex.IsMatch(password, @"[A-Z]"))
                {
                    alertMessage = $"Password must contain at least one uppercase letter..";
                    alertType = "alert-warning";
                    alertLiteral.Text = $"<div class='alert {alertType}' role='alert'>{alertMessage}</div>";
                    return false;

                }

                // Check for lowercase letter requirement
                if (RequireLowercase == "1" && !Regex.IsMatch(password, @"[a-z]"))
                {
                    alertMessage = $"Password must contain at least one lowercase letter.";
                    alertType = "alert-warning";
                    alertLiteral.Text = $"<div class='alert {alertType}' role='alert'>{alertMessage}</div>";
                    return false;


                }

                // Check for digit requirement
                if (RequireDigit == "1" && !Regex.IsMatch(password, @"[0-9]"))
                {
                    alertMessage = $"Password must contain at least one digit.";
                    alertType = "alert-warning";
                    alertLiteral.Text = $"<div class='alert {alertType}' role='alert'>{alertMessage}</div>";
                    return false;


                }
                SpecialCharPattern = "!@#$%^&*";
                // Check for special character requirement
                if (RequireSpecialChar == "1" && !Regex.IsMatch(password, $"[{Regex.Escape(SpecialCharPattern)}]"))
                {
                    alertMessage = $"Password must contain at least one special character.{SpecialCharPattern}";
                    alertType = "alert-warning";
                    alertLiteral.Text = $"<div class='alert {alertType}' role='alert'>{alertMessage}</div>";
                    return false;
                }
            }
            else
            {
                alertMessage = $"Password policy not configured.";
                alertType = "alert-warning";
                alertLiteral.Text = $"<div class='alert {alertType}' role='alert'>{alertMessage}</div>";
                return false;
            }

            // If all checks pass, the password is valid
            return true;
        }



    }
}