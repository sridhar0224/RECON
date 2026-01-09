<%@ Page Title="" Language="C#" MasterPageFile="~/MainMaster.Master" AutoEventWireup="true" CodeBehind="ReconReport.aspx.cs" Inherits="Sample.ReconReport" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<style>

/* ==================================================
   GLOBAL RESET & BOX MODEL
================================================== */
*, *::before, *::after {
    box-sizing: border-box;
}

body {
    margin: 0;
    font-family: 'Segoe UI', Tahoma, Arial, sans-serif;
    background: #f3f6fb;
}

/* ==================================================
   MAIN CONTAINER
================================================== */
.container {
    max-width: 1300px;
    margin: 20px auto;
    background: #ffffff;
    padding: 24px;
    border-radius: 14px;
    box-shadow: 0 8px 24px rgba(0,0,0,0.08);
    overflow: visible;
}

/* ==================================================
   SECTION / ACCORDION
================================================== */
.form-section {
    background: #fafbff;
    border-radius: 12px;
    padding: 16px 20px;
    margin-bottom: 18px;
    box-shadow: 0 3px 10px rgba(0,0,0,0.05);
}

.form-section h3 {
    margin: 0;
    font-size: 16px;
    font-weight: 600;
    color: #2c3e50;
    display: flex;
    justify-content: space-between;
    align-items: center;
    cursor: pointer;
}
.date-input {
    width: 100%;
    padding: 8px 38px 8px 12px;
    border-radius: 8px;
    border: 1px solid #dfe6f1;
    font-size: 14px;
    background-color: #ffffff;
}
.toggle-icon {
    transition: transform 0.3s ease;
}

.form-section.expanded .toggle-icon {
    transform: rotate(90deg);
}

/* ==================================================
   COLLAPSE CONTENT
================================================== */
.collapse-content {
    max-height: 0;
    overflow: hidden;
    transition: max-height 0.35s ease;
}

/* ==================================================
   FORM GRID (FILTERS)
================================================== */
.form-row {
    display: grid;
    grid-template-columns: repeat(4, calc((100% - 60px) / 4));
    gap: 20px;
    margin-top: 16px;
    width: 100%;
}

.form-group {
    min-width: 0;
    padding-left: 6px;
}

/* ==================================================
   LABELS
================================================== */
.form-group label {
    display: block;
    font-size: 13px;
    font-weight: 600;
    color: #555;
    margin-bottom: 6px;
    padding-left: 4px;
    white-space: normal;
}

/* ==================================================
   INPUTS & DROPDOWNS
================================================== */
input,
select {
    display: block;
    width: 100%;
    max-width: 100%;
    min-width: 0;
    padding: 8px 38px 8px 12px;
    border-radius: 8px;
    border: 1px solid #dfe6f1;
    background-color: #ffffff;
    font-size: 14px;
}

/* ==================================================
   TRANSACTION PRESENCE – GRIDVIEW
================================================== */
.gridview {
    width: 100%;
    border-collapse: collapse;
    margin-top: 12px;
    table-layout: fixed;
}

.gridview th {
    background-color: #5b7cfa;   /* unified blue */
    color: #ffffff;
    padding: 12px 14px;
    font-size: 13px;
    font-weight: 600;
    text-align: left;
    border-bottom: none;
}

.gridview td {
    padding: 14px;
    vertical-align: middle;
    font-size: 14px;
}

/* ENTITY column */
.gridview th:first-child,
.gridview td:first-child {
    width: 30%;
    font-weight: 600;
}

/* ENTITY cell text (NOT header) */
.gridview td:first-child {
    color: #1f3fd8;
}

/* STATUS column */
.gridview th:last-child,
.gridview td:last-child {
      text-align: center;
}

.gridview td:last-child {
    display: flex;
    align-items: center;
    justify-content: center;
}
.gridview tr:nth-child(even) td {
    background: #fafbff;
}
/* ==================================================
   TOGGLE GROUP – FULL WIDTH, EQUAL SEGMENTS
================================================== */
.toggle-wrapper {
    width: 100%;
    display: flex;
    justify-content: center;
}

