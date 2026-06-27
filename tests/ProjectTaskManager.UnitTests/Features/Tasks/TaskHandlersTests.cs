using FluentAssertions;
using Moq;
using ProjectTaskManager.Application.Features.Tasks.Commands;
using ProjectTaskManager.Application.Features.Tasks.Handlers;
using ProjectTaskManager.Application.Features.Tasks.Queries;
using ProjectTaskManager.Application.Interfaces;
using ProjectTaskManager.Domain.Entities;
using ProjectTaskManager.Domain.Interfaces;
using Xunit;

namespace ProjectTaskManager.UnitTests.Features.Tasks;

public class TaskHandlersTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<ICurrentUserService> _currentUserMock;
    private readonly Mock<ITaskRepository> _taskRepositoryMock;
    private readonly Mock<IProjectRepository> _projectRepositoryMock;

    public TaskHandlersTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _currentUserMock = new Mock<ICurrentUserService>();
        _taskRepositoryMock = new Mock<ITaskRepository>();
        _projectRepositoryMock = new Mock<IProjectRepository>();

        _unitOfWorkMock.Setup(u => u.Tasks).Returns(_taskRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.Projects).Returns(_projectRepositoryMock.Object);
    }

    [Fact]
    public async Task CreateTaskCommandHandler_ShouldCreateTask_WhenProjectExistsAndUserOwnsIt()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var projectId = Guid.NewGuid();
        _currentUserMock.Setup(c => c.UserId).Returns(userId);
        _currentUserMock.Setup(c => c.Role).Returns("User");

        var project = new Project
        {
            Id = projectId,
            Name = "Test Project",
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        _projectRepositoryMock.Setup(r => r.GetByIdAsync(projectId)).ReturnsAsync(project);

        var handler = new CreateTaskCommandHandler(_unitOfWorkMock.Object, _currentUserMock.Object);
        var command = new CreateTaskCommand(
            "Test Task",
            "Test Description",
            DateTime.UtcNow.AddDays(7),
            TaskPriority.Medium,
            projectId);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Title.Should().Be("Test Task");
        result.Data.Status.Should().Be("Pending");
    }

    [Fact]
    public async Task UpdateTaskStatusCommandHandler_ShouldUpdateStatus_WhenUserOwnsTask()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var taskId = Guid.NewGuid();
        _currentUserMock.Setup(c => c.UserId).Returns(userId);
        _currentUserMock.Setup(c => c.Role).Returns("User");

        var project = new Project
        {
            Id = Guid.NewGuid(),
            Name = "Test Project",
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        var task = new ProjectTask
        {
            Id = taskId,
            Title = "Test Task",
            Status = Domain.Entities.TaskStatus.Pending,
            Project = project,
            ProjectId = project.Id,
            CreatedAt = DateTime.UtcNow
        };

        _taskRepositoryMock.Setup(r => r.GetTaskWithProjectAsync(taskId)).ReturnsAsync(task);

        var handler = new UpdateTaskStatusCommandHandler(_unitOfWorkMock.Object, _currentUserMock.Object);
        var command = new UpdateTaskStatusCommand(taskId, Domain.Entities.TaskStatus.Completed);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data!.Status.Should().Be("Completed");
    }

    [Fact]
    public async Task GetTasksByProjectQueryHandler_ShouldReturnTasks_WhenUserOwnsProject()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var projectId = Guid.NewGuid();
        _currentUserMock.Setup(c => c.UserId).Returns(userId);
        _currentUserMock.Setup(c => c.Role).Returns("User");

        var project = new Project
        {
            Id = projectId,
            Name = "Test Project",
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        var tasks = new List<ProjectTask>
        {
            new() { Id = Guid.NewGuid(), Title = "Task 1", Status = Domain.Entities.TaskStatus.Pending, ProjectId = projectId, DueDate = DateTime.UtcNow.AddDays(1), Priority = TaskPriority.High, CreatedAt = DateTime.UtcNow },
            new() { Id = Guid.NewGuid(), Title = "Task 2", Status = Domain.Entities.TaskStatus.InProgress, ProjectId = projectId, DueDate = DateTime.UtcNow.AddDays(3), Priority = TaskPriority.Medium, CreatedAt = DateTime.UtcNow }
        };

        _projectRepositoryMock.Setup(r => r.GetByIdAsync(projectId)).ReturnsAsync(project);
        _taskRepositoryMock.Setup(r => r.GetTasksByProjectIdAsync(projectId)).ReturnsAsync(tasks);

        var handler = new GetTasksByProjectQueryHandler(_unitOfWorkMock.Object, _currentUserMock.Object);

        // Act
        var result = await handler.Handle(new GetTasksByProjectQuery(projectId), CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().HaveCount(2);
    }

    [Fact]
    public async Task DeleteTaskCommandHandler_ShouldDeleteTask_WhenUserOwnsTask()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var taskId = Guid.NewGuid();
        _currentUserMock.Setup(c => c.UserId).Returns(userId);
        _currentUserMock.Setup(c => c.Role).Returns("User");

        var project = new Project
        {
            Id = Guid.NewGuid(),
            Name = "Test Project",
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        var task = new ProjectTask
        {
            Id = taskId,
            Title = "Test Task",
            Project = project,
            ProjectId = project.Id,
            CreatedAt = DateTime.UtcNow
        };

        _taskRepositoryMock.Setup(r => r.GetTaskWithProjectAsync(taskId)).ReturnsAsync(task);

        var handler = new DeleteTaskCommandHandler(_unitOfWorkMock.Object, _currentUserMock.Object);

        // Act
        var result = await handler.Handle(new DeleteTaskCommand(taskId), CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Message.Should().Contain("deleted successfully");
    }
}
