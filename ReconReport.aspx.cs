using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

using static Sample.ReconReport;
using System.Data.SqlClient;
using System.Data;
using Excel;
using System.IO;
using iTextSharp.text.pdf;
using System.Text;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Globalization;
using System.Threading;
using System.Text.RegularExpressions;
using ClosedXML.Excel;
using Sample.App_Class;
using System.Runtime.Remoting;

namespace Sample
{
    public partial class ReconReport : System.Web.UI.Page
    {
        Report objRpt = new Report();
        string PageName = "Reports Page";
        string msg = string.Empty;
        string valcount = string.Empty;
        string Err = string.Empty;
        string frmdate = string.Empty;
        string todate = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                
                if (!IsPostBack)
                {
                    //Session["FinId"] = "F2";
                    //Session["General_DB"] = "1";
                    //Session["PFinId"] = "";
                    //Session["FinName"] = "DB";
                    //Session["UserId"] = "122"; ;
                    //Session["USER_TYPE"] = "S"; 
                    //BindTransactionPresence();

                    FetchLoadPageDetails();
                   

                }

            }
            catch (Exception ex)
            {
              
            }
        }

        private void BindTransactionPresence()
        {
            DataTable dt = GetDummyTransactionPresence();

            GridViewEntities.DataKeyNames = new[] { "ENTITY_ID" };
            GridViewEntities.DataSource = dt;
            GridViewEntities.DataBind();
        }

        private DataTable GetDummyTransactionPresence()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("ENTITY_ID", typeof(int));
            dt.Columns.Add("ENTITY_NAME", typeof(string));
            dt.Columns.Add("PRESENCE_STATUS", typeof(string)); // N / P / A

            // Dummy rows
            dt.Rows.Add(1, "Switch", "N");
            dt.Rows.Add(2, "Host", "N");
            dt.Rows.Add(3, "CBS", "N");
            dt.Rows.Add(4, "Network", "N");
            dt.Rows.Add(5, "Gateway", "N");
            return dt;
        }
        protected void gvTxnPresentAbsent_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow || e.Row.RowType == DataControlRowType.Header)
                e.Row.Cells[0].Style.Add("display", "none");

        }

        protected void gvResponseCode_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow || e.Row.RowType == DataControlRowType.Header)
                e.Row.Cells[0].Style.Add("display", "none");
        }

       

      
       
        private void FetchLoadPageDetails()
        {

            
            if (Request.QueryString["id"] != null)
            {
                
                objRpt.BindReportList(Request.QueryString["id"].ToString(), ddlReportFilter, PageName);
                objRpt.BindTransactionType(ddlTxnType, Session["FinId"].ToString(), PageName);
                objRpt.BindNetwork(ddlNetworkName, Session["FinId"].ToString(), PageName);
                objRpt.BindTransactionNature(ddlTxnNature, Session["FinId"].ToString(), PageName);              
                objRpt.BindDeviceType(ddlDeviceType, Session["FinId"].ToString(), PageName);
                objRpt.BindFileType(ddlFileType, Session["FinId"].ToString(), PageName);
                objRpt.BindEntity(ddlBaseentity, Session["FinId"].ToString(), PageName);
                //objRpt.BindBranch(chkBranch, Session["FinId"].ToString(), PageName);
                // objRpt.BindTerminalId(chkTerminalId, Session["FinId"].ToString(), PageName);
                //objRpt.BindMerchantName(chkMerchantId, Session["FinId"].ToString(), PageName);
                //objRpt.BindPosId(chkPosId, Session["FinId"].ToString(), PageName);

                GridViewEntities.DataSource = objRpt.BindEntityMergedNetwork(Session["FinId"].ToString(), PageName);
                GridViewEntities.DataBind();
              

            }

        }



        //public void DisableFilter()
        //{
        //    txtStartSettlementDate.Enabled = false;
        //    txtEndSettlementDate.Enabled = false;
        //    txtStartTransactionDate.Enabled = false;
        //    txtEndTransactionDate.Enabled = false;
        //    txtTxnStartTime.Enabled = false;
        //    txtTxnEndTime.Enabled = false;
        //    gvTxnTextFiled.Enabled = false;
        //    ddlNetworkName.Enabled = false;
        //    ddlTxnType.Enabled = false;
        //    ddlTxnNature.Enabled = false;
        //    ddlReconType.Enabled = false;
        //    ddlDeviceType.Enabled = false;
        //    ddlFileType.Enabled = false;
        //    chkTerminalId.Enabled = false;
        //    chkBranch.Enabled = false;
        //    chkMerchantId.Enabled = false;
        //    chkPosId.Enabled = false;
        //    ddlCurrencyCode.Enabled = false;
        //    ddlDisputeStatus.Enabled = false;
        //    ddlBaseentity.Enabled = false;
        //    GridViewEntities.Enabled = false;
        //    gvResponseCode.Enabled = false;
        //    ddlReasonType.Enabled = false;
        //    ddlcardtype.Enabled = false;
        //    ddlreportgroup.Enabled = false;
        //    ddlDomInt.Enabled = false;
        //    ddlBin.Enabled = false;
        //    ddlAgent.Enabled = false;
        //    DdlAtmtype.Enabled = false;
        //    btnClearInt.Enabled = false;
        //    ddlissbank.Enabled = false;
        //    ddlacqbank.Enabled = false;
        //    //Clear Text Filter//
        //    foreach (GridViewRow row in gvTxnTextFiled.Rows)
        //    {
        //        ((TextBox)row.FindControl("txtFieldValue")).Text = string.Empty;
        //        ((TextBox)row.FindControl("txtFieldValue")).Text = "";
        //    }
        //}


        public bool Assigning_Parameters()
        {
            int cnt = 0;
            bool isTxnDateEmpty;
            if (ddlReportFilter.SelectedValue != "")
            {
                switch (ddlReportFilter.SelectedValue)
                {
                    case "5":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                             cnt = 0;

                            for (int i = 0; i < GridViewEntities.Rows.Count; i++)
                            {
                                GridViewRow gvTxnPresentAbs = GridViewEntities.Rows[i];

                                HiddenField hfPresenceStatus =
                                    (HiddenField)gvTxnPresentAbs.FindControl("hfPresenceStatus");

                                // safety check
                                if (hfPresenceStatus == null)
                                    continue;

                                string status = hfPresenceStatus.Value; // N / P / A

                                // same logic as before:
                                // count rows where nothing meaningful selected
                                if (status == "N" || string.IsNullOrEmpty(status))
                                {
                                    cnt++;
                                }
                            }

                            // ❌ No entity selected
                            if (cnt == GridViewEntities.Rows.Count)
                            {
                                ScriptManager.RegisterStartupScript(
                                    this,
                                    GetType(),
                                    "Information",
                                    "showAlert('Please select Transaction Date and Transaction Present / Absent filter.');",
                                    true
                                );
                                return false;
                            }
                            // ❌ Only one-side selection (business rule)
                            else if (cnt > 2)
                            {
                                ScriptManager.RegisterStartupScript(
                                    this,
                                    GetType(),
                                    "Information",
                                    "alert('Please select at least two-way matched entities from Transaction Present / Absent.');",
                                    true
                                );
                                return false;
                            }
                        }
                        else
                        {
                             cnt = 0;

                            for (int i = 0; i < GridViewEntities.Rows.Count; i++)
                            {
                                GridViewRow row = GridViewEntities.Rows[i];

                                HiddenField hfPresenceStatus =
                                    (HiddenField)row.FindControl("hfPresenceStatus");

                                if (hfPresenceStatus == null)
                                    continue;

                                string status = hfPresenceStatus.Value; // N / P / A

                                // Same logic as old dropdown:
                                // "0" OR "A"  → now  "N" OR "A"
                                if (status == "N" || status == "A")
                                {
                                    cnt++;
                                }
                            }

                            /* ========= VALIDATIONS ========= */

                            if (cnt == GridViewEntities.Rows.Count)
                            {
                                ScriptManager.RegisterStartupScript(
                                    this,
                                    GetType(),
                                    "Information",
                                    "alert('Please Select Transaction Present / Absent Filter.');",
                                    true
                                );
                                return false;
                            }
                            else if (cnt > 4)
                            {
                                ScriptManager.RegisterStartupScript(
                                    this,
                                    GetType(),
                                    "Information",
                                    "alert('Transaction Present / Absent you have chosen should not be more or less than Two Entity');",
                                    true
                                );
                                return false;
                            }

                        }
                        break;
                    case "6":
                        isTxnDateEmpty = string.IsNullOrWhiteSpace(txtStartTransactionDate.Text) && string.IsNullOrWhiteSpace(txtEndTransactionDate.Text);

                        for (int i = 0; i < GridViewEntities.Rows.Count; i++)
                        {
                            
                            GridViewRow row = GridViewEntities.Rows[i];

                            HiddenField hfPresenceStatus =
                                (HiddenField)row.FindControl("hfPresenceStatus");

                            if (hfPresenceStatus == null)
                                continue;

                            string status = hfPresenceStatus.Value; // N / P / A

                            // Old condition:
                            // ddl.SelectedValue == "0" && ddl.SelectedValue != "A"
                            // New equivalent:
                            if (status == "N")
                            {
                                cnt++;
                            }
                        }

                        /* ==========================
                           VALIDATIONS
                        ========================== */

                        if (isTxnDateEmpty)
                        {
                            if (cnt == GridViewEntities.Rows.Count)
                            {
                                ScriptManager.RegisterStartupScript(
                                    this,
                                    GetType(),
                                    "Information",
                                    "alert('Please Select the Transaction Date, Transaction Present / Absent Filter.');",
                                    true
                                );
                                return false;
                            }
                            else if (cnt > 4)
                            {
                                ScriptManager.RegisterStartupScript(
                                    this,
                                    GetType(),
                                    "Information",
                                    "alert('Please Select the Transaction Date, Please Select Three way matched Entities From Transaction Present / Absent');",
                                    true
                                );
                                return false;
                            }
                        }
                        else
                        {
                            if (cnt == GridViewEntities.Rows.Count)
                            {
                                ScriptManager.RegisterStartupScript(
                                    this,
                                    GetType(),
                                    "Information",
                                    "alert('Please Select Transaction Present / Absent Filter.');",
                                    true
                                );
                                return false;
                            }
                            else if (cnt >= 5)
                            {
                                ScriptManager.RegisterStartupScript(
                                    this,
                                    GetType(),
                                    "Information",
                                    "alert('Transaction Present / Absent you have chosen should not be more or less than Two Entity');",
                                    true
                                );
                                return false;
                            }
                        }

                        break;

                    case "7":

                         isTxnDateEmpty =string.IsNullOrWhiteSpace(txtStartTransactionDate.Text) && string.IsNullOrWhiteSpace(txtEndTransactionDate.Text);

                         cnt = 0;

                        for (int i = 0; i < GridViewEntities.Rows.Count; i++)
                        {
                            GridViewRow row = GridViewEntities.Rows[i];

                            HiddenField hfPresenceStatus =
                                (HiddenField)row.FindControl("hfPresenceStatus");

                            if (hfPresenceStatus == null)
                                continue;

                            string status = hfPresenceStatus.Value; // N / P / A

                            // Old condition:
                            // ddl.SelectedValue != "0" && ddl.SelectedValue == "P"
                            // New equivalent:
                            if (status == "P")
                            {
                                cnt++;
                            }
                        }

                        /* ==========================
                           VALIDATIONS
                        ========================== */

                        if (isTxnDateEmpty)
                        {
                            if (cnt < 4)
                            {
                                ScriptManager.RegisterStartupScript(
                                    this,
                                    GetType(),
                                    "Information",
                                    "alert('Please Select the Transaction Date, Please Select All the Entities From Transaction Present / Absent');",
                                    true
                                );
                                return false;
                            }
                        }
                        else
                        {
                            if (cnt < 4)
                            {
                                ScriptManager.RegisterStartupScript(
                                    this,
                                    GetType(),
                                    "Information",
                                    "alert('Transaction Present / Absent you have chosen should not be less than Four Entity');",
                                    true
                                );
                                return false;
                            }
                        }

                        break;
                    case "8":
                         isTxnDateEmpty =string.IsNullOrWhiteSpace(txtStartTransactionDate.Text) && string.IsNullOrWhiteSpace(txtEndTransactionDate.Text);

                         cnt = 0;     // NONE count
                        int abscnt = 0;  // ABSENT count

                        for (int i = 0; i < GridViewEntities.Rows.Count; i++)
                        {
                            GridViewRow row = GridViewEntities.Rows[i];

                            HiddenField hfPresenceStatus =
                                (HiddenField)row.FindControl("hfPresenceStatus");

                            if (hfPresenceStatus == null)
                                continue;

                            string status = hfPresenceStatus.Value; // N / P / A

                            // Old: SelectedValue == "0"
                            if (status == "N")
                            {
                                cnt++;
                            }

                            // Old: SelectedValue == "A"
                            if (status == "A")
                            {
                                abscnt++;
                            }
                        }

                        /* ==========================
                           VALIDATIONS
                        ========================== */

                        if (isTxnDateEmpty)
                        {
                            if (abscnt > 1 && cnt < 3)
                            {
                                ScriptManager.RegisterStartupScript(
                                    this,
                                    GetType(),
                                    "Information",
                                    "alert('Please Select the Transaction Date, Please Select one Absent case and Three Present Case Entities For Un-Reconcilation');",
                                    true
                                );
                                return false;
                            }

                            if (cnt == GridViewEntities.Rows.Count)
                            {
                                ScriptManager.RegisterStartupScript(
                                    this,
                                    GetType(),
                                    "Information",
                                    "alert('Please Select the Transaction Date, Transaction Present / Absent Filter.');",
                                    true
                                );
                                return false;
                            }
                        }
                        else
                        {
                            if (abscnt > 1 && cnt < 3)
                            {
                                ScriptManager.RegisterStartupScript(
                                    this,
                                    GetType(),
                                    "Information",
                                    "alert('Please Select the Transaction Date, Please Select one Absent case and Three Present Case Entities For Un-Reconcilation');",
                                    true
                                );
                                return false;
                            }

                            if (cnt == GridViewEntities.Rows.Count)
                            {
                                ScriptManager.RegisterStartupScript(
                                    this,
                                    GetType(),
                                    "Information",
                                    "alert('Please Select Transaction Present / Absent Filter.');",
                                    true
                                );
                                return false;
                            }
                            else if (cnt > 3)
                            {
                                ScriptManager.RegisterStartupScript(
                                    this,
                                    GetType(),
                                    "Information",
                                    "alert('Transaction Absent you have chosen should not be more than One Entity');",
                                    true
                                );
                                return false;
                            }
                        }

                        break;
                    case "9":
                         isTxnDateEmpty =     string.IsNullOrWhiteSpace(txtStartTransactionDate.Text) && string.IsNullOrWhiteSpace(txtEndTransactionDate.Text);

                         cnt = 0;     // NONE count (old "0")
                         abscnt = 0;  // ABSENT count

                        for (int i = 0; i < GridViewEntities.Rows.Count; i++)
                        {
                            GridViewRow row = GridViewEntities.Rows[i];

                            HiddenField hfPresenceStatus =
                                (HiddenField)row.FindControl("hfPresenceStatus");

                            if (hfPresenceStatus == null)
                                continue;

                            string status = hfPresenceStatus.Value; // N / P / A

                            if (status == "N")
                                cnt++;

                            if (status == "A")
                                abscnt++;
                        }

                        /* ==========================
                           VALIDATION
                        ========================== */

                        if (isTxnDateEmpty)
                        {
                            if (abscnt > 1 && cnt != 2)
                            {
                                ScriptManager.RegisterStartupScript(
                                    this, GetType(), "Information",
                                    "alert('Please Select the Transaction Date, Please Select one Absent case and Two Present Case Entities For Un-Reconcilation');",
                                    true);
                                return false;
                            }

                            if (cnt == GridViewEntities.Rows.Count)
                            {
                                ScriptManager.RegisterStartupScript(
                                    this, GetType(), "Information",
                                    "alert('Please Select the Transaction Date, Transaction Present / Absent Filter.');",
                                    true);
                                return false;
                            }
                        }
                        else
                        {
                            if (abscnt > 1 && cnt != 2)
                            {
                                ScriptManager.RegisterStartupScript(
                                    this, GetType(), "Information",
                                    "alert('Please Select the Transaction Date, Please Select one Absent case and Three Present Case Entities For Un-Reconcilation');",
                                    true);
                                return false;
                            }

                            if (cnt == GridViewEntities.Rows.Count)
                            {
                                ScriptManager.RegisterStartupScript(
                                    this, GetType(), "Information",
                                    "alert('Please Select Transaction Present / Absent Filter.');",
                                    true);
                                return false;
                            }
                        }

                        break;
                    case "10":
                         isTxnDateEmpty = string.IsNullOrWhiteSpace(txtStartTransactionDate.Text) && string.IsNullOrWhiteSpace(txtEndTransactionDate.Text);

                         cnt = 0;     // NONE (old "0")
                         abscnt = 0;  // ABSENT ("A")

                        for (int i = 0; i < GridViewEntities.Rows.Count; i++)
                        {
                            GridViewRow row = GridViewEntities.Rows[i];

                            HiddenField hfPresenceStatus =
                                (HiddenField)row.FindControl("hfPresenceStatus");

                            if (hfPresenceStatus == null)
                                continue;

                            string status = hfPresenceStatus.Value; // N / P / A

                            if (status == "N")
                                cnt++;

                            if (status == "A")
                                abscnt++;
                        }

                        /* ==========================
                           VALIDATION
                        ========================== */

                        if (isTxnDateEmpty)
                        {
                            if (abscnt > 1 && cnt != 1)
                            {
                                ScriptManager.RegisterStartupScript(
                                    this, GetType(), "Information",
                                    "alert('Please Select the Transaction Date, Please Select One Absent case and One Present Case Entities For Un-Reconcilation');",
                                    true);
                                return false;
                            }

                            if (cnt == GridViewEntities.Rows.Count)
                            {
                                ScriptManager.RegisterStartupScript(
                                    this, GetType(), "Information",
                                    "alert('Please Select the Transaction Date, Transaction Present / Absent Filter.');",
                                    true);
                                return false;
                            }
                        }
                        else
                        {
                            if (abscnt > 1 && cnt != 1)
                            {
                                ScriptManager.RegisterStartupScript(
                                    this, GetType(), "Information",
                                    "alert('Please Select the Transaction Date, Please Select One Absent case and One Present Case Entities For Un-Reconcilation');",
                                    true);
                                return false;
                            }

                            if (cnt == GridViewEntities.Rows.Count)
                            {
                                ScriptManager.RegisterStartupScript(
                                    this, GetType(), "Information",
                                    "alert('Please Select Transaction Present / Absent Filter.');",
                                    true);
                                return false;
                            }
                        }

                        break;
                    case "12":
                         isTxnDateEmpty =     string.IsNullOrWhiteSpace(txtStartTransactionDate.Text) &&     string.IsNullOrWhiteSpace(txtEndTransactionDate.Text);

                         cnt = 0; // NONE count (old "0")

                        for (int i = 0; i < GridViewEntities.Rows.Count; i++)
                        {
                            GridViewRow row = GridViewEntities.Rows[i];

                            HiddenField hfPresenceStatus =
                                (HiddenField)row.FindControl("hfPresenceStatus");

                            if (hfPresenceStatus == null)
                                continue;

                            string status = hfPresenceStatus.Value; // N / P / A

                            /* ======================
                               OLD LOGIC:
                               ddlStatus == "0" && ddlStatus != "A"
                               ====================== */

                            if (isTxnDateEmpty)
                            {
                                if (status == "N") // NONE
                                {
                                    cnt++;
                                }
                            }
                            else
                            {
                                if (status == "N") // NONE
                                {
                                    cnt++;
                                }
                            }
                        }

                        /* ==========================
                           VALIDATION
                        ========================== */

                        if (isTxnDateEmpty)
                        {
                            if (cnt == GridViewEntities.Rows.Count)
                            {
                                ScriptManager.RegisterStartupScript(
                                    this, GetType(), "Information",
                                    "alert('Please Select the Transaction Date, Transaction Present / Absent Filter.');",
                                    true);
                                return false;
                            }
                        }
                        else
                        {
                            if (cnt == GridViewEntities.Rows.Count)
                            {
                                ScriptManager.RegisterStartupScript(
                                    this, GetType(), "Information",
                                    "alert('Please Select Transaction Present / Absent Filter.');",
                                    true);
                                return false;
                            }
                            else if (cnt >= 5)
                            {
                                ScriptManager.RegisterStartupScript(
                                    this, GetType(), "Information",
                                    "alert('Transaction Present / Absent you have choosed should not be more or less than Two Entity');",
                                    true);
                                return false;
                            }
                        }

                        break;
                    case "13":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                             cnt = 0;
                           
                        }
                        else
                        {
                             cnt = 0;
                            
                        }
                        break;
                    case "18":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                           
                        }
                        else
                        {
                            
                        }
                        break;
                    case "15":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {

                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Date ');", true);
                            return false;

                        }

                        break;
                    case "19":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            
                        }
                        else
                        {
                            
                        }
                        break;

                    case "20":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                           
                        }
                        else
                        {
                           
                        }
                        break;
                    case "21":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            
                        }
                        else
                        {
                           
                        }
                        break;
                    case "22":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            
                        }
                        else
                        {
                            
                        }
                        break;
                    case "23":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                           
                        }
                        else
                        {
                           
                        }
                        break;
                    case "24":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            
                        }
                        else
                        {
                           
                        }
                        break;
                    case "25":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            
                        }
                        else
                        {
                           
                        }
                        break;
                    case "26":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            
                        }
                        else
                        {
                            
                        }
                        break;
                    case "27":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            
                        }
                        else
                        {
                            
                        }
                        break;
                    case "28":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            
                        }
                        else
                        {
                           
                        }
                        break;
                    case "29":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            
                        }
                        else
                        {
                            
                        }
                        break;
                    case "11":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            if (ddlNetworkName.SelectedValue == "0")
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Date and Network Name');", true);
                                return false;
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert(Please Select Transaction Date');", true);
                                return false;
                            }
                        }
                        break;
                    
                }
            }


            objRpt.ReportFilter = ddlReportFilter.SelectedValue;
            objRpt.SettlementFromDate = (txtStartSettlementDate.Text.Trim() != "") ? Convert.ToDateTime(txtStartSettlementDate.Text.Trim()).ToString("dd-MMM-yyyy") : "";
            objRpt.SettlementToDate = (txtEndSettlementDate.Text.Trim() != "") ? Convert.ToDateTime(txtEndSettlementDate.Text.Trim()).ToString("dd-MMM-yyyy") : "";

            objRpt.TransactionFromDate = (txtStartTransactionDate.Text.Trim() != "") ? Convert.ToDateTime(txtStartTransactionDate.Text.Trim()).ToString("dd-MMM-yyyy") : "";
            objRpt.TransactionToDate = (txtEndTransactionDate.Text.Trim() != "") ? Convert.ToDateTime(txtEndTransactionDate.Text.Trim()).ToString("dd-MMM-yyyy") : "";
            if (ddlNetworkName != null && ddlNetworkName.Items.Count > 0 && ddlNetworkName.SelectedIndex != 0)
            {
               
                objRpt.NetworkName = (ddlNetworkName.SelectedItem.Text.Trim() == "Select Network") ? "" : ddlNetworkName.SelectedItem.Text.Trim();
            }            
            if (ddlTxnType != null && ddlTxnType.Items.Count > 0)
                objRpt.TransactionType = (ddlTxnType.SelectedValue.Trim() == "Select Transaction Type") ? "" : ddlTxnType.SelectedValue.Trim();
            if (ddlTxnNature != null && ddlTxnNature.Items.Count > 0)
                objRpt.TransactionNature = (ddlTxnNature.SelectedValue.Trim() == "0") ? "" : ddlTxnNature.SelectedValue.Trim();
            if (ddlBaseentity != null && ddlBaseentity.Items.Count > 0)
                objRpt.ReasonCode = (ddlBaseentity.SelectedValue.Trim() == "0") ? "" : ddlBaseentity.SelectedValue.Trim();            
            if (ddlDeviceType != null && ddlDeviceType.Items.Count > 0)
                objRpt.DeviceType = ddlDeviceType.SelectedItem.Text.Trim();          
            if (ddlFileType != null && ddlFileType.Items.Count > 0)
                objRpt.FileType = ddlFileType.SelectedValue.Trim();
                objRpt.P_UserFINID = "F2";
                objRpt.P_UserID = HttpContext.Current.Session["UserId"].ToString();
                objRpt.P_UserTYPE = HttpContext.Current.Session["USER_TYPE"].ToString();
                objRpt.P_CurrencyCode = "0";
                objRpt.P_DomInt = "0";
                objRpt.P_Agent = "0";
                objRpt.P_ATMType = "0";
                objRpt.P_CardType = "0";
                objRpt.P_ReportGroup = "0";
                objRpt.ResponseCode = "";
                objRpt.DisputeStatus = "";
                objRpt.ReconType = "";
                objRpt.TransactionNature = "";
                objRpt.TransactionType = "";
                objRpt.P_TextField = "";
                objRpt.Bin = "";
                objRpt.TransactionFromTime = "";
                objRpt.TransactionToTime = "";
                objRpt.P_TransactionResponse = "";
                objRpt.P_PosId = "";
                objRpt.P_TerminalId = "";
                objRpt.P_MerchantName = "";
                objRpt.P_Branch = "";
            string AvaliableEntity = string.Empty;
                string AvaliableEntityForUnrecon = string.Empty;
                string AbsentCaseEntity = string.Empty;
                string TxtField = String.Empty;
            if (ddlReportFilter.SelectedValue == "5" || ddlReportFilter.SelectedValue == "6" || ddlReportFilter.SelectedValue == "7" || ddlReportFilter.SelectedValue == "8" || ddlReportFilter.SelectedValue == "9" || ddlReportFilter.SelectedValue == "10" || ddlReportFilter.SelectedValue == "12" || ddlReportFilter.SelectedValue == "31" || ddlReportFilter.SelectedValue == "32" || ddlReportFilter.SelectedValue == "34" || ddlReportFilter.SelectedValue == "37" || ddlReportFilter.SelectedValue == "46" || ddlReportFilter.SelectedValue == "47" || ddlReportFilter.SelectedValue == "89" || ddlReportFilter.SelectedValue == "101" || ddlReportFilter.SelectedValue == "102" || ddlReportFilter.SelectedValue == "103" || ddlReportFilter.SelectedValue == "104" || ddlReportFilter.SelectedValue == "121" || ddlReportFilter.SelectedValue == "122" || ddlReportFilter.SelectedValue == "127" || ddlReportFilter.SelectedValue == "128")
            {



                for (int i = 0; i < GridViewEntities.Rows.Count; i++)
                {
                    GridViewRow row = GridViewEntities.Rows[i];

                    HiddenField hfPresenceStatus =
                        (HiddenField)row.FindControl("hfPresenceStatus");

                    if (hfPresenceStatus == null)
                        continue;

                    string status = hfPresenceStatus.Value; // N / P / A
                    if (status == "N" || string.IsNullOrEmpty(status))
                        continue;

                    // ⭐ BEST way to get entity name
                    string entityName =
                        GridViewEntities.DataKeys[row.RowIndex].Value.ToString();

                    if (status == "P")
                    {
                        AvaliableEntity +=
                            (AvaliableEntity == "" ? "" : "$") +
                            entityName + "|P";
                    }
                    else if (status == "A")
                    {
                        AbsentCaseEntity +=
                            (AbsentCaseEntity == "" ? "" : "$") +
                            entityName + "|A";
                    }
                }

                if (ddlReportFilter.SelectedValue == "6" || ddlReportFilter.SelectedValue == "12")
                {
                    string[] words = AvaliableEntity.Split('$');
                    int PRESABST = words.Length;
                    if (PRESABST >= 3)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select any two entites')", true);
                        return false;
                    }


                }
                if (ddlReportFilter.SelectedValue == "5")
                {
                    string[] words = AvaliableEntity.Split('$');
                    int PRESABST = words.Length;
                    if (PRESABST == 4)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select any three entites')", true);
                        return false;
                    }


                }
            }

           
            objRpt.TextField = TxtField == "" ? "" : TxtField;
            objRpt.TransactionPresentAbsent = AvaliableEntity + (AbsentCaseEntity == "" ? "" : "$" + AbsentCaseEntity);
            Session["EntityWay"] = objRpt.TransactionPresentAbsent;
            Session["AbsCaseEntityWay"] = AbsentCaseEntity;
            String PFinID = "";
            if (HttpContext.Current.Session["PFinId"].ToString() == "")
            {
                objRpt.PFinId = Session["FinId"].ToString();
                PFinID = Session["FinId"].ToString();
                objRpt.FinId = "F2";
            }
            else
            {
                objRpt.PFinId = "F2";
                PFinID = "F2";
                objRpt.FinId = "F2";
            }


            if (ddlReportFilter.SelectedValue == "5" || ddlReportFilter.SelectedValue == "6" || ddlReportFilter.SelectedValue == "7" || ddlReportFilter.SelectedValue == "101" || ddlReportFilter.SelectedValue == "102")
            {
                objRpt.FilterType = "Reconcile";
            }
            else if (ddlReportFilter.SelectedValue == "8" || ddlReportFilter.SelectedValue == "9" || ddlReportFilter.SelectedValue == "10" || ddlReportFilter.SelectedValue == "103" || ddlReportFilter.SelectedValue == "104")
            {
                objRpt.FilterType = "UnReconcile";
            }
            if (ddlReportFilter.SelectedValue == "1")
            {
                objRpt.BindAuditTrialReport("F2", PFinID, txtStartSettlementDate.Text, txtEndSettlementDate.Text);
            }
            else if (ddlReportFilter.SelectedValue == "3")
            {
                objRpt.BindExtractionReport("F2", PFinID, txtStartSettlementDate.Text, txtEndSettlementDate.Text, txtStartTransactionDate.Text, txtEndTransactionDate.Text, ddlNetworkName.SelectedValue);
            }
         
            else if (ddlReportFilter.SelectedValue == "31")
            {                
                objRpt.BindSettlementProcessReport("F2", PFinID, txtStartSettlementDate.Text, txtEndSettlementDate.Text);
            }

            objRpt.RenderReport(ddlReportFilter.SelectedValue, PageName);
            return true;
        }


        //public bool Assigning_Parameters()
        //{
        //    if (ddlReportFilter.SelectedValue != "")
        //    {
        //        switch (ddlReportFilter.SelectedValue)
        //        {
        //            case "5":
        //                if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
        //                {
        //                    int cnt = 0;
        //                    for (int i = 0; i < GridViewEntities.Rows.Count; i++)
        //                    {
        //                        GridViewRow gvTxnPresentAbs = GridViewEntities.Rows[i];
        //                        DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[1].FindControl("ddlStatus");
        //                        if (ddlTxnPresentAbs.SelectedValue == "0" && ddlTxnPresentAbs.SelectedValue != "A")
        //                        {
        //                            cnt++;
        //                        }
        //                    }
        //                    if (cnt == GridViewEntities.Rows.Count)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Transaction Present /Absent Filter.')", true);
        //                        return false;
        //                    }
        //                    else if (cnt > 2)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select Two way matched Entities Form Transaction Present /Absent')", true);
        //                        return false;
        //                    }
        //                }
        //                else
        //                {
        //                    int cnt = 0;
        //                    for (int i = 0; i < GridViewEntities.Rows.Count; i++)
        //                    {
        //                        GridViewRow gvTxnPresentAbs = GridViewEntities.Rows[i];
        //                        DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[1].FindControl("ddlStatus");
        //                        if (ddlTxnPresentAbs.SelectedValue == "0" || ddlTxnPresentAbs.SelectedValue == "A")
        //                        {
        //                            cnt++;
        //                        }
        //                    }
        //                    if (cnt == GridViewEntities.Rows.Count)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Present /Absent Filter.');", true);
        //                        return false;
        //                    }
        //                    else if (cnt > 4)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Transaction Present /Absent you have choosed should not be more or less than Two Entity');", true);
        //                        return false;
        //                    }
        //                }
        //                break;
        //            case "6":
        //                if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
        //                {
        //                    int cnt = 0;
        //                    for (int i = 0; i < GridViewEntities.Rows.Count; i++)
        //                    {
        //                        GridViewRow gvTxnPresentAbs = GridViewEntities.Rows[i];
        //                        DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlStatus");
        //                        if (ddlTxnPresentAbs.SelectedValue == "0" && ddlTxnPresentAbs.SelectedValue != "A")
        //                        {
        //                            cnt++;
        //                        }
        //                    }
        //                    if (cnt == GridViewEntities.Rows.Count)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Transaction Present /Absent Filter.');", true);
        //                        return false;
        //                    }
        //                    else if (cnt > 4)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select Three way matched Entities Form Transaction Present /Absent');", true);
        //                        return false;
        //                    }
        //                }
        //                else
        //                {
        //                    int cnt = 0;
        //                    for (int i = 0; i < GridViewEntities.Rows.Count; i++)
        //                    {
        //                        GridViewRow gvTxnPresentAbs = GridViewEntities.Rows[i];
        //                        DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlStatus");
        //                        if (ddlTxnPresentAbs.SelectedValue == "0" && ddlTxnPresentAbs.SelectedValue != "A")
        //                        {
        //                            cnt++;
        //                        }
        //                    }
        //                    if (cnt == GridViewEntities.Rows.Count)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Present /Absent Filter.');", true);
        //                        return false;
        //                    }
        //                    else if (cnt >= 5)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Transaction Present /Absent you have choosed should not be more or less than Two Entity');", true);
        //                        return false;
        //                    }
        //                }
        //                break;

        //            case "7":
        //                if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
        //                {
        //                    int cnt = 0;
        //                    for (int i = 0; i < GridViewEntities.Rows.Count; i++)
        //                    {
        //                        GridViewRow gvTxnPresentAbs = GridViewEntities.Rows[i];
        //                        DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlStatus");
        //                        // if (ddlTxnPresentAbs.SelectedValue != "0" && ddlTxnPresentAbs.SelectedValue != "A")
        //                        if (ddlTxnPresentAbs.SelectedValue != "0" && ddlTxnPresentAbs.SelectedValue == "P")
        //                        {
        //                            cnt++;
        //                        }
        //                    }
        //                    //if (cnt = GridViewEntities.Rows.Count)
        //                    //{
        //                    //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Transaction Present /Absent Filter.')", true);
        //                    //    return false;
        //                    //}
        //                    if (cnt < 4)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select All the Entities Form Transaction Present /Absent');", true);
        //                        return false;
        //                    }
        //                }
        //                else
        //                {
        //                    int cnt = 0;
        //                    for (int i = 0; i < GridViewEntities.Rows.Count; i++)
        //                    {
        //                        GridViewRow gvTxnPresentAbs = GridViewEntities.Rows[i];
        //                        DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlStatus");
        //                        if (ddlTxnPresentAbs.SelectedValue != "0" && ddlTxnPresentAbs.SelectedValue == "P")
        //                        {
        //                            cnt++;
        //                        }
        //                    }
        //                    //if (cnt == GridViewEntities.Rows.Count)
        //                    //{
        //                    //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Present /Absent Filter.')", true);
        //                    //    return false;
        //                    //}
        //                    if (cnt < 4)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Transaction Present /Absent you have choosed should not be less than Four Entity');", true);
        //                        return false;
        //                    }

        //                }
        //                break;
        //            case "8":
        //                if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
        //                {
        //                    int cnt = 0;
        //                    int abscnt = 0;
        //                    for (int i = 0; i < GridViewEntities.Rows.Count; i++)
        //                    {
        //                        GridViewRow gvTxnPresentAbs = GridViewEntities.Rows[i];
        //                        DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlStatus");
        //                        if (ddlTxnPresentAbs.SelectedValue == "0")
        //                        {
        //                            cnt++;
        //                        }
        //                        if (ddlTxnPresentAbs.SelectedValue == "A")
        //                        {
        //                            abscnt++;
        //                        }
        //                    }
        //                    if (abscnt > 1 && cnt < 3)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select one Absent case and Three Present Case Entities For Un-Reconcilation');", true);
        //                        return false;
        //                    }
        //                    if (cnt == GridViewEntities.Rows.Count)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Transaction Present /Absent Filter.');", true);
        //                        return false;
        //                    }
        //                    //else if (cnt < 4 || cnt > 4)
        //                    //{
        //                    //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select All the Entities Form Transaction Present /Absent')", true);
        //                    //    return false;
        //                    //}
        //                }
        //                else
        //                {
        //                    int cnt = 0;
        //                    int abscnt = 0;
        //                    for (int i = 0; i < GridViewEntities.Rows.Count; i++)
        //                    {
        //                        GridViewRow gvTxnPresentAbs = GridViewEntities.Rows[i];
        //                        DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlStatus");
        //                        if (ddlTxnPresentAbs.SelectedValue == "0")
        //                        {
        //                            cnt++;
        //                        }
        //                        if (ddlTxnPresentAbs.SelectedValue == "A")
        //                        {
        //                            abscnt++;
        //                        }
        //                    }
        //                    if (abscnt > 1 && cnt < 3)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select one Absent case and Three Present Case Entities For Un-Reconcilation');", true);
        //                        return false;
        //                    }
        //                    if (cnt == GridViewEntities.Rows.Count)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Present /Absent Filter.');", true);
        //                        return false;
        //                    }
        //                    else if (cnt > 3)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Transaction Absent you have choosed should not be more  than One Entity');", true);
        //                        return false;
        //                    }
        //                }
        //                break;
        //            case "9":
        //                if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
        //                {
        //                    int cnt = 0;
        //                    int abscnt = 0;
        //                    for (int i = 0; i < GridViewEntities.Rows.Count; i++)
        //                    {
        //                        GridViewRow gvTxnPresentAbs = GridViewEntities.Rows[i];
        //                        DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlStatus");
        //                        if (ddlTxnPresentAbs.SelectedValue == "0")
        //                        {
        //                            cnt++;
        //                        }
        //                        if (ddlTxnPresentAbs.SelectedValue == "A")
        //                        {
        //                            abscnt++;
        //                        }
        //                    }
        //                    if (abscnt > 1 && (cnt > 2 || cnt < 2))
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select one Absent case and Two Present Case Entities For Un-Reconcilation');", true);
        //                        return false;
        //                    }
        //                    if (cnt == GridViewEntities.Rows.Count)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Transaction Present /Absent Filter.');", true);
        //                        return false;
        //                    }
        //                    //else if (cnt < 4 || cnt > 4)
        //                    //{
        //                    //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select All the Entities Form Transaction Present /Absent')", true);
        //                    //    return false;
        //                    //}
        //                }
        //                else
        //                {
        //                    int cnt = 0;
        //                    int abscnt = 0;
        //                    for (int i = 0; i < GridViewEntities.Rows.Count; i++)
        //                    {
        //                        GridViewRow gvTxnPresentAbs = GridViewEntities.Rows[i];
        //                        DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlStatus");
        //                        if (ddlTxnPresentAbs.SelectedValue == "0")
        //                        {
        //                            cnt++;
        //                        }
        //                        if (ddlTxnPresentAbs.SelectedValue == "A")
        //                        {
        //                            abscnt++;
        //                        }
        //                    }
        //                    if (abscnt > 1 && (cnt > 2 || cnt < 2))
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select one Absent case and Three Present Case Entities For Un-Reconcilation');", true);
        //                        return false;
        //                    }
        //                    if (cnt == GridViewEntities.Rows.Count)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Present /Absent Filter.');", true);
        //                        return false;
        //                    }
        //                }
        //                break;
        //            case "10":
        //                if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
        //                {
        //                    int cnt = 0;
        //                    int abscnt = 0;
        //                    for (int i = 0; i < GridViewEntities.Rows.Count; i++)
        //                    {
        //                        GridViewRow gvTxnPresentAbs = GridViewEntities.Rows[i];
        //                        DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlStatus");
        //                        if (ddlTxnPresentAbs.SelectedValue == "0")
        //                        {
        //                            cnt++;
        //                        }
        //                        if (ddlTxnPresentAbs.SelectedValue == "A")
        //                        {
        //                            abscnt++;
        //                        }
        //                    }
        //                    if (abscnt > 1 && (cnt > 1 || cnt < 1))
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select One Absent case and One Present Case Entities For Un-Reconcilation');", true);
        //                        return false;
        //                    }
        //                    if (cnt == GridViewEntities.Rows.Count)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Transaction Present /Absent Filter.');", true);
        //                        return false;
        //                    }
        //                    //else if (cnt < 4 || cnt > 4)
        //                    //{
        //                    //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select All the Entities Form Transaction Present /Absent')", true);
        //                    //    return false;
        //                    //}
        //                }
        //                else
        //                {
        //                    int cnt = 0;
        //                    int abscnt = 0;
        //                    for (int i = 0; i < GridViewEntities.Rows.Count; i++)
        //                    {
        //                        GridViewRow gvTxnPresentAbs = GridViewEntities.Rows[i];
        //                        DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlStatus");
        //                        if (ddlTxnPresentAbs.SelectedValue == "0")
        //                        {
        //                            cnt++;
        //                        }
        //                        if (ddlTxnPresentAbs.SelectedValue == "A")
        //                        {
        //                            abscnt++;
        //                        }
        //                    }
        //                    if (abscnt > 1 && (cnt > 1 || cnt < 1))
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select One Absent case and One Present Case Entities For Un-Reconcilation');", true);
        //                        return false;
        //                    }
        //                    if (cnt == GridViewEntities.Rows.Count)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Present /Absent Filter.');", true);
        //                        return false;
        //                    }
        //                }
        //                break;
        //            case "12":
        //                if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
        //                {
        //                    int cnt = 0;
        //                    for (int i = 0; i < GridViewEntities.Rows.Count; i++)
        //                    {
        //                        GridViewRow gvTxnPresentAbs = GridViewEntities.Rows[i];
        //                        DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlStatus");
        //                        if (ddlTxnPresentAbs.SelectedValue == "0" && ddlTxnPresentAbs.SelectedValue != "A")
        //                        {
        //                            cnt++;
        //                        }
        //                    }
        //                    if (cnt == GridViewEntities.Rows.Count)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Transaction Present /Absent Filter.');", true);
        //                        return false;
        //                    }
        //                }
        //                else
        //                {
        //                    int cnt = 0;
        //                    for (int i = 0; i < GridViewEntities.Rows.Count; i++)
        //                    {
        //                        GridViewRow gvTxnPresentAbs = GridViewEntities.Rows[i];
        //                        DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlStatus");
        //                        if (ddlTxnPresentAbs.SelectedValue == "0")
        //                        {
        //                            cnt++;
        //                        }
        //                    }

        //                    if (cnt == GridViewEntities.Rows.Count)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Present /Absent Filter.');", true);
        //                        return false;
        //                    }
        //                    else if (cnt >= 5)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Transaction Present /Absent you have choosed should not be more or less than Two Entity');", true);
        //                        return false;
        //                    }
        //                }
        //                break;

        //            case "15":
        //                if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
        //                {

        //                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Date ');", true);
        //                    return false;

        //                }

        //                break;



        //            case "11":
        //                if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
        //                {
        //                    if (ddlNetworkName.SelectedValue == "0")
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Date and Network Name');", true);
        //                        return false;
        //                    }
        //                    else
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert(Please Select Transaction Date');", true);
        //                        return false;
        //                    }
        //                }
        //                break;
        //            case "101":
        //                if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
        //                {
        //                    int cnt = 0;
        //                    for (int i = 0; i < GridViewEntities.Rows.Count; i++)
        //                    {
        //                        GridViewRow gvTxnPresentAbs = GridViewEntities.Rows[i];
        //                        DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlStatus");
        //                        if (ddlTxnPresentAbs.SelectedValue == "0" && ddlTxnPresentAbs.SelectedValue != "A")
        //                        {
        //                            cnt++;
        //                        }
        //                    }
        //                    if (cnt == GridViewEntities.Rows.Count)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Transaction Present /Absent Filter.');", true);
        //                        return false;
        //                    }
        //                    else if (cnt > 2)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select Two way matched Entities Form Transaction Present /Absent');", true);
        //                        return false;
        //                    }
        //                }
        //                else
        //                {
        //                    int cnt = 0;
        //                    for (int i = 0; i < GridViewEntities.Rows.Count; i++)
        //                    {
        //                        GridViewRow gvTxnPresentAbs = GridViewEntities.Rows[i];
        //                        DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlStatus");
        //                        if (ddlTxnPresentAbs.SelectedValue == "0" || ddlTxnPresentAbs.SelectedValue == "A")
        //                        {
        //                            cnt++;
        //                        }
        //                    }
        //                    if (cnt == GridViewEntities.Rows.Count)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Present /Absent Filter.');", true);
        //                        return false;
        //                    }
        //                    else if (cnt > 3)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Transaction Present /Absent you have choosed should not be more or less than Two Entity');", true);
        //                        return false;
        //                    }
        //                }
        //                break;
        //            case "102":
        //                if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
        //                {
        //                    int cnt = 0;
        //                    for (int i = 0; i < GridViewEntities.Rows.Count; i++)
        //                    {
        //                        GridViewRow gvTxnPresentAbs = GridViewEntities.Rows[i];
        //                        DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlStatus");
        //                        if (ddlTxnPresentAbs.SelectedValue == "0" && ddlTxnPresentAbs.SelectedValue != "A")
        //                        {
        //                            cnt++;
        //                        }
        //                    }
        //                    if (cnt == GridViewEntities.Rows.Count)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Transaction Present /Absent Filter.');", true);
        //                        return false;
        //                    }
        //                    else if (cnt > 3)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select Three way matched Entities Form Transaction Present /Absent');", true);
        //                        return false;
        //                    }
        //                }
        //                else
        //                {
        //                    int cnt = 0;
        //                    for (int i = 0; i < GridViewEntities.Rows.Count; i++)
        //                    {
        //                        GridViewRow gvTxnPresentAbs = GridViewEntities.Rows[i];
        //                        DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlStatus");
        //                        if (ddlTxnPresentAbs.SelectedValue == "0" && ddlTxnPresentAbs.SelectedValue != "A")
        //                        {
        //                            cnt++;
        //                        }
        //                    }
        //                    if (cnt == GridViewEntities.Rows.Count)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Present /Absent Filter.');", true);
        //                        return false;
        //                    }
        //                    else if (cnt >= 3)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Transaction Present /Absent you have choosed should not be more or less than Two Entity');", true);
        //                        return false;
        //                    }
        //                }
        //                break;
        //            case "103":
        //                if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
        //                {
        //                    int cnt = 0;
        //                    int abscnt = 0;
        //                    for (int i = 0; i < GridViewEntities.Rows.Count; i++)
        //                    {
        //                        GridViewRow gvTxnPresentAbs = GridViewEntities.Rows[i];
        //                        DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlStatus");
        //                        if (ddlTxnPresentAbs.SelectedValue == "0")
        //                        {
        //                            cnt++;
        //                        }
        //                        if (ddlTxnPresentAbs.SelectedValue == "A")
        //                        {
        //                            abscnt++;
        //                        }
        //                    }
        //                    if (abscnt > 1 && (cnt > 2 || cnt < 2))
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select one Absent case and Two Present Case Entities For Un-Reconcilation');", true);
        //                        return false;
        //                    }
        //                    if (cnt == GridViewEntities.Rows.Count)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Transaction Present /Absent Filter.');", true);
        //                        return false;
        //                    }
        //                    //else if (cnt < 4 || cnt > 4)
        //                    //{
        //                    //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select All the Entities Form Transaction Present /Absent')", true);
        //                    //    return false;
        //                    //}
        //                }
        //                else
        //                {
        //                    int cnt = 0;
        //                    int abscnt = 0;
        //                    for (int i = 0; i < GridViewEntities.Rows.Count; i++)
        //                    {
        //                        GridViewRow gvTxnPresentAbs = GridViewEntities.Rows[i];
        //                        DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlStatus");
        //                        if (ddlTxnPresentAbs.SelectedValue == "0")
        //                        {
        //                            cnt++;
        //                        }
        //                        if (ddlTxnPresentAbs.SelectedValue == "A")
        //                        {
        //                            abscnt++;
        //                        }
        //                    }
        //                    if (abscnt > 1 && (cnt > 2 || cnt < 2))
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select one Absent case and Three Present Case Entities For Un-Reconcilation');", true);
        //                        return false;
        //                    }
        //                    if (cnt == GridViewEntities.Rows.Count)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Present /Absent Filter.');", true);
        //                        return false;
        //                    }
        //                }
        //                break;
        //            case "104":
        //                if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
        //                {
        //                    int cnt = 0;
        //                    int abscnt = 0;
        //                    for (int i = 0; i < GridViewEntities.Rows.Count; i++)
        //                    {
        //                        GridViewRow gvTxnPresentAbs = GridViewEntities.Rows[i];
        //                        DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlStatus");
        //                        if (ddlTxnPresentAbs.SelectedValue == "0")
        //                        {
        //                            cnt++;
        //                        }
        //                        if (ddlTxnPresentAbs.SelectedValue == "A")
        //                        {
        //                            abscnt++;
        //                        }
        //                    }
        //                    if (abscnt > 1 && (cnt > 1 || cnt < 1))
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select One Absent case and One Present Case Entities For Un-Reconcilation');", true);
        //                        return false;
        //                    }
        //                    if (cnt == GridViewEntities.Rows.Count)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Transaction Present /Absent Filter.');", true);
        //                        return false;
        //                    }
        //                    //else if (cnt < 4 || cnt > 4)
        //                    //{
        //                    //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select All the Entities Form Transaction Present /Absent')", true);
        //                    //    return false;
        //                    //}
        //                }
        //                else
        //                {
        //                    int cnt = 0;
        //                    int abscnt = 0;
        //                    for (int i = 0; i < GridViewEntities.Rows.Count; i++)
        //                    {
        //                        GridViewRow gvTxnPresentAbs = GridViewEntities.Rows[i];
        //                        DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlStatus");
        //                        if (ddlTxnPresentAbs.SelectedValue == "0")
        //                        {
        //                            cnt++;
        //                        }
        //                        if (ddlTxnPresentAbs.SelectedValue == "A")
        //                        {
        //                            abscnt++;
        //                        }
        //                    }
        //                    if (abscnt > 1 && (cnt > 1 || cnt < 1))
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select One Absent case and One Present Case Entities For Un-Reconcilation');", true);
        //                        return false;
        //                    }
        //                    if (cnt == GridViewEntities.Rows.Count)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Present /Absent Filter.');", true);
        //                        return false;
        //                    }
        //                }
        //                break;
        //        }
        //    }



        //    objRpt.ReportFilter = ddlReportFilter.SelectedValue;
        //    objRpt.SettlementFromDate = (txtStartSettlementDate.Text.Trim() != "") ? Convert.ToDateTime(txtStartSettlementDate.Text.Trim()).ToString("dd-MMM-yyyy") : "";
        //    objRpt.SettlementToDate = (txtEndSettlementDate.Text.Trim() != "") ? Convert.ToDateTime(txtEndSettlementDate.Text.Trim()).ToString("dd-MMM-yyyy") : "";

        //    objRpt.TransactionFromDate = (txtStartTransactionDate.Text.Trim() != "") ? Convert.ToDateTime(txtStartTransactionDate.Text.Trim()).ToString("dd-MMM-yyyy") : "";
        //    objRpt.TransactionToDate = (txtEndTransactionDate.Text.Trim() != "") ? Convert.ToDateTime(txtEndTransactionDate.Text.Trim()).ToString("dd-MMM-yyyy") : "";

        //    objRpt.TransactionFromTime = "";

        //    objRpt.TransactionToTime = "";
        //    if (ddlNetworkName != null && ddlNetworkName.Items.Count > 0 && ddlNetworkName.SelectedIndex != 0)
        //    {
        //        //if (ddlReportFilter.SelectedValue == "11" || ddlReportFilter.SelectedValue == "12")
        //        //{
        //        //    objRpt.NetworkName = (ddlNetworkName.SelectedValue == "Select Network") ? "" : ddlNetworkName.SelectedValue;
        //        //}
        //        //else
        //        //{
        //        objRpt.NetworkName = (ddlNetworkName.SelectedItem.Text.Trim() == "Select Network") ? "" : ddlNetworkName.SelectedItem.Text.Trim();
        //    }
        //    //}

        //    if (ddlTxnType != null && ddlTxnType.Items.Count > 0)
        //        objRpt.TransactionType = (ddlTxnType.SelectedValue.Trim() == "Select Transaction Type") ? "" : ddlTxnType.SelectedValue.Trim();
        //    if (ddlTxnNature != null && ddlTxnNature.Items.Count > 0)
        //        objRpt.TransactionNature = (ddlTxnNature.SelectedValue.Trim() == "0") ? "" : ddlTxnNature.SelectedValue.Trim();
        //    if (ddlBaseentity != null && ddlBaseentity.Items.Count > 0)
        //        objRpt.ReasonCode = (ddlBaseentity.SelectedValue.Trim() == "0") ? "" : ddlBaseentity.SelectedValue.Trim();

        //        objRpt.ReconType =  "" ;
        //    if (ddlDeviceType != null && ddlDeviceType.Items.Count > 0)
        //        objRpt.DeviceType = ddlDeviceType.SelectedItem.Text.Trim();
        //    if (ddlFileType != null && ddlFileType.Items.Count > 0)
        //        objRpt.FileType = ddlFileType.SelectedValue.Trim();
        //        objRpt.CurrencyCode = "0";
        //        objRpt.DisputeStatus = "";
        //        objRpt.CardType = "0";
        //        objRpt.ReportGroup = "0";
        //        objRpt.DomInt = "0";
        //        objRpt.Bin = "";
        //        objRpt.Agent = "0";
        //        objRpt.ATMType = "0";
        //    objRpt.P_TransactionResponse = "";
        //    objRpt.P_PosId = "";
        //    objRpt.P_TerminalId = "";
        //    objRpt.P_MerchantName = "";
        //    objRpt.P_Branch = "";
        //    objRpt.P_UserFINID = "F2";
        //    objRpt.P_UserID = HttpContext.Current.Session["UserId"].ToString();
        //    objRpt.P_UserTYPE = HttpContext.Current.Session["USER_TYPE"].ToString();


        //    string AvaliableEntity = string.Empty;
        //    string AvaliableEntityForUnrecon = string.Empty;
        //    string AbsentCaseEntity = string.Empty;
        //    string TxtField = String.Empty;
        //    if (ddlReportFilter.SelectedValue == "5" || ddlReportFilter.SelectedValue == "6" || ddlReportFilter.SelectedValue == "7" || ddlReportFilter.SelectedValue == "8" || ddlReportFilter.SelectedValue == "9" || ddlReportFilter.SelectedValue == "10" || ddlReportFilter.SelectedValue == "12" || ddlReportFilter.SelectedValue == "31" || ddlReportFilter.SelectedValue == "32" || ddlReportFilter.SelectedValue == "34" || ddlReportFilter.SelectedValue == "37" || ddlReportFilter.SelectedValue == "46" || ddlReportFilter.SelectedValue == "47" || ddlReportFilter.SelectedValue == "89" || ddlReportFilter.SelectedValue == "101" || ddlReportFilter.SelectedValue == "102" || ddlReportFilter.SelectedValue == "103" || ddlReportFilter.SelectedValue == "104" || ddlReportFilter.SelectedValue == "121" || ddlReportFilter.SelectedValue == "122" || ddlReportFilter.SelectedValue == "127" || ddlReportFilter.SelectedValue == "128")
        //    {

        //        for (int i = 0; i < GridViewEntities.Rows.Count; i++)
        //        {
        //            GridViewRow gvTxnPresentAbs = GridViewEntities.Rows[i];
        //            DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[1].FindControl("ddlStatus");

        //            if (ddlTxnPresentAbs.SelectedValue != "0")
        //            {

        //                if (ddlTxnPresentAbs.SelectedValue == "P")
        //                {
        //                    if (AvaliableEntity == "")
        //                    {
        //                        AvaliableEntity = gvTxnPresentAbs.Cells[0].Text.Replace("&nbsp;", "") + "|" + ddlTxnPresentAbs.SelectedValue.Trim();
        //                    }
        //                    else
        //                    {
        //                        AvaliableEntity = AvaliableEntity + "$" + gvTxnPresentAbs.Cells[0].Text.Replace("&nbsp;", "") + "|" + ddlTxnPresentAbs.SelectedValue.Trim();
        //                    }
        //                }

        //                else if (ddlTxnPresentAbs.SelectedValue == "A")
        //                {
        //                    if (AbsentCaseEntity == "")
        //                    {
        //                        AbsentCaseEntity = gvTxnPresentAbs.Cells[0].Text.Replace("&nbsp;", "") + "|" + ddlTxnPresentAbs.SelectedValue.Trim();

        //                    }
        //                    else
        //                    {
        //                        AbsentCaseEntity = AbsentCaseEntity + "$" + gvTxnPresentAbs.Cells[0].Text.Replace("&nbsp;", "") + "|" + ddlTxnPresentAbs.SelectedValue.Trim();
        //                    }
        //                }
        //            }
        //        }


        //    }




        //    objRpt.TextField = TxtField == "" ? "" : TxtField;
        //    objRpt.TransactionPresentAbsent = AvaliableEntity + (AbsentCaseEntity == "" ? "" : "$" + AbsentCaseEntity);
        //    Session["EntityWay"] = objRpt.TransactionPresentAbsent;
        //    Session["AbsCaseEntityWay"] = AbsentCaseEntity;









        //    String PFinID = "";
        //    if (HttpContext.Current.Session["PFinId"].ToString() == "")
        //    {
        //        objRpt.PFinId = Session["FinId"].ToString();
        //        PFinID = Session["FinId"].ToString();
        //        objRpt.FinId = "F2";
        //    }
        //    else
        //    {
        //        objRpt.PFinId = "F2";
        //        PFinID = "F2";
        //        objRpt.FinId = "F2";
        //    }


        //    if (ddlReportFilter.SelectedValue == "5" || ddlReportFilter.SelectedValue == "6" || ddlReportFilter.SelectedValue == "7" || ddlReportFilter.SelectedValue == "101" || ddlReportFilter.SelectedValue == "102")
        //    {
        //        objRpt.FilterType = "Reconcile";
        //    }
        //    else if (ddlReportFilter.SelectedValue == "8" || ddlReportFilter.SelectedValue == "9" || ddlReportFilter.SelectedValue == "10" || ddlReportFilter.SelectedValue == "103" || ddlReportFilter.SelectedValue == "104")
        //    {
        //        objRpt.FilterType = "UnReconcile";
        //    }
        //    if (ddlReportFilter.SelectedValue == "1")
        //    {
        //        objRpt.BindAuditTrialReport("F2", PFinID, txtStartSettlementDate.Text, txtEndSettlementDate.Text);
        //    }
        //    else if (ddlReportFilter.SelectedValue == "3")
        //    {
        //        objRpt.BindExtractionReport("F2", PFinID, txtStartSettlementDate.Text, txtEndSettlementDate.Text, txtStartTransactionDate.Text, txtEndTransactionDate.Text, ddlNetworkName.SelectedValue);
        //    }            
        //    else if (ddlReportFilter.SelectedValue == "31")
        //    {
        //        //objRpt.BindSettlementProcessReport("F2", PFinID, txtStartSettlementDate.Text, txtEndSettlementDate.Text);
        //        objRpt.BindSettlementProcessReport("F2", PFinID, txtStartSettlementDate.Text, txtEndSettlementDate.Text);
        //    }

        //    objRpt.RenderReport(ddlReportFilter.SelectedValue, PageName);
        //    return true;
        //}

        protected void btnExport_Click(object sender, EventArgs e)
        {

            // Validate();

            foreach (GridViewRow row in GridViewEntities.Rows)
            {
                HiddenField hf =
                    (HiddenField)row.FindControl("hfPresenceStatus");

                string status = hf.Value;   // N / P / A

                string entityName = row.Cells[0].Text;

                // Example usage
                // Save to DB / filter report / export logic
            }


            if (txtStartTransactionDate.Text != "" && txtEndTransactionDate.Text != "")
            {
                frmdate = txtStartTransactionDate.Text;
                todate = txtEndTransactionDate.Text;
            }
            else if (txtStartSettlementDate.Text != "" && txtEndSettlementDate.Text != "")
            {
                frmdate = txtStartSettlementDate.Text;
                todate = txtEndSettlementDate.Text;
            }
            if (valcount == "")
            {
                try
                {

                    if (Assigning_Parameters() == true)
                    {

                        DataSet DS = objRpt.Exportdata();
                        HttpResponse response = HttpContext.Current.Response;




                        DataTable dt1 = DS.Tables[0];



                        using (XLWorkbook wb = new XLWorkbook())
                        {


                            var ws = wb.Worksheets.Add(dt1, "Recon-Report");
                            ws.Table(0).ShowAutoFilter = true;// Disable AutoFilter.
                            ws.Table(0).Theme = XLTableTheme.TableStyleMedium11;// Remove Theme. TableStyleLight9
                            // ws.Columns().AdjustToContents();// Resize all columns.
                            string ReportFileName = ddlReportFilter.SelectedItem.Text + "_" + frmdate + " to " + todate + ".xlsx";
                            Response.Clear();
                            Response.Buffer = true;
                            Response.Charset = "";
                            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                            Response.AddHeader("content-disposition", "attachment;filename=" + ReportFileName);
                            HttpCookie MyCookie = new HttpCookie("DownloadTokenRpt");
                            DateTime now = DateTime.Now;
                            MyCookie.Value = now.ToString();
                            MyCookie.Expires = now.AddHours(1);
                            MyCookie.HttpOnly = false;
                            Response.Cookies.Add(MyCookie);

                            using (MemoryStream MyMemoryStream = new MemoryStream())
                            {

                                wb.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                wb.Style.Font.Bold = true;
                                wb.SaveAs(MyMemoryStream);
                                MyMemoryStream.WriteTo(Response.OutputStream);
                                Response.Flush();
                                // Response.End();  -- to avoid System.Threading.ThreadAbortException
                                Response.SuppressContent = true;
                                HttpContext.Current.ApplicationInstance.CompleteRequest();
                            }
                        }






                    }



                }

                catch (Exception ex)
                {
                    //objRpt.Write("Exception in Reports page on button Filter click event : " + ex.Message.ToString());
                }
                finally
                {

                    //Response.End();


                }
            }


        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
       
         
            txtStartSettlementDate.Text = string.Empty;
            txtEndSettlementDate.Text = string.Empty;
         
        }
    }
}