.toggle-group {
    display: grid;
    grid-template-columns: repeat(3, 1fr); /* equal width */
    width: 100%;
    max-width: 420px;
    background: #f1f4fb;
    border-radius: 26px;
    padding: 4px;
}

/* Base toggle button */
.toggle-btn {
    text-align: center;
    padding: 10px 0;
    border-radius: 22px;
    font-size: 13px;
    font-weight: 600;
    cursor: pointer;
    user-select: none;
    transition: all 0.25s ease;
    color: #444;
    outline: none;
}

/* Keyboard focus */
.toggle-btn:focus {
    box-shadow: 0 0 0 3px rgba(91,124,250,0.35);
}

/* ==================================================
   COLOR SEMANTICS
================================================== */

/* NONE */
.toggle-btn.none.active {
    background: #5b7cfa;
    color: #ffffff;
}

/* PRESENT */
.toggle-btn.present.active {
    background: #28a745;
    color: #ffffff;
}

/* ABSENT */
.toggle-btn.absent.active {
    background: #dc3545;
    color: #ffffff;
}

/* Hover */
.toggle-btn:hover {
    background: rgba(0,0,0,0.05);
}

/* ===============================
   ACTION BAR – FINAL (SINGLE ROW)
================================ */
.actions {
    display: flex;
    justify-content: center;
    align-items: center;
    gap: 14px;
    margin-top: 26px;

    flex-wrap: nowrap;       /* 🔴 force single row */
    white-space: nowrap;
}

/* ===============================
   BUTTONS
================================ */
.export-btn,
.cancel-btn {
    width: 120px;            /* 🔴 fixed width */
    min-width: 120px;
    padding: 10px 22px;
    border-radius: 10px;
    font-size: 14px;
    font-weight: 600;
    cursor: pointer;
    transition: all 0.2s ease;
    outline: none;
    background: transparent;
}

/* Export – Outline Primary */
.export-btn {
    color: #4c6ef5;
    border: 2px solid #4c6ef5;
}

.export-btn:hover {
    background: #4c6ef5;
    color: #ffffff;
    box-shadow: 0 6px 14px rgba(76,110,245,0.3);
}

/* Clear – Subtle */
.cancel-btn {
    color: #6c757d;
    border: 2px solid #dee2e6;
}

.cancel-btn:hover {
    background: #f1f3f5;
}

/* Keyboard focus */
.export-btn:focus,
.cancel-btn:focus {
    box-shadow: 0 0 0 3px rgba(76,110,245,0.35);
}

/* ===============================
   EXPORT FORMAT DROPDOWN
================================ */
.dropdown1 {
    width: 180px;            /* 🔴 fixed width */
    min-width: 180px;
    padding: 10px 36px 10px 14px;
    border-radius: 10px;
    border: 2px solid #dee2e6;
    font-size: 14px;
    background: #ffffff;
    cursor: pointer;
    transition: all 0.2s ease;
}

.dropdown1:hover {
    border-color: #adb5bd;
}

.dropdown1:focus {
    border-color: #4c6ef5;
    box-shadow: 0 0 0 3px rgba(76,110,245,0.25);
}


.dropdown2 {
    width: 100%;            /* 🔴 fixed width */
    min-width: 180px;
    padding: 10px 36px 10px 14px;
    border-radius: 10px;
    border: 2px solid #dee2e6;
    font-size: 14px;
    background: #ffffff;
    cursor: pointer;
    transition: all 0.2s ease;
}

.dropdown2:hover {
    border-color: #adb5bd;
}

.dropdown2:focus {
    border-color: #4c6ef5;
    box-shadow: 0 0 0 3px rgba(76,110,245,0.25);
}



