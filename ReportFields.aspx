    <%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ReportFields.aspx.cs" Inherits="StarRecon.ReportFields"
    MasterPageFile="~/MainMaster.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            function FireServerClick() {
                document.getElementById('tdProgress').style.display = 'inline';
                document.getElementById('<%=btnExport.ClientID %>').click();
            }

            $("#<%= txtStartSettlementDate.ClientID %>").unbind();
            $("#<%= txtStartSettlementDate.ClientID %>").datepicker(
            {
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                onClose: function (selectedDate) {
                    $("#<%= txtEndSettlementDate.ClientID %>").datepicker("option", "minDate", selectedDate);
                }
            });
            //            $("#<%= txtStartSettlementDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
            $("#<%= txtEndSettlementDate.ClientID %>").unbind();
            $("#<%= txtEndSettlementDate.ClientID %>").datepicker(
            {
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                onClose: function (selectedDate) {
                    $("#<%= txtStartSettlementDate.ClientID %>").datepicker("option", "maxDate", selectedDate);
                }
            });
            //            $("#<%= txtEndSettlementDate.ClientID %>").keypress(function (event) { event.preventDefault(); });



            $("#<%= txtStartTransactionDate.ClientID %>").unbind();
            $("#<%= txtStartTransactionDate.ClientID %>").datepicker(
            {
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                onClose: function (selectedDate) {
                    $("#<%= txtEndTransactionDate.ClientID %>").datepicker("option", "minDate", selectedDate);
                }
            });
            //            $("#<%= txtStartTransactionDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
            $("#<%= txtEndTransactionDate.ClientID %>").unbind();
            $("#<%= txtEndTransactionDate.ClientID %>").datepicker(
            {
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                onClose: function (selectedDate) {
                    $("#<%= txtStartTransactionDate.ClientID %>").datepicker("option", "maxDate", selectedDate);
                }
            });
            //            $("#<%= txtEndTransactionDate.ClientID %>").keypress(function (event) { event.preventDefault(); });





            $("#<%= btnExport.ClientID %>").click(function () {

                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlReportFilter.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Report Name.' + '\n';
                    Count++;
                }

                if ($("#<%= ddlRptExport.ClientID %>").val() == null || $("#<%= ddlRptExport.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Select Report Export option.' + '\n';
                    Count++;
                }

                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });

            $("#<%= btnFilter.ClientID %>").click(function () {

                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlReportFilter.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Report Name.' + '\n';
                    Count++;
                }

                /*if ($("#<%= txtStartTransactionDate.ClientID %>").val() == "" || $("#<%= txtEndTransactionDate.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Please select the From Date & To Date.' + '\n';
                Count++;
                }*/


                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });


            $("#<%=chkAllTerminal.ClientID%>").click(function () {
                if ($(this).is(":checked")) {
                    $("#<%=chkTerminalId.ClientID%> input[type=checkbox]").attr("checked", "checked");
                }
                else {
                    $("#<%=chkTerminalId.ClientID%> input[type=checkbox]").removeAttr("checked");
                }
            });

            $("#<%=chkAllBranch.ClientID%>").click(function () {
                if ($(this).is(":checked")) {
                    $("#<%=chkBranch.ClientID%> input[type=checkbox]").attr("checked", "checked");
                }
                else {
                    $("#<%=chkBranch.ClientID%> input[type=checkbox]").removeAttr("checked");
                }
            });

            $("#<%=chkAllMerchantId.ClientID%>").click(function () {
                if ($(this).is(":checked")) {
                    $("#<%=chkMerchantId.ClientID%> input[type=checkbox]").attr("checked", "checked");
                }
                else {
                    $("#<%=chkMerchantId.ClientID%> input[type=checkbox]").removeAttr("checked");
                }
            });

            $("#<%=chkAllchkPosId.ClientID%>").click(function () {
                if ($(this).is(":checked")) {
                    $("#<%=chkPosId.ClientID%> input[type=checkbox]").attr("checked", "checked");
                }
                else {
                    $("#<%=chkPosId.ClientID%> input[type=checkbox]").removeAttr("checked");
                }
            });
        }

        function disableautocompletion(id) {
            var catchControl = document.getElementById(id);
            catchControl.setAttribute("autocomplete", "off");
        }


        


    </script>
    <style type="text/css">
