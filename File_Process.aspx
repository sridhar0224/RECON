<%@ Page Title="" Language="C#" MasterPageFile="~/MainMaster.Master" AutoEventWireup="true" CodeBehind="File_Process.aspx.cs" Inherits="Sample.File_Process" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script type="text/javascript">
    function Search_Gridview(strKey) {
        var strGV = '<%= gvFiles.ClientID %>'
        var strData = strKey.value.toLowerCase().split(" ");
        var tblData = document.getElementById(strGV);

        var rowData;
        for (var i = 1; i < tblData.rows.length; i++) {
            rowData = tblData.rows[i].innerHTML;
            var styleDisplay = 'none';
            for (var j = 0; j < strData.length; j++) {
                if (rowData.toLowerCase().indexOf(strData[j]) >= 0)
                    styleDisplay = '';
                else {
                    styleDisplay = 'none';
                    break;
                }
            }
            tblData.rows[i].style.display = styleDisplay;
        }
    }    
    </script>
    <script type="text/javascript">
        function FireServerClick() {
            document.getElementById('tdProgress').style.display = 'inline';
            document.getElementById('<%=btnBrowseClick.ClientID %>').click();
        }
    </script>
    <script type="text/javascript">
        function SelectAll(headerCheckBox) {
            //Get the reference of GridView.
            var GridView = headerCheckBox.parentNode.parentNode.parentNode;

            //Loop through all GridView Rows except first row.
            for (var i = 1; i < GridView.rows.length; i++) {
                //Reference the CheckBox.
                var checkBox = GridView.rows[i].cells[0].getElementsByTagName("input")[0];
                checkBox.checked = headerCheckBox.checked;
            }
        }

        function SelectOne(chk) {
            //Get the reference of GridView.
            var grid = chk.parentNode.parentNode.parentNode;

            //Reference the Header CheckBox.
            var headerCheckBox = grid.rows[0].cells[0].getElementsByTagName("input")[0];

            var checked = true;

            //Loop through all GridView Rows.
            for (var i = 1; i < grid.rows.length; i++) {
                //Reference the CheckBox.
                var checkBox = grid.rows[i].cells[0].getElementsByTagName("input")[0];
                if (!checkBox.checked) {
                    checked = false;
                    break;
                }
            }

            headerCheckBox.checked = checked;
        };
    </script>  

    <table style="display: none;">
        <tr>
            <td>
                <asp:Button ID="btnDummy" runat="server" Text="abc"  />
            </td>
        </tr>
    </table>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" >
        <ContentTemplate>
            <table cellpadding="0" cellspacing="0" border="0" align="center" width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="lblExtractUploadVal" runat="server" Text="" CssClass="lbl" Font-Bold="True"
                            Font-Size="13pt"></asp:Label>
                    </td>
                </tr>
            </table>
            <table bgcolor="#ffffff" border="0" cellpadding="5" cellspacing="5" style="width: 100%;
                height: 95%;">
                <tbody>
                    <tr>

                        <td>
                            <table class="ContainerWrapper" border="0px solid #000001;" cellpadding="2" cellspacing="0"
                                width="100%">
                                <tr>
                                                                  <td align="right">
                                    <asp:Button ID="btnrecon" runat="server" BackColor="Transparent" BorderColor="Transparent"
