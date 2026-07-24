using DataAccessLayer;

namespace BusinessLogic
{
    public class clsProject
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt {  get; set; }
        public DateTime UpdatedAt { get; set; }

        public ProjectDTO ProjectDTO { get { return new ProjectDTO(Id, Name, Description, CreatedAt, UpdatedAt); } }

        public clsProject (ProjectDTO project, enMode mode = enMode.AddNew)
        {
            Id = project.Id;
            Name = project.Name;
            Description = project.Description;
            CreatedAt = project.CreatedAt;
            UpdatedAt = project.UpdatedAt;

            Mode = mode;
        }

        public static List<ProjectDTO> GetAllProjects(byte page, byte limit)
        {
            return clsProjectData.GetAllProjects(page, limit);
        }

        public static int TotalProjectsCount()
        {
            return clsProjectData.TotalProjectsCount();
        }

        public static clsProject GetProjectById(int id)
        {
            ProjectDTO project = clsProjectData.GetProjectById(id);

            if (project == null) return null;

            return new clsProject(project, enMode.Update);
        }

        private bool _AddNewProject()
        {
            Id = clsProjectData.CreateProject(ProjectDTO);

            return Id > 0;
        }

        private bool _UpdateProject()
        {
            return clsProjectData.UpdateProject(ProjectDTO);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewProject())
                    {
                        Mode = enMode.Update;
                        return true;

                    }

                    return false;

                case enMode.Update:
                    return _UpdateProject();

                default: return false;
            }
        }

        public static bool DeleteProject(int id)
        {
            return clsProjectData.DeleteProject(id);
        }

        public static string GetProjectNameByProjectId(int projectId)
        {
            return clsProjectData.GetProjectNameByProjectId(projectId);
        }
    }
}
