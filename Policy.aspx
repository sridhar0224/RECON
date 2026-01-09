<%@ Page Title="" Language="C#" MasterPageFile="~/MainMaster.Master" AutoEventWireup="true" CodeBehind="Policy.aspx.cs" Inherits="Sample.Policy" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <link href="css/poilcy.css" rel="stylesheet" />

    <div class="container">
         <label class="webpage-name-label"   >Password Policy Management</label>
       
<asp:GridView ID="gvPasswordPolicies" runat="server" AutoGenerateColumns="False" 
    OnRowEditing="gvPasswordPolicies_RowEditing" 
    OnRowUpdating="gvPasswordPolicies_RowUpdating" 
    OnRowCancelingEdit="gvPasswordPolicies_RowCancelingEdit" 
    OnRowDeleting="gvPasswordPolicies_RowDeleting" 
    DataKeyNames="PolicyId" CssClass="gridview">
    <Columns>
   
        <asp:BoundField DataField="PolicyId" HeaderText="Policy ID" Visible="false" SortExpression="PolicyId" ReadOnly="True">
            <HeaderStyle CssClass="gridview-header" />
            <ItemStyle CssClass="gridview-item" />
        </asp:BoundField>
        

        <asp:TemplateField HeaderText="Min Length">
            <ItemTemplate>
                <asp:Label ID="lblMinLength" runat="server" Text='<%# Eval("MinLength") %>' CssClass="gridview-label" />
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtMinLength" runat="server" Text='<%# Eval("MinLength") %>' CssClass="gridview-textbox" />
            </EditItemTemplate>
        </asp:TemplateField>
        
        <asp:TemplateField HeaderText="Max Length">
            <ItemTemplate>
                <asp:Label ID="lblMaxLength" runat="server" Text='<%# Eval("MaxLength") %>' CssClass="gridview-label" />
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtMaxLength" runat="server" Text='<%# Eval("MaxLength") %>' CssClass="gridview-textbox" />
            </EditItemTemplate>
        </asp:TemplateField>
         <asp:TemplateField HeaderText="Pwd Expiry Days">
     <ItemTemplate>
         <asp:Label ID="lblPWDEXPIRYDAYS" runat="server" Text='<%# Eval("PWD_EXPIRY_DAYS") %>' CssClass="gridview-label" />
     </ItemTemplate>
     <EditItemTemplate>
         <asp:TextBox ID="lblPWDEXPIRYDAYS" runat="server" Text='<%# Eval("PWD_EXPIRY_DAYS") %>' CssClass="gridview-textbox" />
     </EditItemTemplate>
 </asp:TemplateField>

        <asp:TemplateField HeaderText=" Uppercase">
    <ItemTemplate>
        <asp:Label ID="lblContainsUppercase" runat="server" Text='<%# Eval("ContainsUppercase") %>' CssClass="gridview-label" />
    </ItemTemplate>
    <EditItemTemplate>
        <asp:DropDownList ID="ddlContainsUppercase" runat="server" CssClass="gridview-dropdown">
            <asp:ListItem Text="Yes" Value="1" />
            <asp:ListItem Text="No" Value="0" />
        </asp:DropDownList>
    </EditItemTemplate>
</asp:TemplateField>

                <asp:TemplateField HeaderText=" Lowercase">
    <ItemTemplate>
        <asp:Label ID="lblContainsLowercase" runat="server" Text='<%# Eval("ContainsLowercase") %>' CssClass="gridview-label" />
    </ItemTemplate>
    <EditItemTemplate>
        <asp:DropDownList ID="ddlContainsLowercase" runat="server" CssClass="gridview-dropdown">
            <asp:ListItem Text="Yes" Value="1" />
            <asp:ListItem Text="No" Value="0" />
        </asp:DropDownList>
    </EditItemTemplate>
</asp:TemplateField>

                <asp:TemplateField HeaderText=" Number">
    <ItemTemplate>
        <asp:Label ID="lblContainsNumber" runat="server" Text='<%# Eval("ContainsNumber") %>' CssClass="gridview-label" />
    </ItemTemplate>
    <EditItemTemplate>
        <asp:DropDownList ID="ddlContainsNumber" runat="server" CssClass="gridview-dropdown">
            <asp:ListItem Text="Yes" Value="1" />
            <asp:ListItem Text="No" Value="0" />
        </asp:DropDownList>
    </EditItemTemplate>
</asp:TemplateField>

                <asp:TemplateField HeaderText="Special Character">
    <ItemTemplate>
        <asp:Label ID="lblContainsSpecialCharacter" runat="server" Text='<%# Eval("ContainsSpecialCharacter") %>' CssClass="gridview-label" />
    </ItemTemplate>
    <EditItemTemplate>
        <asp:DropDownList ID="ddlContainsSpecialCharacter" runat="server" CssClass="gridview-dropdown">
            <asp:ListItem Text="Yes" Value="1" />
            <asp:ListItem Text="No" Value="0" />
        </asp:DropDownList>
    </EditItemTemplate>
</asp:TemplateField>


        <asp:TemplateField HeaderText="Active Status" Visible="false">
            <ItemTemplate>
                <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("ActiveStatus") %>' CssClass="gridview-label" />
            </ItemTemplate>
            <EditItemTemplate>
                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="gridview-dropdown">
                    <asp:ListItem Text="Active" Value="Active" />
                    <asp:ListItem Text="Inactive" Value="Inactive" />
                </asp:DropDownList>
            </EditItemTemplate>
        </asp:TemplateField>


        <asp:TemplateField>
            <ItemTemplate>
                <asp:Button ID="btnEdit" runat="server" CommandName="Edit" Text="Edit" CssClass="gridview-btn-edit" />
                <asp:Button ID="btnDelete" runat="server" CommandName="Delete" Visible="false" Text="Delete" CssClass="gridview-btn-delete" />
            </ItemTemplate>
            <EditItemTemplate>
                <asp:Button ID="btnUpdate" runat="server" CommandName="Update" Text="Update" CssClass="gridview-btn-update" />
                <asp:Button ID="btnCancel" runat="server" CommandName="Cancel" Visible="false" Text="Cancel" CssClass="gridview-btn-cancel" />
            </EditItemTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>


    </div>

</asp:Content>