BorderStyle="None" class="submit-btn" Text="Reconciliation" ToolTip="Reconciliation" OnClick="btnrecon_Click" />
                              </td>
                                </tr>
                                    <tr class="ContainerHeader">
                                        <td align="center">
                                            <label class="webpage-name-label">File Upload Process</label>
                                        
                                        </td>
                                    
                                    </tr>
                                <tr>
                                    <td class="ContainerMargin">
                                        <table class="Container" cellpadding="0" cellspacing="4" width="100%" border="0">
                                            <tr>
                                                <td style="height: 100%; width: 20%;">
                                                   
                                                </td>
                                                
                                                <td style="height: 100%; width: 38%;">
                                                    <table bgcolor="#ffffff" border="0" cellpadding="0" cellspacing="0" style="height: 100%;
                                                        width: 100%;">
                                                        <tbody>
                                                            <tr>
                                                                
                                                                <td align="left"  width="100%" style="vertical-align: top;">
                                                                    <div class="subTitle">
                                                                        Select File(s) :
                                                                        <asp:FileUpload ID="BrowseFile" runat="server" multiple="true" Font-Names="Verdana"
                                                                        Font-Size="11px" Width="150px" size="65" onchange="FireServerClick();"  />
                                                                    <asp:Button ID="btnBrowseClick" runat="server" Style="display: none;"  OnClick="btnBrowseClick_Click"/></div>
                                                                </td>
                                                               <td align="left" style="vertical-align: middle;" width="100%">
                                                                    
                                                                </td> 
                                                            </tr>
                                                            <tr>                                                                
                                                                                                                               
                                                            </tr>                                                            
                                                        </tbody>
                                                    </table>
                                                </td>
                                               
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table class="ContainerWrapper" border="0" cellpadding="2" cellspacing="0" width="100%">
                                 <tr></tr>
                                
                                <tr></tr>
                                <tr class="ContainerHeader">
                                    
                                </tr>
                                <tr>
                                    <td class="ContainerMargin">
                                        <asp:HiddenField ID="hdRefereshGrid" runat="server" />
                                        <table class="Container" id="tblGrid" runat="server" cellpadding="0" cellspacing="0"
                                            width="100%" border="0">
                                            <tr>
                                                <td >
    <asp:Label ID="Label1" runat="server" Text="List of Processed/Not Processed Files"></asp:Label>
    
</td>
                                                                                <td align="right">
                                            <asp:Label ID="Lblsearch" class="search-label" Text="Search" runat="server"></asp:Label>
<asp:TextBox ID="txtSearch" runat="server"  onkeyup="Search_Gridview(this)" class="search-input" placeholder="Enter search term"></asp:TextBox>
</td></tr>
                                            <tr>
                                                <td colspan="10">
                                                    <div style="height: 350px; overflow: auto;">
                                                    <asp:GridView ID="gvFiles" runat="server"  EmptyDataText = "No files uploaded" AutoGenerateColumns="false" CssClass="gridview" ShowHeaderWhenEmpty="true"  OnRowDataBound="gvFiles_RowDataBound" OnRowCommand="gvFiles_RowCommand">



    <Columns>
        <asp:TemplateField HeaderText="Select file" >
            <HeaderTemplate>
                <asp:CheckBox ID="chkAll" runat="server" onclick="SelectAll(this)"  />
                <label for="chkAll">All files</label>
            </HeaderTemplate>
              <ItemTemplate>
                 <asp:CheckBox ID="chkSelect" ToolTip="Select file to process" class="custom-checkbox" runat="server" />         
              </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="File Name">
            <ItemTemplate>
                <asp:Label ID="Lblfilename" for="chkSelect" runat="server"  Text='<%#Eval("FileName") %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>        
        <asp:TemplateField HeaderText="File Size">
            <ItemTemplate>
                <asp:Label ID="Lblfilesize" runat="server"  Text='<%#Eval("Size") %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Total Count">
            <ItemTemplate>
                <asp:Label ID="lbluploadcount" runat="server"  Text='<%#Eval("TotalCount") %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Uploaded Count">
            <ItemTemplate>
                <asp:Label ID="lbluploadupl" runat="server"  Text='<%#Eval("SuccessCount") %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>
         <asp:TemplateField HeaderText="Rejected Count">
            <ItemTemplate>
                <asp:Label ID="lbluploadrej" runat="server"  Text='<%#Eval("RejectedCount") %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="File Status">
            <ItemTemplate>
                <asp:Label ID="Lblfilestatus" runat="server"  Text='<%#Eval("STATUS") %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField> 

        <asp:TemplateField HeaderText="Delete">
            <ItemTemplate>
                <asp:LinkButton ID = "lnkDelete" CssClass="delete-btn" Text = "Delete" CommandName="DeleteFile"  runat = "server" CommandArgument = '<%# Eval("FileName") %>'   />
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
    <EmptyDataTemplate>
        <div align="center">No records found.</div>
    </EmptyDataTemplate>
                       <PagerStyle HorizontalAlign = "Center" CssClass = "GridPager" />
