<%@ Page Title="" Language="C#" MasterPageFile="~/MainMaster.Master" AutoEventWireup="true" CodeBehind="Reconciliation.aspx.cs" Inherits="Sample.Reconciliation" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <link href="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css" rel="stylesheet" />
    <script src="https://code.jquery.com/jquery-3.5.1.min.js"></script>
    <script src="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/js/bootstrap.bundle.min.js"></script>
   <script type="text/javascript">
       // Show confirmation modal
       function showConfirmationModal() {
           $('#confirmationModal').modal('show');
       }

       // Trigger backend process after confirmation
       function confirmAction() {
           $('#confirmationModal').modal('hide'); // Close the modal
           document.getElementById('<%= btnSubmit.ClientID %>').click(); // Trigger backend button click
       }
   </script>

    <script type="text/javascript">
        function validateDropdown() {
            // Get the dropdown element
            var dropdown = document.getElementById('<%= ddlreconcile.ClientID %>');

            // Check if the selected value is the default (e.g., "0")
            if (dropdown.value === "0") {
                alert("Please select a valid option from the dropdown.");
                return false; // Prevent form submission
            }

            return true; // Allow form submission
        }
    </script>

    <style>
    /* General Page Styles */
    body {
        font-family: Arial, sans-serif;
        background-color: #ffffff;
        color: #333;
        margin: 0;
        padding: 0;
    }

    .container {
        width: 60%;
        margin: 30px auto;
        padding: 20px;
        background-color: #fdfafa;
        border-radius: 8px;
        box-shadow: 0px 4px 8px rgba(0, 0, 0, 0.1);
        height: 100%;
    }

    h2 {
        color: #007bff; /* Blue Color */
        text-align: center;
    }

    /* Label and Dropdown Styling */
    label {
        font-size: 14px;
        color: #007bff; /* Blue color for labels */
        display: block;
        margin-bottom: 5px;
    }

    select {
        width: 100%;
        padding: 8px;
        margin-bottom: 15px;
        border-radius: 4px;
        border: 1px solid #007bff;
        background-color: #ffffff;
    }



</style>
<%--    <script>
        function confirmAction() {
            __doPostBack('ConfirmAction', '');
        }
    </script>--%>

    


        <asp:UpdatePanel ID="Uprogress" runat="server">
        <ContentTemplate>
<%--    <div class="modal fade" id="confirmationModal" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header">
                <h5 class="modal-title" id="exampleModalLabel">Confirmation</h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
            </div>
            <div class="modal-body">
                Are you sure you want to proceed?
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">No</button>
                <button type="button" class="btn btn-primary" onclick="confirmAction()">Yes</button>
            </div>
        </div>
    </div>
</div>--%>
      <div class="modal fade" id="confirmationModal" tabindex="-1" role="dialog" aria-labelledby="confirmationModalLabel" aria-hidden="true">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="confirmationModalLabel">Confirm Action</h5>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    Are you sure you want to proceed with this action?
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Cancel</button>
                    <button type="button" class="btn btn-primary" onclick="confirmAction()">Yes, Proceed</button>
                </div>
            </div>
        </div>
    </div>

          <%--  OnClick="btnReconcile_Click"--%>

        <div class="container">
     <label class="webpage-name-label"   >Reconciliation</label>
     <label for="dropdown">Choose an option:</label>
     <asp:DropDownList ID="ddlreconcile" runat="server" CssClass="dropdown">
         <asp:ListItem Text="Select Option" Value="0" />
         <asp:ListItem Text="ATM" Value="1" />
         <asp:ListItem Text="POS" Value="2" />
         <asp:ListItem Text="CHEQUE" Value="3" />
         <asp:ListItem Text="NOSTRO" Value="4" />
         <asp:ListItem Text="IPS" Value="5" />
         <asp:ListItem Text="RTGS" Value="6" />
         <asp:ListItem Text="ETHSWITCH" Value="7" />
     </asp:DropDownList>
         <%--<asp:Button ID="btnReconcile" runat="Server"  Text="Reconciliation" class="submit-btn" 
     ToolTip="Click for Reconciliation"  OnClick="btnReconcile_Click"
      ></asp:Button>--%>
         <button type="button" class="submit-btn"   onclick="showConfirmationModal()">Reconciliation</button>
         <asp:Button ID="btnSubmit" runat="server" Text="Submit Process"  OnClick="btnReconcile_Click" style="display:none;" />
         <asp:Button ID="btnCancel" runat="server" Text="Cancel" class="cancel-btn"  OnClick="btnCancel_Click" ></asp:Button>

                    

     <!-- Data Grid -->
     <%--<h3>File Processed Details</h3>--%>
<%--     <asp:GridView ID="grid" runat="server" CssClass="grid" AutoGenerateColumns="True">
     </asp:GridView>--%>
               
             </div>
                </ContentTemplate>
            </asp:UpdatePanel>
</asp:Content>
