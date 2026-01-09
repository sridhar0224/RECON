<%@ Page Title="" Language="C#" MasterPageFile="~/MainMaster.Master" AutoEventWireup="true" CodeBehind="AllGenerators.aspx.cs" Inherits="Sample.AllGenerators" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div style="margin-top: 150px;">
    </div>
    
        <div class="container">
            <div class="row">
                <div class="col-md-6">
                    <table style="border-collapse: collapse" width="100%">
                        <tr>
                            <td>
                                School/Program
                            </td>
                            <td>
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td>
                                <div class="input-group">
                                    <asp:DropDownList ID="ddlSchool" runat="server"  class="form-control" AutoPostBack="true"
                                        >
                                    </asp:DropDownList>
                                </div>
                            </td>
                            
                        </tr>
                        <tr>
                            <td>
                                <asp:RequiredFieldValidator ID="rfvSchool" runat="server" ErrorMessage="Please select School/Program"
                                    ForeColor="Red" Display="Dynamic" ControlToValidate="ddlSchool" InitialValue="-1"
                                    ValidationGroup="send"> </asp:RequiredFieldValidator>    
                            </td>
                            <td>
                                <div class="input-group" style="padding-left: 5px;">
                                </div>
                            </td>
                        </tr>
                            
                    </table>
                </div>
            </div>
        </div>
   
     <div class="container">
        <div class="row">

    
        <asp:Panel ID="pnlGrade" runat="server">
            <div class="container">
                <br />
                <div class="row">
                    <div class="col-md-3">
                     
                        <span class="input-group-btn">
                        <asp:Button ID="btnSearch" runat="server" class="btn  btn-warning" 
                            Text="Search" ValidationGroup="search" />
                        </span>
                     
                    </div>
                </div>

            </div>
        </asp:Panel>
        <asp:Panel ID="pnlIndividual" runat="server">
            
            <asp:Panel ID="pnlStudInfo" runat="server">
                <div class="container">
                    <br />
                    <div class="row">
                        <div class="col-md-12">
                            <asp:GridView ID="GridView1" runat="server" Style="line-height: 120%;" class="tabularData"
                                Width="60%" AutoGenerateColumns="false">
                                <Columns>
                                    <asp:BoundField HeaderText="Id" DataField="Id" />
                                    <asp:BoundField HeaderText="Name" DataField="Name" />
                                    <asp:BoundField HeaderText="Country" DataField="Country" />                                   
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
                
					<div class="container-login100-form-btn">

                <asp:Button ID="btnLogin" class="login100-form-btn" runat="server" 
                    Text="Login" ></asp:Button>

                     <asp:Button ID="btnReset" class="login100-form-btn" runat="server" 
                    Text="Reset" ></asp:Button>
                                 
					</div>
            </asp:Panel>
        </asp:Panel>
        
        <%--<asp:Panel runat="server">
            <div class="container">
                <br />
                <div class="row">
                    <div class="col-md-12">
                        <div class="input-group" style="padding-left: 5px;">
                            <asp:ListBox ID="lstPhones" runat="server" Height="180px"></asp:ListBox>
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>--%>

        </div>
    </div>
   
</asp:Content>


