using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using FluentAssertions;
using AssesmentSolution.Controllers;
using DataAccessLayer;
using BusinessLogic;

namespace AssesmentTest
{
    public class TaskValidationTests
    {
        [Fact]
        public void TaskValidation_PastDueDate_ShouldReturnBadRequest()
        {
            var controller = new TaskController();
            var invalidTask = new TaskDTOCreateUpdate(
                projectId: 1,
                title: "Invalid Past Due Date Task",
                description: "Testing past due date validation",
                status: "todo",
                priority: "medium",
                dueDate: DateTime.Today.AddDays(-5)
            );

            var result = controller.CreateTask(invalidTask);

            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult.Should().NotBeNull();
            badRequestResult!.Value.Should().Be("Due date cannot be in the past.");
        }

        [Theory]
        [InlineData("invalid_status")]
        [InlineData("unknown_status")]
        [InlineData("completed")]
        public void TaskValidation_InvalidStatus_ShouldReturnBadRequest(string status)
        {
            var controller = new TaskController();
            var invalidTask = new TaskDTOCreateUpdate(
                projectId: 1,
                title: "Task with Invalid Status",
                description: "Test description",
                status: status,
                priority: "high",
                dueDate: DateTime.Today.AddDays(2)
            );

            var result = controller.CreateTask(invalidTask);

            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult.Should().NotBeNull();
            badRequestResult!.Value.Should().Be("Invalid status. Must be: todo, in_progress, done.");
        }

        [Theory]
        [InlineData("super_high")]
        [InlineData("urgent")]
        public void TaskValidation_InvalidPriority_ShouldReturnBadRequest(string priority)
        {
            var controller = new TaskController();
            var invalidTask = new TaskDTOCreateUpdate(
                projectId: 1,
                title: "Task with Invalid Priority",
                description: "Test description",
                status: "todo",
                priority: priority,
                dueDate: DateTime.Today.AddDays(2)
            );

            var result = controller.CreateTask(invalidTask);

            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult.Should().NotBeNull();
            badRequestResult!.Value.Should().Be("Invalid priority. Must be: low, medium, high.");
        }

        [Fact]
        public void TaskValidation_EmptyTitle_ShouldReturnBadRequest()
        {
            var controller = new TaskController();
            var invalidTask = new TaskDTOCreateUpdate(
                projectId: 1,
                title: "",
                description: "No Title",
                status: "todo",
                priority: "medium",
                dueDate: null
            );

            var result = controller.CreateTask(invalidTask);

            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult.Should().NotBeNull();
            badRequestResult!.Value.Should().Be("Task data is required.");
        }

        [Fact]
        public void TaskStatusTransition_EnumParsing_ShouldConvertToCorrectEnum()
        {
            var taskDto = new TaskDTO(
                id: 1,
                projectId: 1,
                projectName: "Test Proj",
                title: "Status Test",
                description: null,
                status: "in_progress",
                priority: "high",
                dueDate: null,
                createdAt: DateTime.Now,
                updatedAt: DateTime.Now
            );

            var taskInstance = new clsTask(taskDto);

            taskInstance.Status.Should().Be(clsTask.enTaskStatus.in_progress);
            taskInstance.Priority.Should().Be(clsTask.enTaskPriority.high);
        }
    }

    public class IntegrationTests_ApiFlows : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public IntegrationTests_ApiFlows(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Flow1_CreateProject_AddTask_MarkTaskAsDone_DeleteProject()
        {
            var projectData = new ProjectDTOCreateUpdate($"Flow1 Test Project {Guid.NewGuid()}", "Testing Flow 1 Execution");
            var createProjectResponse = await _client.PostAsJsonAsync("/api/Project/CreateProject", projectData);

            createProjectResponse.StatusCode.Should().Be(HttpStatusCode.Created);
            var createdProject = await createProjectResponse.Content.ReadFromJsonAsync<ProjectDTO>();
            createdProject.Should().NotBeNull();
            int projectId = createdProject!.Id;

            var taskData = new TaskDTOCreateUpdate(
                projectId: projectId,
                title: "Flow1 Test Task",
                description: "Task under Flow1 Project",
                status: "todo",
                priority: "high",
                dueDate: DateTime.Today.AddDays(3)
            );
            var createTaskResponse = await _client.PostAsJsonAsync("/api/Task/CreateTask", taskData);

            createTaskResponse.StatusCode.Should().Be(HttpStatusCode.Created);
            var createdTask = await createTaskResponse.Content.ReadFromJsonAsync<TaskDTO>();
            createdTask.Should().NotBeNull();
            createdTask!.Title.Should().Be("Flow1 Test Task");
            createdTask.Status.Should().Be("todo");
            int taskId = createdTask.Id;

            var updatedTaskData = new TaskDTOCreateUpdate(
                projectId: projectId,
                title: "Flow1 Test Task",
                description: "Task under Flow1 Project",
                status: "done",
                priority: "high",
                dueDate: DateTime.Today.AddDays(3)
            );
            var updateTaskResponse = await _client.PutAsJsonAsync($"/api/Task/UpdateTask?taskId={taskId}", updatedTaskData);

            updateTaskResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            var updatedTask = await updateTaskResponse.Content.ReadFromJsonAsync<TaskDTO>();
            updatedTask.Should().NotBeNull();
            updatedTask!.Status.Should().Be("done");

            var deleteProjectResponse = await _client.DeleteAsync($"/api/Project/DeleteProject?id={projectId}");
            deleteProjectResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var getProjectResponse = await _client.GetAsync($"/api/Project/Find?id={projectId}");
            getProjectResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Flow2_FilterTasksByStatusAndPriority()
        {
            string status = "todo";
            string priority = "high";

            var response = await _client.GetAsync($"/api/Task/Tasks?page=1&limit=10&status={status}&priority={priority}");

            if (response.StatusCode == HttpStatusCode.OK)
            {
                var result = await response.Content.ReadFromJsonAsync<TasksPaginatedResponse>();
                result.Should().NotBeNull();
                result!.Data.Should().NotBeNull();

                foreach (var task in result.Data)
                {
                    task.Status.ToLower().Should().Be(status);
                    task.Priority.ToLower().Should().Be(priority);
                }
            }
            else
            {
                response.StatusCode.Should().Be(HttpStatusCode.NotFound);
            }
        }

        [Fact]
        public async Task Flow3_SearchTasksAndVerifyPagination()
        {
            byte page = 1;
            byte limit = 5;
            string search = "Test";

            var response = await _client.GetAsync($"/api/Task/Tasks?page={page}&limit={limit}&search={search}");

            if (response.StatusCode == HttpStatusCode.OK)
            {
                var result = await response.Content.ReadFromJsonAsync<TasksPaginatedResponse>();
                result.Should().NotBeNull();
                result!.Pagination.Should().NotBeNull();

                result.Pagination.Page.Should().Be(page);
                result.Pagination.Limit.Should().Be(limit);
                result.Pagination.Total.Should().BeGreaterThanOrEqualTo(0);
                result.Pagination.TotalPages.Should().Be((int)Math.Ceiling((double)result.Pagination.Total / limit));
            }
            else
            {
                response.StatusCode.Should().Be(HttpStatusCode.NotFound);
            }
        }
    }

    public class TasksPaginatedResponse
    {
        public List<TaskDTO> Data { get; set; } = new List<TaskDTO>();
        public PaginationMetadata Pagination { get; set; } = new PaginationMetadata();
    }

    public class PaginationMetadata
    {
        public byte Page { get; set; }
        public byte Limit { get; set; }
        public int Total { get; set; }
        public int TotalPages { get; set; }
    }
}