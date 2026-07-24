using Microsoft.AspNetCore.Mvc;
using BusinessLogic;
using static BusinessLogic.clsTask;
using DataAccessLayer;

namespace AssesmentSolution.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        [HttpGet("Tasks", Name = "GetTasks")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<IEnumerable<TaskDTO>> GetTasks([FromQuery] byte page = 1,
            [FromQuery] byte limit = 10,
            [FromQuery] string? status = null,
            [FromQuery] string? priority = null,
            [FromQuery] DateTime? dueDateFrom = null,
            [FromQuery] DateTime? dueDateTo = null,
            [FromQuery] string? search = null,
            [FromQuery] string sortBy = "CreatedAt",
            [FromQuery] string sortOrder = "DESC")
        {
            if (page == 0 || limit == 0 || limit > 100)
                return BadRequest("Page must be at least 1 and limit must be between 1 and 100.");

            int totalCount = TotalTasksCount(null);

            if (totalCount == 0)
                return NotFound("No tasks found.");

            var validStatuses = new[] { "todo", "in_progress", "done" };
            var validPriorities = new[] { "low", "medium", "high" };
            var validSortBy = new[] { "DueDate", "Priority", "CreatedAt" };
            var validSortOrder = new[] { "ASC", "DESC" };

            if (status != null && !validStatuses.Contains(status.ToLower()))
                return BadRequest("Invalid status. Must be: todo, in_progress, done.");

            if (priority != null && !validPriorities.Contains(priority.ToLower()))
                return BadRequest("Invalid priority. Must be: low, medium, high.");

            if (!validSortBy.Contains(sortBy))
                return BadRequest("Invalid sortBy. Must be: DueDate, Priority, CreatedAt.");

            if (!validSortOrder.Contains(sortOrder.ToUpper()))
                return BadRequest("Invalid sortOrder. Must be: ASC, DESC.");

            List<TaskDTO> tasks = GetAllTasks(page, limit, status, priority,
                dueDateFrom, dueDateTo, search, sortBy, sortOrder, null);

            if (tasks.Count == 0) return NotFound("No tasks found, Try another filter");

            return Ok(new
            {
                data = tasks,
                pagination = new
                {
                    page,
                    limit,
                    total = totalCount,
                    totalPages = (int)Math.Ceiling((double)totalCount / limit)
                }
            });
        }

        //[HttpGet("TasksInProject", Name = "GetTasksByProjectId")]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //public ActionResult<IEnumerable<TaskDTO>> GetTasksByProjectId(
        //    [FromQuery] int projectId,
        //    [FromQuery] byte page = 1,
        //    [FromQuery] byte limit = 10,
        //    [FromQuery] string? status = null,
        //    [FromQuery] string? priority = null,
        //    [FromQuery] DateTime? dueDateFrom = null,
        //    [FromQuery] DateTime? dueDateTo = null,
        //    [FromQuery] string? search = null,
        //    [FromQuery] string sortBy = "CreatedAt",
        //    [FromQuery] string sortOrder = "DESC")
        //{
        //    if (projectId < 1)
        //        return BadRequest("Invalid Project Id");

        //    if (page == 0 || limit == 0 || limit > 100)
        //        return BadRequest("Page must be at least 1 and limit must be between 1 and 100.");

        //    if (clsProject.GetProjectById(projectId) == null)
        //        return NotFound($"Project with ID {projectId} not found.");

        //    int totalCount = TotalTasksCount(projectId);

        //    if (totalCount == 0)
        //        return NotFound("No tasks found.");

        //    var validStatuses = new[] { "todo", "in_progress", "done" };
        //    var validPriorities = new[] { "low", "medium", "high" };
        //    var validSortBy = new[] { "DueDate", "Priority", "CreatedAt" };
        //    var validSortOrder = new[] { "ASC", "DESC" };

        //    if (status != null && !validStatuses.Contains(status.ToLower()))
        //        return BadRequest("Invalid status. Must be: todo, in_progress, done.");

        //    if (priority != null && !validPriorities.Contains(priority.ToLower()))
        //        return BadRequest("Invalid priority. Must be: low, medium, high.");

        //    if (!validSortBy.Contains(sortBy))
        //        return BadRequest("Invalid sortBy. Must be: DueDate, Priority, CreatedAt.");

        //    if (!validSortOrder.Contains(sortOrder.ToUpper()))
        //        return BadRequest("Invalid sortOrder. Must be: ASC, DESC.");

        //    List<TaskDTO> tasks = GetAllTasks(page, limit, status, priority,
        //        dueDateFrom, dueDateTo, search, sortBy, sortOrder, projectId);

        //    return Ok(new
        //    {
        //        data = tasks,
        //        pagination = new
        //        {
        //            page,
        //            limit,
        //            total = totalCount,
        //            totalPages = (int)Math.Ceiling((double)totalCount / limit)
        //        }
        //    });
        //}

        [HttpGet("Find", Name = "GetTaskById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<TaskDTO> Find(int taskId)
        {
            if (taskId < 1) return BadRequest("Invalid task ID.");

            clsTask task = GetTaskById(taskId);

            if (task == null)
                return NotFound($"Task with ID {taskId} not found.");

            TaskDTO dto = task.TaskDTO;

            dto.ProjectName = clsProject.GetProjectNameByProjectId(dto.ProjectId);

            return Ok(dto);
        }

        //[HttpPost("CreateTask", Name = "CreateNewTask")]
        //[ProducesResponseType(StatusCodes.Status201Created)]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        //public ActionResult<TaskDTO> CreateTask(TaskDTOCreateUpdate taskCreate)
        //{
        //    if (taskCreate == null || taskCreate.Title == "" ||
        //        taskCreate.ProjectId < 1)
        //        return BadRequest("Task data is required.");

        //    taskCreate.Status = taskCreate.Status.ToLower();
        //    taskCreate.Priority = taskCreate.Priority.ToLower();

        //    var validStatuses = new[] { "todo", "in_progress", "done" };
        //    var validPriorities = new[] { "low", "medium", "high" };

        //    if (!string.IsNullOrEmpty(taskCreate.Status) && !validStatuses.Contains(taskCreate.Status))
        //        return BadRequest("Invalid status. Must be: todo, in_progress, done.");

        //    if (!string.IsNullOrEmpty(taskCreate.Priority) && !validPriorities.Contains(taskCreate.Priority))
        //        return BadRequest("Invalid priority. Must be: low, medium, high.");

        //    if (taskCreate.DueDate.HasValue && taskCreate.DueDate.Value.Date < DateTime.Today)
        //        return BadRequest("Due date cannot be in the past.");

        //    if (clsProject.GetProjectById(taskCreate.ProjectId) == null)
        //        return NotFound($"Project with ID {taskCreate.ProjectId} not found.");

        //    clsTask newTask = new clsTask(new TaskDTO(0, taskCreate.ProjectId,
        //        null, taskCreate.Title, taskCreate.Description,
        //        taskCreate.Status, taskCreate.Priority, taskCreate.DueDate,
        //        DateTime.Now, DateTime.Now));

        //    if (!newTask.Save())
        //        return BadRequest("Failed to create task.");

        //    TaskDTO task = newTask.TaskDTO;

        //    task.ProjectName = clsProject.GetProjectNameByProjectId(task.ProjectId);

        //    return CreatedAtRoute("GetTaskById", new { taskId = newTask.Id }, task);
        //}

        [HttpPut("UpdateTask", Name = "UpdateTask")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<TaskDTO> UpdateTask (int taskId, TaskDTOCreateUpdate taskUpdate)
        {
            if (taskId < 0 || taskUpdate == null || taskUpdate.Title == "")
                return BadRequest("Invalid task data.");

            var validStatuses = new[] { "todo", "in_progress", "done" };
            var validPriorities = new[] { "low", "medium", "high" };

            taskUpdate.Status = taskUpdate.Status.ToLower();
            taskUpdate.Priority = taskUpdate.Priority.ToLower();

            if (!string.IsNullOrEmpty(taskUpdate.Status) && !validStatuses.Contains(taskUpdate.Status))
                return BadRequest("Invalid status. Must be: todo, in_progress, done.");

            if (!string.IsNullOrEmpty(taskUpdate.Priority) && !validPriorities.Contains(taskUpdate.Priority))
                return BadRequest("Invalid priority. Must be: low, medium, high.");

            if (taskUpdate.DueDate.HasValue && taskUpdate.DueDate.Value.Date < DateTime.Today)
                return BadRequest("Due date cannot be in the past.");

            clsTask existingTask = clsTask.GetTaskById(taskId);

            if (existingTask == null)
                return NotFound($"Task with ID {taskId} not found.");

            existingTask.Title = taskUpdate.Title;
            existingTask.Description = taskUpdate.Description;
            existingTask.Status = Enum.Parse<enTaskStatus>(taskUpdate.Status);
            existingTask.Priority = Enum.Parse<enTaskPriority>(taskUpdate.Priority);
            existingTask.DueDate = taskUpdate.DueDate;

            if (!existingTask.Save())
                return BadRequest("Failed to update task.");

            TaskDTO task = existingTask.TaskDTO;

            task.ProjectName = clsProject.GetProjectNameByProjectId(existingTask.ProjectId);

            return Ok(task);
        }

        [HttpDelete("DeleteTask", Name = "DeleteTask")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteTask(int taskId)
        {
            if (taskId < 1) return BadRequest("Invalid task ID.");

            clsTask task = GetTaskById(taskId);

            if (task == null)
                return NotFound($"Task with ID {taskId} not found.");

            if (!clsTask.DeleteTask(taskId))
                return BadRequest("Failed to delete Task.");

            return Ok($"Task with ID {taskId} has been deleted successfully.");
        }
    }
}
