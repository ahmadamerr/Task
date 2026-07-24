using Microsoft.Data.SqlClient;
using System.Data;
using static DataAccessLayer.clsConnection;

namespace DataAccessLayer
{
    public class TaskDTO
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public string Status { get; set; }
        public string Priority { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public TaskDTO(int id, int projectId, string projectName,
            string title, string description, string status, string priority,
            DateTime? dueDate, DateTime createdAt, DateTime updatedAt)
        {
            Id = id;
            ProjectId = projectId;
            ProjectName = projectName;
            Title = title;
            Description = description;
            Status = status;
            Priority = priority;
            DueDate = dueDate;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }
    }

    public class TaskDTOCreateUpdate
    {
        public int ProjectId { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public string Status { get; set; }
        public string Priority { get; set; }
        public DateTime? DueDate { get; set; }
        public TaskDTOCreateUpdate(int projectId, string title, string description, string status, string priority, DateTime? dueDate)
        {
            ProjectId = projectId;
            Title = title;
            Description = description;
            Status = status;
            Priority = priority;
            DueDate = dueDate;
        }
    }

    public class clsTaskData
    {
        public static List<TaskDTO> GetAllTasks(byte page, byte limit, 
            string status, string priority, DateTime? dueDateFrom,
            DateTime? dueDateTo, string search, string sortBy, 
            string sortOrder, int? projectId)
        {
            List<TaskDTO> tasks = new List<TaskDTO>();

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("SP_GetAllTasks", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@Page", SqlDbType.TinyInt).Value = page;
                        cmd.Parameters.Add("@Limit", SqlDbType.TinyInt).Value = limit;
                        cmd.Parameters.AddWithValue("@Status", (object)status ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Priority", (object)priority ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DueDateFrom", (object)dueDateFrom ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DueDateTo", (object)dueDateTo ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Search", (object)search ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@SortBy", (object)sortBy ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@SortOrder", (object)sortOrder ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@ProjectId", (object)projectId ?? DBNull.Value);

                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                tasks.Add(new TaskDTO(
                                    reader.GetInt32(reader.GetOrdinal("Id")),
                                    reader.GetInt32(reader.GetOrdinal("ProjectId")),
                                    reader.GetString(reader.GetOrdinal("ProjectName")),
                                    reader.GetString(reader.GetOrdinal("Title")),
                                    reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                                    reader.GetString(reader.GetOrdinal("Status")),
                                    reader.GetString(reader.GetOrdinal("Priority")),
                                    reader.IsDBNull(reader.GetOrdinal("DueDate")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("DueDate")),
                                    reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                                    reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
                                    ));
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("An error occurred while retrieving tasks from the database.", ex);
            }

            return tasks;
        }

        public static int TotalTasksCount(int? projectId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("SP_GetTasksCount", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@ProjectId", (object)projectId ?? DBNull.Value);

                        con.Open();

                        return (int)cmd.ExecuteScalar();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("An error occurred while retrieving the total count of tasks from the database.", ex);
            }
        }

        public static TaskDTO GetTaskById(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("SP_GetTaskById", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Id", id);

                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                                return new TaskDTO(
                                    reader.GetInt32(reader.GetOrdinal("Id")),
                                    reader.GetInt32(reader.GetOrdinal("ProjectId")),
                                    reader.GetString(reader.GetOrdinal("ProjectName")),
                                    reader.GetString(reader.GetOrdinal("Title")),
                                    reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                                    reader.GetString(reader.GetOrdinal("Status")),
                                    reader.GetString(reader.GetOrdinal("Priority")),
                                    reader.IsDBNull(reader.GetOrdinal("DueDate")) ? null : reader.GetDateTime(reader.GetOrdinal("DueDate")),
                                    reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                                    reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
                                );
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"An error occurred while retrieving the task with ID {id} from the database.", ex);
            }

            return null;
        }

        public static int CreateTask(TaskDTO taskCreate)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("SP_CreateTask", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@ProjectId", taskCreate.ProjectId);
                        cmd.Parameters.AddWithValue("@Title", taskCreate.Title);
                        cmd.Parameters.AddWithValue("@Description", (object)taskCreate.Description ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Status", taskCreate.Status);
                        cmd.Parameters.AddWithValue("@Priority", taskCreate.Priority);
                        cmd.Parameters.AddWithValue("@DueDate", (object)taskCreate.DueDate ?? DBNull.Value);

                        con.Open();

                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (SqlException ex) 
            {
                throw new Exception("An error occurred while creating a new task in the database.", ex);
            }
        }

        public static bool UpdateTask(TaskDTO task)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("SP_UpdateTask", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Id", task.Id);
                        cmd.Parameters.AddWithValue("@Title", task.Title);
                        cmd.Parameters.AddWithValue("@Description", (object)task.Description ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Status", task.Status);
                        cmd.Parameters.AddWithValue("@Priority", task.Priority);
                        cmd.Parameters.AddWithValue("@DueDate", (object)task.DueDate ?? DBNull.Value);

                        con.Open();

                        return Convert.ToInt16(cmd.ExecuteScalar()) > 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"An error occurred while updating the task with ID {task.Id} in the database.", ex);
            } 
        }

        public static bool DeleteTask(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("SP_DeleteTask", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Id", id);

                        con.Open();
                        return Convert.ToInt16(cmd.ExecuteScalar()) > 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"An error occurred while deleting the task with ID {id} from the database.", ex);
            }
        }
    }
}