/* ==================================================
   RESPONSIVE SAFETY
================================================== */
@media (max-width: 1200px) {
    .form-row {
        grid-template-columns: repeat(3, calc((100% - 40px) / 3));
    }
}

@media (max-width: 900px) {
    .form-row {
        grid-template-columns: repeat(2, calc((100% - 20px) / 2));
    }
}



.modern-alert {
    position: fixed;
    inset: 0;
    background: rgba(0,0,0,0.45);
    display: flex;
    align-items: center;
    justify-content: center;
    z-index: 9999;
}

.modern-alert.hidden {
    display: none;
}

.alert-box {
    background: #ffffff;
    border-radius: 14px;
    width: 420px;
    padding: 26px;
    text-align: center;
    box-shadow: 0 12px 35px rgba(0,0,0,0.25);
    animation: pop 0.25s ease;
}

@keyframes pop {
    from { transform: scale(0.9); opacity: 0; }
    to   { transform: scale(1); opacity: 1; }
}

.alert-icon {
    font-size: 36px;
    margin-bottom: 12px;
}

.alert-text {
    font-size: 15px;
    color: #333;
    margin-bottom: 22px;
    line-height: 1.5;
}

.alert-btn {
    padding: 10px 28px;
    border-radius: 22px;
    border: none;
    background: linear-gradient(135deg,#007bff,#4da3ff);
    color: #fff;
    font-size: 14px;
    font-weight: 600;
    cursor: pointer;
}

.processing-overlay {
    position: fixed;
    inset: 0;
    background: rgba(255,255,255,0.85);
    display: flex;
    align-items: center;
    justify-content: center;
    z-index: 10000;
}

.processing-overlay.hidden {
    display: none;
}

.processing-box {
    background: #ffffff;
    padding: 28px 36px;
    border-radius: 16px;
    box-shadow: 0 12px 30px rgba(0,0,0,0.18);
    text-align: center;
    min-width: 260px;
}

/* Spinner */
.spinner {
    width: 42px;
    height: 42px;
    border: 4px solid #e3e6f0;
    border-top-color: #4c6ef5;
    border-radius: 50%;
    animation: spin 0.9s linear infinite;
    margin: 0 auto 16px;
}

@keyframes spin {
    to { transform: rotate(360deg); }
}

.processing-text {
    font-size: 14px;
    font-weight: 600;
    color: #333;
    line-height: 1.5;
}


</style>

<script>
    function onExportClick() {

        var format = document.getElementById("<%= ddlExportFormat.ClientID %>").value;
        if (format === "") {
            alert("Please select export format");
            return false;
        }

        showProcessing();

        // Safety fallback (in case iframe event fails)
        setTimeout(hideProcessing, 15000);

        return true;
    }

    function showProcessing() {
        document.getElementById("processingOverlay").style.display = "flex";
    }

    function hideProcessing() {
        document.getElementById("processingOverlay").style.display = "none";
    }

    // Hide loader when iframe finishes loading response
    window.onload = function () {
        var iframe = document.getElementById("downloadFrame");
        if (iframe) {
            iframe.onload = function () {
                hideProcessing();
            };
        }
    };
</script>




    <script>
        function showAlert(message) {
            document.getElementById("alertMessage").innerText = message;
            document.getElementById("modernAlert").classList.remove("hidden");
        }

        function closeAlert() {
            document.getElementById("modernAlert").classList.add("hidden");
        }
    </script>

<script>
    function toggleSection(header) {
        var section = header.parentElement;
        var content = header.nextElementSibling;

        if (section.classList.contains("expanded")) {
            content.style.maxHeight = "0px";
            section.classList.remove("expanded");
        } else {
            content.style.maxHeight = content.scrollHeight + "px";
            section.classList.add("expanded");
        }
    }

    function setToggle(el, value) {

        var group = el.closest(".toggle-group");
        var buttons = group.querySelectorAll(".toggle-btn");

        // UI state
        buttons.forEach(b => {
            b.classList.remove("active");
            b.setAttribute("aria-checked", "false");
        });

        el.classList.add("active");
        el.setAttribute("aria-checked", "true");

        // 🔴 Update hidden field
        var hidden = group.parentElement.querySelector("input[type='hidden']");
        hidden.value = value;
    }

    function handleToggleKey(e, el, value) {
        if (e.key === "Enter" || e.key === " ") {
            e.preventDefault();
            setToggle(el, value);
        }
    }

    function validateExport() {
        var f = document.getElementById("<%= ddlExportFormat.ClientID %>").value;
        if (!f) {
            alert("Please select export format");
            return false;
        }
        return true;
    }
</script>

        <script>
            // Set the max attribute to today's date
            window.onload = function () {
                var today = new Date();
                var maxDate = today.toISOString().split('T')[0];
                document.getElementById("<%= txtStartTransactionDate.ClientID %>").setAttribute("max", maxDate);
            document.getElementById("<%= txtEndTransactionDate.ClientID %>").setAttribute("max", maxDate);
        };
        // Validate To Date >= From Date
        function validateDates() {
            var fromDate = document.getElementById("<%= txtStartTransactionDate.ClientID %>").value;
            var toDate = document.getElementById("<%= txtEndTransactionDate.ClientID %>").value;

                if (fromDate && toDate && new Date(fromDate) > new Date(toDate)) {
                    alert("To Date cannot be earlier than From Date.");
                    return false;
                }
                return true;
            }
        </script>
    <div class="form-section">
    <label for="ddlReportName">Report Name:</label>
    <asp:DropDownList ID="ddlReportFilter" runat="server" CssClass="dropdown2"></asp:DropDownList>
</div>    

        <div class="form-section">
            <h3 onclick="toggleSection(this)">Date Filter <span class="toggle-icon">▶</span>
            </h3>

            <div class="collapse-content">
                <div class="form-row">
                    <div class="form-group">
                        <label>Settlement From Date</label>
                            <asp:TextBox ID="txtStartSettlementDate" type="date"  CssClass="date-input" runat="server" placeholder="From Date" onfocus="this.type='date'; this.setAttribute('pattern', '\d{2}-[A-Za-z]{3}-\d{2}')"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label>Settlement To Date</label>
                        <asp:TextBox ID="txtEndSettlementDate" type="date"  CssClass="date-input" runat="server" placeholder="To Date" onfocus="this.type='date'; this.setAttribute('pattern', '\d{2}-[A-Za-z]{3}-\d{2}')"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label>Transaction From Date</label>
                        <asp:TextBox ID="txtStartTransactionDate" type="date" CssClass="date-input" runat="server" placeholder="From Date" onfocus="this.type='date'; this.setAttribute('pattern', '\d{2}-[A-Za-z]{3}-\d{2}')"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label>Transaction To Date</label>
                        <asp:TextBox ID="txtEndTransactionDate" type="date" CssClass="date-input" runat="server" placeholder="To Date" onfocus="this.type='date'; this.setAttribute('pattern', '\d{2}-[A-Za-z]{3}-\d{2}')"></asp:TextBox>
                    </div>
                </div>
            </div>
        </div>
        <div class="form-section collapsed">
            <h3 onclick="toggleSection(this)">Transaction Filter <span class="toggle-icon">▶</span>
            </h3>

            <div class="collapse-content">
                <div class="form-row">

                    <div class="form-group">
                        <label>Network Name</label>
                        <asp:DropDownList ID="ddlNetworkName" runat="server" />
                    </div>

                    <div class="form-group">
                        <label>Transaction Type</label>
                        <asp:DropDownList ID="ddlTxnType" runat="server" />
                    </div>

                    <div class="form-group">
                        <label>Transaction Nature</label>
                        <asp:DropDownList ID="ddlTxnNature" runat="server" />
                    </div>

                    <div class="form-group">
                        <label>Device Type</label>
                        <asp:DropDownList ID="ddlDeviceType" runat="server" />
                    </div>

                    <div class="form-group">
                        <label>File Category</label>
                        <asp:DropDownList ID="ddlFileType" runat="server" />
                    </div>

                    <div class="form-group">
                        <label>Core Entity</label>
                        <asp:DropDownList ID="ddlBaseentity" runat="server" />
                    </div>

                </div>
            </div>
        </div>
        <div class="form-section collapsed">
            <h3 onclick="toggleSection(this)">Transaction Presence <span class="toggle-icon">▶</span>
            </h3>

            <div class="collapse-content">

                <asp:GridView ID="GridViewEntities" runat="server"
                    AutoGenerateColumns="False" CssClass="gridview" DataKeyNames="ENTITY_NAME">

                    <Columns>

                        <asp:BoundField DataField="ENTITY_NAME" HeaderText="Entity" />

                        <asp:TemplateField HeaderText="Status">
    <ItemTemplate>

        <!-- Hidden field to store selected value -->
        <asp:HiddenField
            ID="hfPresenceStatus"
            runat="server"
            Value='<%# Eval("PRESENCE_STATUS") %>' />

        <div class="toggle-group" role="radiogroup">

            <span class='toggle-btn none <%# Eval("PRESENCE_STATUS").ToString()=="N"?"active":"" %>'
                  role="radio"
                  tabindex="0"
                  aria-checked='<%# Eval("PRESENCE_STATUS").ToString()=="N" %>'
                  onclick="setToggle(this,'N')"
                  onkeydown="handleToggleKey(event,this,'N')">
                None
            </span>

            <span class='toggle-btn present <%# Eval("PRESENCE_STATUS").ToString()=="P"?"active":"" %>'
                  role="radio"
                  tabindex="0"
                  aria-checked='<%# Eval("PRESENCE_STATUS").ToString()=="P" %>'
                  onclick="setToggle(this,'P')"
                  onkeydown="handleToggleKey(event,this,'P')">
                Present
            </span>

            <span class='toggle-btn absent <%# Eval("PRESENCE_STATUS").ToString()=="A"?"active":"" %>'
                  role="radio"
                  tabindex="0"
                  aria-checked='<%# Eval("PRESENCE_STATUS").ToString()=="A" %>'
                  onclick="setToggle(this,'A')"
                  onkeydown="handleToggleKey(event,this,'A')">
                Absent
            </span>

        </div>

    </ItemTemplate>
</asp:TemplateField>


                    </Columns>

                </asp:GridView>

            </div>
        </div>
        <div class="actions">
            <iframe id="downloadFrame"
        name="downloadFrame"
        style="display:none;"></iframe>
            <asp:DropDownList ID="ddlExportFormat" runat="server"
                CssClass="dropdown1">
                <asp:ListItem Text="Select Format" Value="" />
                <asp:ListItem Text="Excel (.xlsx)" Value="EXCEL" />
                <asp:ListItem Text="PDF (.pdf)" Value="PDF" />
            </asp:DropDownList>

            <asp:Button ID="btnExport" runat="server"
                Text="Export"
                CssClass="export-btn"
                OnClientClick="return onExportClick();" OnClick="btnExport_Click" Target="downloadFrame" />

            <asp:Button ID="btnClearInt" runat="server"
                Text="Clear"
                CssClass="cancel-btn" />

        </div>

    <div id="modernAlert" class="modern-alert hidden">
    <div class="alert-box">
        <div class="alert-icon">⚠️</div>
        <div class="alert-text" id="alertMessage"></div>
        <button class="alert-btn" onclick="closeAlert()">OK</button>
    </div>
</div>

    <div id="processingOverlay" class="processing-overlay hidden">
    <div class="processing-box">
        <div class="spinner"></div>
        <div class="processing-text">
            Report generation is in progress. Please wait…<br />
        </div>
    </div>
</div>
</asp:Content>
