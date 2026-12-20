<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Personal Task Tracker</title>
    <link href="style.css" rel="stylesheet" type="text/css" />
    <script src="script.js" type="text/javascript"></script>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h1>Personal Task Tracker</h1>
            
            <!-- Message Label -->
            <asp:Label ID="lblMessage" runat="server" CssClass="alert-message alert-success" Visible="false"></asp:Label>

            <!-- Task Input Form -->
            <div class="form-group">
                <label for="txtTitle">Task Title *</label>
                <asp:TextBox ID="txtTitle" runat="server" placeholder="Enter task title..."></asp:TextBox>
            </div>

            <div class="form-group">
                <label for="txtDescription">Description</label>
                <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="3" placeholder="Enter task details..."></asp:TextBox>
            </div>

            <div class="form-group">
                <label for="txtDueDate">Due Date</label>
                <asp:TextBox ID="txtDueDate" runat="server" TextMode="Date"></asp:TextBox>
            </div>

            <div class="form-group">
                <asp:Button ID="btnAddTask" runat="server" Text="Add Task" CssClass="btn btn-primary" OnClientClick="return validateTaskForm();" OnClick="btnAddTask_Click" />
            </div>

            <!-- Task List GridView -->
            <h2>My Tasks</h2>
            <asp:GridView ID="gvTasks" runat="server" AutoGenerateColumns="False" DataKeyNames="TaskId" 
                EmptyDataText="No tasks available. Add your first task above!"
                CssClass="tasks-grid" GridLines="Both"
                OnRowCommand="gvTasks_RowCommand" OnRowDataBound="gvTasks_RowDataBound">
                <HeaderStyle BackColor="#f1f5f9" ForeColor="#333333" Height="40px" />
                <RowStyle Height="35px" />
                <Columns>
                    <asp:BoundField DataField="TaskId" HeaderText="ID" ItemStyle-Width="40px" />
                    
                    <asp:BoundField DataField="Title" HeaderText="Task Title" />
                    
                    <asp:BoundField DataField="Description" HeaderText="Description" />
                    
                    <asp:BoundField DataField="DueDate" HeaderText="Due Date" DataFormatString="{0:yyyy-MM-dd}" />
                    
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <asp:Label ID="lblStatus" runat="server" Text='<%# Convert.ToBoolean(Eval("IsCompleted")) ? "Completed" : "Pending" %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:Button ID="btnToggle" runat="server" Text='<%# Convert.ToBoolean(Eval("IsCompleted")) ? "Mark Pending" : "Mark Done" %>' 
                                CommandName="ToggleStatus" CommandArgument='<%# Eval("TaskId") %>' CssClass="btn btn-complete" />
                            
                            <asp:Button ID="btnDelete" runat="server" Text="Delete" 
                                CommandName="DeleteTask" CommandArgument='<%# Eval("TaskId") %>' 
                                CssClass="btn btn-delete" 
                                OnClientClick='<%# "return confirmDelete(\"" + Eval("Title") + "\");" %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>
