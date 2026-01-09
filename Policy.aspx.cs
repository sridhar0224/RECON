using Org.BouncyCastle.Utilities.Collections;
using Sample.App_Class;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OracleClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Sample
{
    public partial class Policy : System.Web.UI.Page
    {

        PasswordPolicy PasswordPolicydet = new PasswordPolicy();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        
        }
        protected void gvPasswordPolicies_RowEditing(object sender, GridViewEditEventArgs e)
        {
            
            gvPasswordPolicies.EditIndex = e.NewEditIndex;
            BindGrid(); 
        }


        protected void gvPasswordPolicies_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow row = gvPasswordPolicies.Rows[e.RowIndex];
            // Get the values from the Edit mode row controls
            int policyId = Convert.ToInt32(gvPasswordPolicies.DataKeys[e.RowIndex].Value);
            string minLength = ((TextBox)gvPasswordPolicies.Rows[e.RowIndex].FindControl("txtMinLength")).Text;
            string maxLength = ((TextBox)gvPasswordPolicies.Rows[e.RowIndex].FindControl("txtMaxLength")).Text;
            string PWD_EXPIRY_DAYS = ((TextBox)gvPasswordPolicies.Rows[e.RowIndex].FindControl("lblPWDEXPIRYDAYS")).Text;
            string activeStatus = ((DropDownList)gvPasswordPolicies.Rows[e.RowIndex].FindControl("ddlStatus")).SelectedValue;
            string Uppercase = ((DropDownList)gvPasswordPolicies.Rows[e.RowIndex].FindControl("ddlContainsUppercase")).SelectedValue;
            string Lowercase = ((DropDownList)gvPasswordPolicies.Rows[e.RowIndex].FindControl("ddlContainsLowercase")).SelectedValue;
            string PNumber = ((DropDownList)gvPasswordPolicies.Rows[e.RowIndex].FindControl("ddlContainsNumber")).SelectedValue;
            string SpecialCharacter = ((DropDownList)gvPasswordPolicies.Rows[e.RowIndex].FindControl("ddlContainsSpecialCharacter")).SelectedValue;


            
            PasswordPolicydet.Passwprdpolicyupdate(policyId, minLength, maxLength, activeStatus, Uppercase, Lowercase, PNumber, SpecialCharacter, PWD_EXPIRY_DAYS);
            

            gvPasswordPolicies.EditIndex = -1;  
            BindGrid();  
        }

        

        protected void gvPasswordPolicies_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            
            gvPasswordPolicies.EditIndex = -1;
            BindGrid(); 
        }

        protected void gvPasswordPolicies_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            //int policyId = Convert.ToInt32(gvPasswordPolicies.DataKeys[e.RowIndex].Value);

            //// Delete the record from the database
            //using (OracleConnection conn = new OracleConnection("Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME=orcl)));User ID=SRIRECON;Password=SRIRECON;"))
            //{
            //    conn.Open();
            //    OracleCommand cmd = new OracleCommand("DELETE FROM PasswordPolicies WHERE PolicyId = :PolicyId", conn);
            //    cmd.Parameters.Add(new OracleParameter(":PolicyId", policyId));
            //    cmd.ExecuteNonQuery();
            //}

            BindGrid();  // Rebind the grid to reflect changes
        }

        private void BindGrid()
        {
                DataTable dt = new DataTable();
                gvPasswordPolicies.DataSource = dt= PasswordPolicydet.Passwprdpolicydetails();
                gvPasswordPolicies.DataBind();
            
        }

    }

}