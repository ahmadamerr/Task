using DataAccessLayer;

namespace BusinessLogic
{
    public class clsTask
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public enum enTaskStatus
        {
            todo,
            in_progress,
            done
        }

        public enum enTaskPriority
        {
            low,
            medium,
            high
        }

        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public enTaskStatus Status { get; set; }
        public enTaskPriority Priority { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public TaskDTO TaskDTO { get { return new TaskDTO(Id, ProjectId, null,  Title, Description, Status.ToString().ToLower(), Priority.ToString().ToLower(), DueDate, CreatedAt, UpdatedAt); } }

        public clsTask(TaskDTO task, enMode mode = enMode.AddNew)
        {
            Id = task.Id;
            ProjectId = task.ProjectId;
            Title = task.Title;
            Description = task.Description;
            Status = Enum.TryParse<enTaskStatus>(task.Status, true, out var status) ? status : enTaskStatus.todo;
            Priority = Enum.TryParse<enTaskPriority>(task.Priority, true, out var priority) ? priority : enTaskPriority.medium;
            DueDate = task.DueDate;
            CreatedAt = task.CreatedAt;
            UpdatedAt = task.UpdatedAt;

            Mode = mode;
        }

        public static List<TaskDTO> GetAllTasks(byte page, byte limit,
            string status, string priority, DateTime? dueDateFrom,
            DateTime? dueDateTo, string search, string sortBy,
            string sortOrder, int? projectId)
        {
            return clsTaskData.GetAllTasks(page, limit, status, priority,
                dueDateFrom, dueDateTo, search, sortBy, sortOrder, projectId);
        }

        public static int TotalTasksCount(int? projectId)
        {
            return clsTaskData.TotalTasksCount(projectId);
        }

        public static clsTask GetTaskById(int id)
        {
            TaskDTO task = clsTaskData.GetTaskById(id);

            if (task == null) return null;

            return new clsTask(task, enMode.Update);
        }

        private bool _AddNewTask()
        {
            Id = clsTaskData.CreateTask(TaskDTO);

            return Id > 0;
        }

        private bool _UpdateTask()
        {
            return clsTaskData.UpdateTask(TaskDTO);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewTask())
                    {
                        Mode = enMode.Update;

                        return true;
                    }

                    return false;

                case enMode.Update:
                    return _UpdateTask();

                default : return false;
            }
        }

        public static bool DeleteTask(int id)
        {
            return clsTaskData.DeleteTask(id);
        }
    }
}
