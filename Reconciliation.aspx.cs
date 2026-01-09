using Microsoft.VisualBasic.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Sample
{
    public partial class Reconciliation : System.Web.UI.Page
    {
        Sample.App_Class.BL_Task_Extract_Upload objTask = new Sample.App_Class.BL_Task_Extract_Upload();
        string Msg = string.Empty;
        string Qry = string.Empty;
        string script = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            //DataTable dt = new DataTable();
            //dt.Columns.Add("ID");
            //dt.Columns.Add("Name");

            //dt.Rows.Add(1, "John Doe");
            //dt.Rows.Add(2, "Jane Smith");
            //dt.Rows.Add(3, "Sam Johnson");

            //// Bind data to the GridView
            //grid.DataSource = dt;
            //grid.DataBind();

            if (IsPostBack && Request["__EVENTTARGET"] == "ConfirmAction")
            {
                // Perform your confirmed action here
                reconcilie();
            }


        }

        protected void btnReconcile_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlreconcile.SelectedValue == "0")
                {
                    script = $"Swal.fire({{ title: 'error!', text: 'Please select a valid option', icon: 'error', confirmButtonText: 'Got it!' }});";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "DynamicSweetAlert", script, true);
                    return;
                }
                else
                {

                    reconcilie();
                }

            }
            catch (Exception ex)
            {
                Session["ReconMsg"] = "Failure";
                objTask.Write("Exception in Reconciliation Page:-" + ex.Message + "...!");
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Home.aspx");
        }

       

        public void reconcilie()
        {

            objTask.Write("Reconciliation btnReconcile_Click Started");
            Msg = objTask.ReconcileClick("F2", ddlreconcile.SelectedItem.Text.ToString());
            objTask.Write("Reconciliation btnReconcile_Click End");
            if (Msg == "")
            {
               
                
                script = $"Swal.fire({{ title: 'success!', text: 'Reconciliation Process Completed Successfully', icon: 'success', confirmButtonText: 'Got it!' }});";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "DynamicSweetAlert", script, true);
            }
            else
            {


                script = $"Swal.fire({{ title: 'error!', text: 'Reconciliation Process is not Successfully Completed', icon: 'error', confirmButtonText: 'Got it!' }});";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "DynamicSweetAlert", script, true);
            }
        }
          


        public void alertt()
        {
            //Right cornor alert msg
            //string message = "Dynamic success message!";
            //string script = $"toastr.options = {{ 'closeButton': true, 'positionClass': 'toast-top-right', 'timeOut': '5000' }};" +
            //                $"toastr.success('{message}', 'Success');";
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "CustomToastr", script, true);
            //          < script src = "https://code.jquery.com/jquery-3.6.0.min.js" ></ script >
            //    < link href = "https://cdnjs.cloudflare.com/ajax/libs/toastr.js/latest/toastr.min.css" rel = "stylesheet" />
            //< script src = "https://cdnjs.cloudflare.com/ajax/libs/toastr.js/latest/toastr.min.js" ></ script > 


            string script = "$('#confirmationModal').modal('show');";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowModal", script, true);



            string aaa = "dsdsdfs";
            //Call Reconciliation Process
            //    string message = "This is a dynamic message!";
            //    string script = $"Swal.fire({{ title: 'Alert!', text: '{message}', icon: 'success', confirmButtonText: 'Got it!' }});";
            ////icon: Choose from success, error, warning, info, or question.
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "DynamicSweetAlert", script, true);
        }
    }
}