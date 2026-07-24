using Microsoft.AspNetCore.Mvc;
using DataAccessLayer;
using static BusinessLogic.clsProject;
using BusinessLogic;

namespace AssesmentSolution.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        [HttpGet("Projects", Name = "GetProjects")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<IEnumerable<ProjectDTO>> GetProjects([FromQuery] byte page = 1, [FromQuery] byte limit = 10)
        {
            if (page == 0 || limit == 0 || limit > 100) return BadRequest("Page must be at least 1 and limit must be between 1 and 100.");

            int totalProjects = TotalProjectsCount();

            if (totalProjects == 0) return NotFound("No projects found.");

            List<ProjectDTO> projects = GetAllProjects(page, limit);

            return Ok(new
            {
                data = projects,
                pagination = new
                {
                    page,
                    limit,
                    total = totalProjects,
                    totalPages = (int)Math.Ceiling((double)totalProjects / limit)
                }
            });
        }

        [HttpGet("Find", Name = "GetProjectById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<ProjectDTO> Find(int id)
        {
            if (id <= 0) return BadRequest("Invalid project ID.");

            clsProject project = GetProjectById(id);

            if (project == null) return NotFound($"Project with ID {id} not found.");

            ProjectDTO projectDTO = project.ProjectDTO;

            return Ok(projectDTO);
        }

        [HttpPost("CreateProject", Name = "CreateNewProject")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<ProjectDTO> CreateProject(ProjectDTOCreateUpdate projectDTO)
        {
            if (projectDTO == null || projectDTO.Name == "")
                return BadRequest("Project data is required.");

            try
            {
                clsProject newProject = new clsProject(new ProjectDTO(0,
                    projectDTO.Name, projectDTO.Description, DateTime.Now,
                    DateTime.Now));

                if (!newProject.Save())
                    return BadRequest("Failed to create project.");

                return CreatedAtRoute("GetProjectById",
                    new { id = newProject.Id }, newProject.ProjectDTO);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("already exists"))
                    return Conflict("Project name already exists.");

                return StatusCode(500, "An error occurred while creating the project.");
            }
        }

        [HttpPut("UpdateProject", Name = "Update")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<ProjectDTO> UpdateProject(int Id, ProjectDTOCreateUpdate projectDTO)
        {
            if (Id < 1 || projectDTO == null || projectDTO.Name == "")
                return BadRequest("Invalid project ID or data.");

            clsProject existingProject = GetProjectById(Id);

            if (existingProject == null)
                return NotFound($"Project with ID {Id} not found.");

            try
            {
                existingProject.Name = projectDTO.Name;
                existingProject.Description = projectDTO.Description;

                if (!existingProject.Save())
                    return BadRequest("Failed to update project.");

                return Ok(existingProject.ProjectDTO);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("already exists"))
                    return Conflict("Project name already exists.");

                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while updating the project.");
            }
        }

        [HttpDelete("DeleteProject", Name = "Delete")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteProject(int id)
        {
            if (id < 1) return BadRequest("Invalid project ID.");

            clsProject existingProject = GetProjectById(id);

            if (existingProject == null)
                return NotFound($"Project with ID {id} not found.");

            if (!clsProject.DeleteProject(id))
                return BadRequest("Failed to delete project.");

            return Ok($"Project with ID {id} has been deleted successfully.");

        }

        [HttpGet("TasksInProject", Name = "GetTasksByProjectId")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<IEnumerable<TaskDTO>> GetTasksByProjectId(
            [FromQuery] int projectId,
            [FromQuery] byte page = 1,
            [FromQuery] byte limit = 10,
            [FromQuery] string? status = null,
            [FromQuery] string? priority = null,
            [FromQuery] DateTime? dueDateFrom = null,
            [FromQuery] DateTime? dueDateTo = null,
            [FromQuery] string? search = null,
            [FromQuery] string sortBy = "CreatedAt",
            [FromQuery] string sortOrder = "DESC")
        {
            if (projectId < 1)
                return BadRequest("Invalid Project Id");

            if (page == 0 || limit == 0 || limit > 100)
                return BadRequest("Page must be at least 1 and limit must be between 1 and 100.");

            if (GetProjectById(projectId) == null)
                return NotFound($"Project with ID {projectId} not found.");

            int totalCount = clsTask.TotalTasksCount(projectId);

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

            List<TaskDTO> tasks = clsTask.GetAllTasks(page, limit, status, priority,
                dueDateFrom, dueDateTo, search, sortBy, sortOrder, projectId);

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

        [HttpPost("CreateTask", Name = "CreateNewTask")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<TaskDTO> CreateTask(TaskDTOCreateUpdate taskCreate)
        {
            if (taskCreate == null || taskCreate.Title == "" ||
                taskCreate.ProjectId < 1)
                return BadRequest("Task data is required.");

            taskCreate.Status = taskCreate.Status.ToLower();
            taskCreate.Priority = taskCreate.Priority.ToLower();

            var validStatuses = new[] { "todo", "in_progress", "done" };
            var validPriorities = new[] { "low", "medium", "high" };

            if (!string.IsNullOrEmpty(taskCreate.Status) && !validStatuses.Contains(taskCreate.Status))
                return BadRequest("Invalid status. Must be: todo, in_progress, done.");

            if (!string.IsNullOrEmpty(taskCreate.Priority) && !validPriorities.Contains(taskCreate.Priority))
                return BadRequest("Invalid priority. Must be: low, medium, high.");

            if (taskCreate.DueDate.HasValue && taskCreate.DueDate.Value.Date < DateTime.Today)
                return BadRequest("Due date cannot be in the past.");

            if (GetProjectById(taskCreate.ProjectId) == null)
                return NotFound($"Project with ID {taskCreate.ProjectId} not found.");

            clsTask newTask = new clsTask(new TaskDTO(0, taskCreate.ProjectId,
                null, taskCreate.Title, taskCreate.Description,
                taskCreate.Status, taskCreate.Priority, taskCreate.DueDate,
                DateTime.Now, DateTime.Now));

            if (!newTask.Save())
                return BadRequest("Failed to create task.");

            TaskDTO task = newTask.TaskDTO;

            task.ProjectName = GetProjectNameByProjectId(task.ProjectId);

            return CreatedAtRoute("GetTaskById", new { taskId = newTask.Id }, task);
        }
    }
}