</asp:GridView>                                                        
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr class="GridFooter">
                                                <td colspan="10">
                                                    <div style="float: left">
                                                        Total Files:
                                                        <%= gvFiles.Rows.Count%>
                                                    </div>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr style="display: none;">
                                    <td colspan="3">
                                        <table cellpadding="0" cellspacing="9" width="100%" border="0">
                                            <tr>
                                                <td style="width: 100px; text-align: left;">
                                                    Progress
                                                </td>
                                                <td style="width: auto">
                                                    <table cellpadding="0" cellspacing="0" width="100%">
                                                        <tr>
                                                            <td align="left">
                                                                <div id="dvProgressContainer" style="border: 2px solid #2F90AF;">
                                                                    <div id="dvProgress">
                                                                    </div>
                                                                </div>
                                                            </td>
                                                            <td>
                                                                <div id="dvProgressPrcent">
                                                                    0%
                                                                </div>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: left">
                                                    Download Bytes
                                                </td>
                                                <td align="right">
                                                    <div id="dvDownload">
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: left">
                                                    File Name
                                                </td>
                                                <td align="right">
                                                    <div id="dvFileName">
                                                    </div>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr style="display: none;" id="tdProgress">
                                    <td colspan="3">
                                        <img src="Images/HorizandalProgress.gif" alt="Progress" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr align="center">
                        <td style="height: 5%; width: 100%;" align="center">
                            <asp:Button ID="btnExtract" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                BorderStyle="None" class="submit-btn" Text="Upload" ToolTip="Upload" OnClick="btnExtract_Click" />
                                                
                            <asp:Button ID="btnCancel" runat="server" Text="Cancel" class="cancel-btn" 
                                 ></asp:Button>
                        </td>
                    </tr>
                </tbody>
            </table>
<%--            <ajaxToolkit:ModalPopupExtender ID="ModalPopupViewFile" runat="server" TargetControlID="tdLeft"
                PopupControlID="PnlFileContent" CancelControlID="imgbtnCancel" BackgroundCssClass="modalBackground">
            </ajaxToolkit:ModalPopupExtender>--%>
            <asp:Panel ID="PnlFileContent" runat="server" BackColor="White" Height="500" Width="800px"
                Style="display: none">
                <table width="100%" style="width: 100%; height: 100%; border: 2px solid #247F9A;"
                    cellpadding="0" cellspacing="0">
                    <tr style="width: 100%; height: 5%; background-color: #247F9A;">
                        <td align="left">
                            &nbsp;&nbsp;&nbsp;<asp:Label ID="lblFileNameCaption" runat="server" CssClass="lbl"></asp:Label>
                        </td>
                        <td align="right">
                            <asp:ImageButton ID="imgbtnCancel" runat="server" AlternateText="Close" ImageUrl="~/Images/Close.png" />
                        </td>
                    </tr>
                    <%--  <tr style="background-color: #247F9A; width: 100%; height: 95%;">--%>
                    <tr style="background-color: #247F9A; width: 100%; height: 95%;">
                        <td colspan="3">
                            <asp:TextBox ID="txtFileContent" EnableViewState="false" Wrap="false" runat="server"
                                Height="460" Width="800px" TextMode="MultiLine"></asp:TextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnBrowseClick" />
            <asp:AsyncPostBackTrigger ControlID="gvFiles" />
        </Triggers>
    </asp:UpdatePanel>
    <asp:HiddenField ID="hfFilePath" runat="server" />
</asp:Content>
