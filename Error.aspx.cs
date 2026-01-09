using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Sample
{
    public partial class Error : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string errorCode = Request.QueryString["code"];
            string errorMessage = "An unexpected error occurred.";
            string errorDetails = "Please try again later.";

            if (!string.IsNullOrEmpty(errorCode))
            {
                switch (errorCode)
                {
                    case "404":
                        errorMessage = "Page Not Found";
                        errorDetails = "The page you are looking for might have been removed, had its name changed, or is temporarily unavailable.";
                        break;
                    case "500":
                        errorMessage = "Internal Server Error";
                        errorDetails = "We are currently experiencing technical difficulties. Please try again later.";
                        break;
                    default:
                        errorMessage = "An unexpected error occurred.";
                        errorDetails = "Please contact support.";
                        break;
                }
            }

            ViewState["ErrorMessage"] = errorMessage;
            ViewState["ErrorDetails"] = errorDetails;
            ViewState["ErrorType"] = $"Error {errorCode}";
        
    }
    }
}