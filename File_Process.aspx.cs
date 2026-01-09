using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Sample;
using System.IO;
using System.Data.OracleClient;
using Sample.App_Class;
using System.Web.UI.HtmlControls;


namespace Sample
{
    public partial class File_Process : System.Web.UI.Page
    {
        string Qry;
        OracleDAL OraDAL;
        OracleDataReader OraDr;
        private static string ExtractFilesPath;
        private static string UploadFilesPath;
        private static string ExtractRejFilesPath;
        private static string UploadRejFilesPath;
        string ApproveRejectStatus = string.Empty;
        string Msg = string.Empty;
        public string ScreenName = "Extraction & Upload Page";
        Sample.App_Class.BL_Task_Extract_Upload objTask = new Sample.App_Class.BL_Task_Extract_Upload();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                Session["UserName"] = "RECON";
                Session["FinId"] = "F2";
                Session["UserId"] = "034";
                Session["LogFileName"] = "D:\\ANBU\\NexRECON\\Sample\\Sample\\Files\\sri.txt";
                Session["General_DB"] = "1";

                objTask.createDirectory(new string[] { "Extraction", "Upload" }, "Files");
                objTask.createDirectory(new string[] { "Files", "ProcessedFiles", "RejectedFiles" }, @"Files\Extraction");
                objTask.createDirectory(new string[] { "Files", "ProcessedFiles", "ControlFiles", "ErrorLogs" }, @"Files\Upload");
                objTask.GetExtractUploadDetails("Extract", gvFiles);
                ExtractFilesPath = Server.MapPath(@"Files\Extraction\Files\");
                //ExtractRejFilesPath = Server.MapPath(@"Files\Extraction\RejectedFiles\");
                ExtractRejFilesPath = Server.MapPath(@"Files\Extraction\RejectedFiles\") + "\\" + HttpContext.Current.Session["UserName"].ToString() + "\\";
                UploadFilesPath = Server.MapPath(@"Files\Upload\Files\");
                UploadRejFilesPath = Server.MapPath(@"Files\Upload\ErrorLogs\");
            }
        }
        public void GetExtractUploadDetails(string OpType, GridView gv)
        {
            try
            {
                string ExtractFilePath;
                string UploadFilePath;
                //ExtractFilePath = ExtractFilePath + "\\" + HttpContext.Current.Session["UserName"].ToString();

                string Status = string.Empty;

                DataTable dt = new DataTable();


                if (OpType == "Extract")
                    Qry = "Select FNAME as FileName,TOTAL_REC_COUNT as TotalCount,EXTRACT_REC_COUNT as SuccessCount,REJECT_REC_COUNT as RejectedCount,STATUS as Status,to_char(FDATE,'dd-mm-yyyy') as FileDate,'' as \"Size\" From RECON_EXTRACTINFO ";
                else if (OpType == "Upload")
                    Qry = "Select FNAME as FileName,TOTAL_REC_COUNT as  TotalCount,UPLOAD_REC_COUNT as  SuccessCount,REJECT_REC_COUNT as  RejectedCount,STATUS,to_char(FDATE,'dd-mm-yyyy') as FileDate,'' as \"Size\" From RECON_UPLOADINFO where to_char(UPLOADDATE,'dd-mm-yyyy')=to_char(sysdate,'dd-mm-yyyy') and fin_id='" + HttpContext.Current.Session["FinId"].ToString() + "' AND USER_NAME='" + HttpContext.Current.Session["UserName"].ToString() + "'";
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);


                if (dt.Rows.Count > 0)
                {
                    gv.DataSource = dt;
                    gv.DataBind();
                }
                else
                {
                    gv.DataSource = dt;
                    gv.DataBind();
                }
                dt.Clear();
                // }

            }
            catch (Exception Ex)
            {
                //Write(Ex.Message.ToString());
            }
        }

        private string CalculateFileSize(double FileInBytes)
        {
            string strSize = "00";
            if (FileInBytes < 1024)
                strSize = FileInBytes + " B";//Byte
            else if (FileInBytes > 1024 & FileInBytes < 1048576)
                strSize = Math.Round((FileInBytes / 1024), 2) + " KB";//Kilobyte
            else if (FileInBytes > 1048576 & FileInBytes < 107341824)
                strSize = Math.Round((FileInBytes / 1024) / 1024, 2) + " MB";//Megabyte
            else if (FileInBytes > 107341824 & FileInBytes < 1099511627776)
                strSize = Math.Round(((FileInBytes / 1024) / 1024) / 1024, 2) + " GB";//Gigabyte
            else
                strSize = Math.Round((((FileInBytes / 1024) / 1024) / 1024) / 1024, 2) + " TB";//Terabyte
            return strSize;
        }

        protected void btnBrowseClick_Click(object sender, EventArgs e)
        {
            string OriginalPath = string.Empty;
            //objTask.Write("btnBrowseClick_Click for Getting files");
            // objTask.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Browse for Getting files");
            if (BrowseFile.HasFile)
            {
                OriginalPath = ExtractFilesPath;
                ExtractFilesPath = ExtractFilesPath + Session["UserName"].ToString() + "\\";
                if (!Directory.Exists(ExtractFilesPath))
                {
                    Directory.CreateDirectory(ExtractFilesPath);
                }
                HttpFileCollection hfcFiles = Request.Files;
                if (hfcFiles.Count > 0)
                {
                    string[,] Files = new string[2, hfcFiles.Count];
                    DataTable dt = objTask.GetAllValidExtension();
                    for (int i = 0; i < hfcFiles.Count; i++)
                    {
                        HttpPostedFile hpfPostedFile = hfcFiles[i];
                        int count = dt.AsEnumerable().Count(row => row.Field<string>("EXTENSION").Equals(Path.GetExtension(hpfPostedFile.FileName.Trim().ToUpper()).Replace(".", "")));
                        if (count > 0)
                        {
                            if (!File.Exists(ExtractFilesPath + hpfPostedFile.FileName.Trim()))
                            {
                                //objTask.Write("Files Name & Path : " + ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                hpfPostedFile.SaveAs(ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                Files[1, i] = "File Saved Successfully";
                            }
                            else
                            {
                                Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                Files[1, i] = "File already exists in the path";
                            }
                        }
                        else
                        {
                            Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                            Files[1, i] = "Invalid Extension";
                        }
                    }
                    if (Files.Length > 0)
                    {
                        string AlertMsg = string.Empty;
                        AlertMsg = "The Selected files are.\\n";
                        AlertMsg = AlertMsg + "*********\\n";
                        int j = 0;
                        for (j = 0; j < Files.GetLength(1); j++)
                        {
                            AlertMsg = AlertMsg + (j + 1) + "." + Files[0, j] + " - " + Files[1, j] + "\\n";
                        }
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + AlertMsg + "');", true);
                    }
                }
                ExtractFilesPath = OriginalPath;
            }
            //objTask.Write("btnBrowseClick_Click Files saved Successfully");
            //objTask.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Browsed Successfully");
            objTask.GetExtractUploadDetails("Extract", gvFiles);
        }