body {
  font-family: 'Roboto', sans-serif;
  background-color: #f9f9f9;
  margin: 0;
  padding: 0;
}

.container {
  max-width: 1200px;
  margin: 20px auto;
  background: #fff;
  padding: 20px;
  border-radius: 8px;
  box-shadow: 0 2px 5px rgba(0, 0, 0, 0.1);
}

h2 {
  font-size: 18px;
  color: #333;
  margin-bottom: 20px;
}

.filter-section {
  display: flex;
  flex-wrap: wrap;
  gap: 20px;
}

.filter-group {
  flex: 1 1 calc(50% - 20px); /* Two columns */
}

label {
  display: block;
  font-size: 14px;
  margin-bottom: 5px;
  color: #555;
}

input,
select {
  width: 100%;
  padding: 8px 10px;
  margin-bottom: 10px;
  border: 1px solid #ccc;
  border-radius: 4px;
  font-size: 14px;
}

button {
  background-color: #007BFF;
  color: #fff;
  padding: 10px 20px;
  border: none;
  border-radius: 5px;
  font-size: 14px;
  cursor: pointer;
}

button:hover {
  background-color: #0056b3;
}
    </style>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table style="height: 100%; width: 100%;">
                <tr style="height: 25%">
                    <td colspan="3">
                        <table width="100%" >
                            <tr>
                                
                                <td align="left">
                                    Report Filter
                                </td>
                                <td align="left">
                                    <asp:DropDownList ID="ddlReportFilter" AutoPostBack="true" runat="server" Width="650px"
                                        CssClass="ddlDropDownSmall" >
                                    </asp:DropDownList>
                                </td>
                                <td style="width: 140px">
                                    <asp:RadioButton ID="rblRptViewer" runat="server" Text="View Report" AutoPostBack="True"
                                        ForeColor="#147594" Font-Bold="true" GroupName="b"  />
                                </td>
                                <td style="width: 120px">
                                    <asp:RadioButton ID="rblRptExport" runat="server" Text="Export to " AutoPostBack="True"
                                        onchange="FireServerClick();" ForeColor="#147594" Font-Bold="true" GroupName="b"
                                         />
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddlRptExport" runat="server" Width="146px" CssClass="ddlDropDownSmall"
                                        Enabled="false" ToolTip="Export Report" AutoPostBack="true">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr style="height: 25%">
                    <td style="height: 60%; width: 25%">
                        <fieldset id="ifsDateFilter" runat="server" style="height: 100px;">
                            <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>Date
                                Filter</b></span></legend>
                            <table style="height: 100%; width: 100%;" id="tblFilter" runat="server">
                                <tr>
                                    <td id="tdSettlementDate" style="width: 40%;" runat="server">
                                        Settlement Date
                                    </td>
                                    <td align="left" style="width: 40%; height: 100%" valign="top">
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:TextBox ID="txtStartSettlementDate" Enabled="false" AutoCompleteType="Disabled"
                                                        onfocus="disableautocompletion(this.id);" runat="server" Width="70px" CssClass="txtReports"
                                                        placeholder="From"></asp:TextBox>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtEndSettlementDate" Enabled="false" AutoCompleteType="Disabled"
                                                        onfocus="disableautocompletion(this.id);" runat="server" Width="70px" CssClass="txtReports"
                                                        placeholder="To"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr style="height: 10%; width: 100%; width: 100%;">
                                    <td id="tdTransactionDate" runat="server">
                                        Transaction Date
                                    </td>
                                    <td align="left" valign="top">
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:TextBox ID="txtStartTransactionDate" Enabled="false" AutoCompleteType="Disabled"
                                                        onfocus="disableautocompletion(this.id);" runat="server" Width="70px" CssClass="txtReports"
                                                        placeholder="From"></asp:TextBox>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtEndTransactionDate" Enabled="false" AutoCompleteType="Disabled"
                                                        onfocus="disableautocompletion(this.id);" runat="server" Width="70px" CssClass="txtReports"
                                                        placeholder="To"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                
                            </table>
                        </fieldset>
                        <fieldset id="fsTextFilter" runat="server" style="height: 200px; width: 370px">
                            <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>Text
                                Filter</b></span></legend>
                            <div id="divtextfilter" style="overflow: auto; border: solid 1px  #2F90AF; align: center;
                                width: 360px; height: 180px;" runat="server">
                                <asp:GridView ID="gvTxnTextFiled" runat="server" AutoGenerateColumns="False" CellPadding="4"
                                    CssClass="mGrid" GridLines="Vertical" ShowHeader="false" Width="320px" Enabled="false">
                                    <Columns>
                                        <asp:BoundField DataField="FIELD_NAME" HeaderText="Field" />
                                        <asp:BoundField DataField="TBL_FIELD" HeaderText="FIELD_NAME">
                        <ItemStyle CssClass="Hide" />
                        <HeaderStyle CssClass="Hide" />
                    </asp:BoundField>
                                        <asp:TemplateField HeaderText="Value">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtFieldValue" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                    runat="server" CssClass="txtManRec" MaxLength="30" Width="255px"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                    <RowStyle CssClass="td" Wrap="true" />
                                    <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                </asp:GridView>
                            </div>
                        </fieldset>
                    </td>
                    <td style="height: 60%; width: 50%">
                        <fieldset id="fsTransactionFilter" runat="server" style="height: 300px;">
                            <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>Transaction
                                Filter</b></span></legend>
                            <table style="height: 100%; width: 100%;" class="mGrid">
                                <tr class="td">
                                    <td align="left" id="tdNetworkName">
                                        Network Name
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddlNetworkName" Enabled="false" CssClass="ddlReports" runat="server">
                                        </asp:DropDownList>
                                    </td>
                                    <td align="left" id="tdCardType">
                                        Card Type
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddlcardtype" Enabled="false" CssClass="ddlReports" runat="server">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr class="alt">
                                    <td align="left" id="tdTransactionType">
                                        Transaction Type
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddlTxnType" Enabled="false" CssClass="ddlReports" runat="server">
                                        </asp:DropDownList>
                                    </td>
                                    <td align="left" id="tdReportGroup">
                                        Report Group
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddlreportgroup" Enabled="false" CssClass="ddlReports" runat="server">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr class="td">
                                    <td align="left" id="tdTransactionNature">
                                        Transaction Nature
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddlTxnNature" Enabled="false" CssClass="ddlReports" runat="server">
                                        </asp:DropDownList>
                                    </td>
                                    <td align="left" id="tdDomInt">
                                        Domestic or International
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddlDomInt" Enabled="false" CssClass="ddlReports" runat="server">
                                            <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                            <asp:ListItem Text="International" Value="I"></asp:ListItem>
                                            <asp:ListItem Text="Domestic" Value="D"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr class="alt">
                                    <td align="left" id="tdResonType">
                                        Reason Type
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddlReasonType" Enabled="false" CssClass="ddlReports" runat="server">
                                        </asp:DropDownList>
                                    </td>
                                    <td align="left" id="tdBIN">
                                        BIN
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddlBin" Enabled="false" CssClass="ddlReports" runat="server">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr class="td">
                                    <td align="left" id="tdReconType">
                                        Recon Type
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddlReconType" Enabled="false" CssClass="ddlReports" runat="server">
                                        </asp:DropDownList>
                                    </td>
                                    <td align="left" id="tdAgentName">
                                        Agent Name
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddlAgent" Enabled="false" 
                                            CssClass="ddlReports" runat="server">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr class="alt">
                                    <td align="left" id="tdDeviceType">
                                        Device Type
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddlDeviceType" Enabled="false" CssClass="ddlReports" runat="server">
                                        </asp:DropDownList>
                                    </td>
                                    <td align="left" id="tdFileType">
                                        File Type
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddlFileType" Enabled="false" CssClass="ddlReports" runat="server">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr class="td">
                                    <td align="left" id="tdAtmType">
                                        ATM Type
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="DdlAtmtype" Enabled="false" CssClass="ddlReports" runat="server">
                                        </asp:DropDownList>
                                    </td>
                                    <td align="left" id="tdDisputeStatus">
                                        Dispute Status
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddlDisputeStatus" Enabled="false" CssClass="ddlReports" runat="server">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr class="alt">
                                    <td id="tdCurrencyCode" align="left">
                                        Currency Code
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddlCurrencyCode" Enabled="false" CssClass="ddlReports" runat="server">
                                        </asp:DropDownList>
                                    </td>
                                    <td id="trBaseEntity" align="left">
                                        Base Entity
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddlBaseentity" Enabled="false" CssClass="ddlReports" runat="server">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                    <td style="height: 60%; width: 25%">
                        <fieldset id="fsNetworkPresentAbs" runat="server" style="height: 150px;">
                            <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>Transaction
                                Present/Absent </b></span></legend>
                            <div id="divNetworkPresentAbs" style="overflow: auto; border: solid 1px  #2F90AF;
                                align: center; width: 320px; height: 135px;" runat="server">
                                <%--<div id="divNetworkPresentAbs" style="overflow: auto; border: solid 1px  #2F90AF;
                                align: center;" runat="server">--%>
                                <asp:GridView ID="gvTxnPresentAbsent" runat="server" AutoGenerateColumns="False"
                                    Enabled="false" Height="58%" Width="100px" CellPadding="4" ShowHeader="false"
                                     CssClass="mGrid" GridLines="Vertical">
                                    <Columns>
                                        <asp:BoundField DataField="ENTITY_ID" HeaderText="EntityId" />
                                        <asp:BoundField DataField="ENTITY_NAME" HeaderText="Entity" />
                                        <asp:TemplateField HeaderText="Status">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlTxnPresentAbsent" runat="server" Width="240px" CssClass="ddlManRec">
                                                    <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                                    <asp:ListItem Text="Present" Value="P"></asp:ListItem>
                                                    <asp:ListItem Text="Absent" Value="A"></asp:ListItem>
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                    <RowStyle CssClass="td" Wrap="true" />
                                    <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                </asp:GridView>
                            </div>
                        </fieldset>
                        <fieldset id="fsResponseCode" runat="server" style="height: 150px;">
                            <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>Response
                                Code </b></span></legend>
                            <div id="divResponseCode" style="overflow: auto; border: solid 1px  #2F90AF; align: center;
                                width: 320px; height: 135px;" runat="server">
                                <%--<div id="divResponseCode" style="overflow: auto; border: solid 1px  #2F90AF;" runat="server">--%>
                                <asp:GridView ID="gvResponseCode" runat="server" AutoGenerateColumns="False" CellPadding="4"
                                    Enabled="false" Width="120px" Height="58%" CssClass="mGrid" ShowHeader="false"
                                     GridLines="Vertical">
                                    <Columns>
                                        <asp:BoundField DataField="ENTITY_ID" HeaderText="EntityId" />
                                        <asp:BoundField DataField="ENTITY_NAME" HeaderText="Entity" />
                                        <asp:TemplateField HeaderText="Type">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlResponseType" AutoPostBack="true" runat="server" Width="80px"
                                                    CssClass="ddlManRec">
                                                    <asp:ListItem Text="None" Value="0"></asp:ListItem>
                                                    <asp:ListItem Text="Good" Value="G"></asp:ListItem>
                                                    <asp:ListItem Text="Bad" Value="B"></asp:ListItem>
                                                    <asp:ListItem Text="Exception" Value="E"></asp:ListItem>
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Code">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtResposeCode" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                    runat="server" CssClass="txtManRec" MaxLength="150" Width="145px"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                    <RowStyle CssClass="td" Wrap="true" />
                                    <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                </asp:GridView>
                            </div>
                        </fieldset>
                    </td>
                </tr>
                <tr style="height: 25%">
                    <td colspan="3">
                        <table style="height: 40%; width: 100%">
                            <tr>
                                <td style="width: 25%">
                                    <fieldset id="fsBranch" runat="server">
                                        <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>Branch
                                        </b></span>
                                            <asp:CheckBox ID="chkAllBranch" Enabled="true" Text=" Select All/UnSelect All" runat="server"
                                                Style="font-size: 11px; color: #2F90AF; font-family: Verdana; font-weight: bold" />
                                        </legend>
                                        <div id="divBranch" style="overflow: auto; border: solid 1px  #2F90AF; height: 100px;
                                            align: Left; text-align: left" runat="server">
                                            <asp:CheckBoxList ID="chkBranch" AutoPostBack="true" RepeatColumns="1" Enabled="false"
                                                Style="height: 100px"
                                                 runat="server">
                                            </asp:CheckBoxList>
                                        </div>
                                    </fieldset>
                                </td>
                                <td style="width: 25%">
                                    <fieldset id="fsTerminalId" runat="server">
                                        <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>Terminal
                                            Id </b></span>
                                            <asp:CheckBox ID="chkAllTerminal" Enabled="true" Text=" Select All/UnSelect All"
                                                runat="server" Style="font-size: 11px; color: #2F90AF; font-family: Verdana;
                                                font-weight: bold" />
                                        </legend>
                                        <div id="divTerminalId" style="overflow: auto; border: solid 1px  #2F90AF; height: 100px;
                                            align: center;" runat="server">
                                            <asp:CheckBoxList ID="chkTerminalId" RepeatColumns="3" Enabled="false" Style="height: 130px"
                                                runat="server">
                                            </asp:CheckBoxList>
                                        </div>
                                    </fieldset>
                                </td>
                                <td style="width: 25%">
                                    <fieldset id="fsMerchantId" runat="server">
                                        <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>Merchant
                                            Id </b></span>
                                            <asp:CheckBox ID="chkAllMerchantId" Enabled="true" Text=" Select All/UnSelect All"
                                                runat="server" Style="font-size: 11px; color: #2F90AF; font-family: Verdana;
                                                font-weight: bold" />
                                        </legend>
                                        <div id="divMerchantId" style="overflow: auto; border: solid 1px  #2F90AF; height: 100px;
                                            align: center;" runat="server">
                                            <asp:CheckBoxList ID="chkMerchantId" AutoPostBack="true" RepeatColumns="1" Enabled="false"
                                                Style="height: 130px" runat="server" >
                                            </asp:CheckBoxList>
                                        </div>
                                    </fieldset>
                                </td>
                                <td style="width: 25%">
                                    <fieldset id="fsPosId" runat="server">
                                        <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>Pos Id
                                        </b></span>
                                            <asp:CheckBox ID="chkAllchkPosId" Enabled="true" Text=" Select All/UnSelect All"
                                                runat="server" Style="font-size: 11px; color: #2F90AF; font-family: Verdana;
                                                font-weight: bold" />
                                        </legend>
                                        <div id="divPosId" style="overflow: auto; border: solid 1px  #2F90AF; height: 100px;
                                            align: center;" runat="server">
                                            <asp:CheckBoxList ID="chkPosId" RepeatColumns="3" Enabled="false" Style="height: 130px"
                                                runat="server">
                                            </asp:CheckBoxList>
                                        </div>
                                    </fieldset>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr style="height: 25%">
                    <td>
                    <asp:Button ID="Btnterminaldet" runat="server" Text="Get Terminal Details" 
                            AutoPostBack="true" CssClass="redbtn" BackColor="Transparent" BorderStyle="None"
                            BorderColor="Transparent" />
                    </td>
                    <td colspan="2">
                        <asp:Button ID="btnFilter" runat="server" Text="Filter" 
                            AutoPostBack="true" CssClass="bluebtn" BackColor="Transparent" BorderStyle="None"
                            BorderColor="Transparent" />
                        <asp:Button ID="btnExport" runat="server" Text="Export" 
                            AutoPostBack="true" CssClass="bluebtn" BackColor="Transparent" BorderStyle="None"
                            BorderColor="Transparent" />
                        <asp:Button ID="btnClearInt"  runat="server" Text="Clear"
                            Enabled="false" CssClass="redbtnbig" BackColor="transparent" BorderStyle="None"
                            BorderColor="transparent" Height="26px" Width="80px" />
                    </td>
                </tr>
                <tr style="display: none;" id="tdProgress">
                    <td colspan="3">
                        <img src="Images/HorizandalProgress.gif" alt="Progress" />
                    </td>
                </tr>
            </table>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExport"></asp:PostBackTrigger>
            <%--       <asp:AsyncPostBackTrigger ControlID="btnFilter" EventName="btnFilter_Click" />--%>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
