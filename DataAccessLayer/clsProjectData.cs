using Microsoft.Data.SqlClient;
using System.Data;
using static DataAccessLayer.clsConnection;

namespace DataAccessLayer
{
    public class ProjectDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public ProjectDTO(int id, string name, string? description, DateTime createdAt, DateTime updatedAt)
        {
            Id = id;
            Name = name;
            Description = description;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }
    }

    public class ProjectDTOCreateUpdate
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public ProjectDTOCreateUpdate(string name, string description)
        {
            Name = name;
            Description = description;
        }
    }

    public class clsProjectData
    {
        public static List<ProjectDTO> GetAllProjects(byte page, byte limit)
        {
            List<ProjectDTO> projects = new List<ProjectDTO>();

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("SP_GetProjects", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Page", page);
                        cmd.Parameters.AddWithValue("@Limit", limit);

                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                projects.Add(new ProjectDTO(
                                    reader.GetInt32(reader.GetOrdinal("Id")),
                                    reader.GetString(reader.GetOrdinal("Name")),
                                    reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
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
                throw new Exception("An error occurred while retrieving projects from the database.", ex);
            }

            return projects;
        }

        public static int TotalProjectsCount()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("SP_GetProjectsCount", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        con.Open();

                        return (int)cmd.ExecuteScalar();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("An error occurred while retrieving the total count of projects from the database.", ex);
            }
        }

        public static ProjectDTO GetProjectById(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("SP_FindProject", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Id", id);

                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new ProjectDTO(
                                    reader.GetInt32(reader.GetOrdinal("Id")),
                                    reader.GetString(reader.GetOrdinal("Name")),
                                    reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                                    reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                                    reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
                                );
                            }

                            return null;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"An error occurred while retrieving the project with ID {id} from the database.", ex);
            }
        }

        public static int CreateProject(ProjectDTO project)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("SP_CreateProject", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Name", project.Name);
                        cmd.Parameters.AddWithValue("@Description", project.Description ?? (object)DBNull.Value);

                        con.Open();

                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("An error occurred while creating a new project in the database.", ex);
            }
        }

        public static bool UpdateProject(ProjectDTO project)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("SP_UpdateProject", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Id", project.Id);
                        cmd.Parameters.AddWithValue("@Name", project.Name);
                        cmd.Parameters.AddWithValue("@Description", project.Description ?? (object)DBNull.Value);

                        con.Open();

                        return Convert.ToInt16(cmd.ExecuteScalar()) > 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"An error occurred while updating the project with ID {project.Id} in the database.", ex);
            }
        }

        public static bool DeleteProject(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("SP_DeleteProject", con))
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
                throw new Exception($"An error occurred while deleting the project with ID {id} from the database.", ex);
            }
        }

        public static string GetProjectNameByProjectId(int projectId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("SP_GetProjectNameByProjectId", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@ProjectId", projectId);

                        con.Open();

                        return cmd.ExecuteScalar()?.ToString();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"An error occurred while retrieving the project name with ID {projectId} from the database.", ex);
            }
        }
    }
}