        protected void btnExtract_Click(object sender, EventArgs e)
        {

            lblExtractUploadVal.Text = "";
            //Msg = objTask.Extraction(gvFiles);
            List<List_Files_Details> lstFiles = new List<List_Files_Details>();
            foreach (GridViewRow gvRow in gvFiles.Rows)
            {
                if (((CheckBox)gvRow.FindControl("chkSelect")).Checked)
                {
                    List_Files_Details objFiles = new List_Files_Details();
                    Label lbtn = ((Label)gvRow.FindControl("Lblfilename"));
                    objFiles.FileName = lbtn.Text;
                    lstFiles.Add(objFiles);
                }
            }
            Msg = objTask.Extraction_New(gvFiles);
            DataTable genConfig = objTask.GetGeneralConfig();
            int u_threadCount = 16;
            int u_fWriteCount = 1000;
            string u_Method = "N";
            if (genConfig.Rows.Count > 0)
            {
                DataRow row = genConfig.Rows[0];
                u_threadCount = Convert.ToInt32(row["UPLOAD_T_COUNT"].ToString());
                u_fWriteCount = Convert.ToInt32(row["UPLOAD_TINSERT"].ToString());
                u_Method = row["UPLOAD_METHOD"].ToString();
            }
            if (u_Method == "N")
            {
                Msg = objTask.Upload_New(gvFiles, u_threadCount, u_fWriteCount, lstFiles);
            }

        }
        protected void btnrecon_Click(object sender, EventArgs e)
        {
            Response.Redirect("Reconciliation.aspx");
        }

        protected void gvFiles_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lb = e.Row.FindControl("lbtnFileName") as Label;
               // ScriptManager.GetCurrent(this).RegisterAsyncPostBackControl(lb);
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label tc = (Label)e.Row.FindControl("Lblfilestatus");

                    if (tc.Text.ToString().Trim().Replace("\r\n", "") != "Uploaded")
                    {
                        CheckBox cb = (CheckBox)e.Row.FindControl("chkSelect");
                        LinkButton imgBtn = (LinkButton)e.Row.FindControl("lnkDelete");
                        cb.Enabled = true;
                        imgBtn.Enabled = true;
                    }
                   
                    else if (tc.Text.ToString().Trim().Replace("\r\n", "") == "Uploaded")
                    {
                        CheckBox cb = (CheckBox)e.Row.FindControl("chkSelect");
                        LinkButton imgBtn = (LinkButton)e.Row.FindControl("lnkDelete");
                        cb.Enabled = false;
                        imgBtn.Visible = false;
                    }
                    

                }



            }

        }
        protected void gvFiles_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                //objTask.Write("gvFiles_RowCommand start to View files for Extraction & Upload");
                switch (e.CommandName)
                {
                    case "DeleteFile":
                        {
                            string OriginalPath = ExtractFilesPath;
                            ExtractFilesPath = ExtractFilesPath + Session["UserName"].ToString() + "\\";
                            objTask.Write("ExtractFilesPath : " + ExtractFilesPath);
                            objTask.Write("Button Delete Click event. File Name : " + e.CommandArgument.ToString());
                            
                                if (File.Exists(ExtractFilesPath + e.CommandArgument.ToString()))
                                {
                                    objTask.Write("Button Delete Click event. File Name : " + ExtractFilesPath + e.CommandArgument.ToString());
                                    File.Delete(ExtractFilesPath + e.CommandArgument.ToString());
                                    objTask.GetExtractUploadDetails("Extract", gvFiles);
                                    //objTask.LabelMessage(lblExtractUploadVal, e.CommandArgument.ToString() + " has been Deleted Successfully...!", "S");
                                    objTask.Write("Button Delete Click event. File Name : " + e.CommandArgument.ToString() + "has been Deleted Successfully...!");
                                }
                                else
                                {
                                    //objTask.LabelMessage(lblExtractUploadVal, e.CommandArgument.ToString() + " has been Uploaded Successfully. Hence can't be deleted...!", "");
                                }
                            
                            ExtractFilesPath = OriginalPath;
                            break;
                        }                    

                }

            }
            catch (Exception Ex)
            {
                objTask.Write("Exception : " + Ex.Message.Replace("'", "").Replace(@"\", ""));
                //ShowMsg(Ex.Message.Replace("'", "").Replace(@"\", ""));
            }
        }
    }
}