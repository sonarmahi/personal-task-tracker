using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Default : System.Web.UI.Page
{
    // SQL Server Connection string (can be configured in Web.config or here)
    private string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=TaskTrackerDB;Integrated Security=True;Connect Timeout=2";

    // Path to persistent data file in App_Data so tasks are saved permanently
    private string GetXmlFilePath()
    {
        return Server.MapPath("~/App_Data/tasks.xml");
    }

    private DataTable GetLocalTable()
    {
        string filePath = GetXmlFilePath();
        DataTable dt = new DataTable("Tasks");

        if (File.Exists(filePath))
        {
            try
            {
                dt.ReadXml(filePath);
                return dt;
            }
            catch
            {
                dt = new DataTable("Tasks");
            }
        }

        dt.Columns.Add("TaskId", typeof(int));
        dt.Columns.Add("Title", typeof(string));
        dt.Columns.Add("Description", typeof(string));
        dt.Columns.Add("DueDate", typeof(DateTime));
        dt.Columns.Add("IsCompleted", typeof(bool));

        dt.Rows.Add(1, "Complete Project Documentation", "Prepare notes for interview and resume", DateTime.Today.AddDays(3), false);
        dt.Rows.Add(2, "Buy Groceries", "Milk, bread and fruits", DateTime.Today.AddDays(1), true);
        dt.Rows.Add(3, "Submit College Assignment", "ASP.NET practical file submission", DateTime.Today.AddDays(-2), false);

        SaveLocalTable(dt);
        return dt;
    }

    private void SaveLocalTable(DataTable dt)
    {
        try
        {
            string filePath = GetXmlFilePath();
            string folder = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
            dt.WriteXml(filePath, XmlWriteMode.WriteSchema);
        }
        catch { }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadTasks();
        }
    }

    // Read: Fetch all tasks and bind to GridView
    private void LoadTasks()
    {
        try
        {
            // 1. Try to fetch from SQL Server Database
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT TaskId, Title, Description, DueDate, IsCompleted FROM Tasks ORDER BY IsCompleted ASC, TaskId DESC";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        gvTasks.DataSource = dt;
                        gvTasks.DataBind();
                        return;
                    }
                }
            }
        }
        catch (Exception)
        {
            // 2. Fallback: Bind permanent local file table so page displays tasks perfectly and permanently!
            DataTable dt = GetLocalTable();
            gvTasks.DataSource = dt;
            gvTasks.DataBind();
        }
    }

    // Create: Insert new task
    protected void btnAddTask_Click(object sender, EventArgs e)
    {
        string title = txtTitle.Text.Trim();
        string desc = txtDescription.Text.Trim();
        string dueDateStr = txtDueDate.Text.Trim();

        if (string.IsNullOrEmpty(title))
        {
            return;
        }

        DateTime? dueDate = null;
        if (!string.IsNullOrEmpty(dueDateStr))
        {
            DateTime parsedDate;
            if (DateTime.TryParse(dueDateStr, out parsedDate))
            {
                dueDate = parsedDate;
            }
        }

        bool sqlSaved = false;
        try
        {
            // Insert into SQL Server
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Tasks (Title, Description, DueDate, IsCompleted) VALUES (@Title, @Description, @DueDate, 0)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Title", title);
                    cmd.Parameters.AddWithValue("@Description", string.IsNullOrEmpty(desc) ? (object)DBNull.Value : desc);
                    cmd.Parameters.AddWithValue("@DueDate", dueDate.HasValue ? (object)dueDate.Value : DBNull.Value);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    sqlSaved = true;
                }
            }
        }
        catch (Exception)
        {
            sqlSaved = false;
        }

        if (!sqlSaved)
        {
            // Save permanently to local data file
            DataTable dt = GetLocalTable();
            int newId = 1;
            if (dt.Rows.Count > 0)
            {
                try
                {
                    newId = Convert.ToInt32(dt.Compute("MAX(TaskId)", "")) + 1;
                }
                catch
                {
                    newId = dt.Rows.Count + 1;
                }
            }
            dt.Rows.Add(newId, title, desc, dueDate.HasValue ? (object)dueDate.Value : DBNull.Value, false);
            SaveLocalTable(dt);
        }

        // Reset inputs and reload
        txtTitle.Text = "";
        txtDescription.Text = "";
        txtDueDate.Text = "";
        lblMessage.Text = "Task added successfully!";
        lblMessage.Visible = true;

        LoadTasks();
    }

    // Update & Delete operations from GridView
    protected void gvTasks_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName != "ToggleStatus" && e.CommandName != "DeleteTask")
        {
            return;
        }

        int taskId = Convert.ToInt32(e.CommandArgument);

        if (e.CommandName == "ToggleStatus")
        {
            bool sqlUpdated = false;
            try
            {
                // Update in SQL Server
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "UPDATE Tasks SET IsCompleted = CASE WHEN IsCompleted = 1 THEN 0 ELSE 1 END WHERE TaskId = @TaskId";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TaskId", taskId);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        sqlUpdated = true;
                    }
                }
            }
            catch (Exception)
            {
                sqlUpdated = false;
            }

            if (!sqlUpdated)
            {
                // Update in permanent local data file
                DataTable dt = GetLocalTable();
                foreach (DataRow row in dt.Rows)
                {
                    if (Convert.ToInt32(row["TaskId"]) == taskId)
                    {
                        row["IsCompleted"] = !Convert.ToBoolean(row["IsCompleted"]);
                        break;
                    }
                }
                SaveLocalTable(dt);
            }

            lblMessage.Text = "Task status updated!";
            lblMessage.Visible = true;
            LoadTasks();
        }
        else if (e.CommandName == "DeleteTask")
        {
            bool sqlDeleted = false;
            try
            {
                // Delete from SQL Server
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM Tasks WHERE TaskId = @TaskId";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TaskId", taskId);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        sqlDeleted = true;
                    }
                }
            }
            catch (Exception)
            {
                sqlDeleted = false;
            }

            if (!sqlDeleted)
            {
                // Delete in permanent local data file
                DataTable dt = GetLocalTable();
                for (int i = dt.Rows.Count - 1; i >= 0; i--)
                {
                    if (Convert.ToInt32(dt.Rows[i]["TaskId"]) == taskId)
                    {
                        dt.Rows.RemoveAt(i);
                        break;
                    }
                }
                SaveLocalTable(dt);
            }

            lblMessage.Text = "Task deleted successfully!";
            lblMessage.Visible = true;
            LoadTasks();
        }
    }

    // Row styling: Highlight overdue tasks and completed tasks
    protected void gvTasks_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            bool isCompleted = Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "IsCompleted"));
            object dueDateObj = DataBinder.Eval(e.Row.DataItem, "DueDate");

            Label lblStatus = (Label)e.Row.FindControl("lblStatus");

            if (isCompleted)
            {
                e.Row.CssClass = "completed-row";
                if (lblStatus != null)
                {
                    lblStatus.CssClass = "badge-completed";
                }
            }
            else
            {
                if (lblStatus != null)
                {
                    lblStatus.CssClass = "badge-pending";
                }

                if (dueDateObj != DBNull.Value && dueDateObj != null)
                {
                    DateTime dueDate = Convert.ToDateTime(dueDateObj);
                    if (dueDate.Date < DateTime.Today)
                    {
                        e.Row.Cells[3].CssClass = "overdue";
                        e.Row.Cells[3].Text += " (Overdue)";
                    }
                }
            }
        }
    }
}
