using FluentAssertions;
using Moq;
using ProjectTaskManager.Application.Features.Projects.Commands;
using ProjectTaskManager.Application.Features.Projects.Handlers;
using ProjectTaskManager.Application.Features.Projects.Queries;
using ProjectTaskManager.Application.Interfaces;
using ProjectTaskManager.Domain.Entities;
using ProjectTaskManager.Domain.Interfaces;
using Xunit;
namespace ProjectTaskManager.UnitTests.Features.Projects;

public class ProjectHandlersTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<ICurrentUserService> _currentUserMock;
    private readonly Mock<IProjectRepository> _projectRepositoryMock;

    public ProjectHandlersTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _currentUserMock = new Mock<ICurrentUserService>();
        _projectRepositoryMock = new Mock<IProjectRepository>();

        _unitOfWorkMock.Setup(u => u.Projects).Returns(_projectRepositoryMock.Object);
    }

    [Fact]
    public async Task CreateProjectCommandHandler_ShouldCreateProject_WhenUserIsAuthenticated()
    {
        var userId = Guid.NewGuid();
        _currentUserMock.Setup(c => c.IsAuthenticated).Returns(true);
        _currentUserMock.Setup(c => c.UserId).Returns(userId);
        _currentUserMock.Setup(c => c.Email).Returns("user@example.com");

        var handler = new CreateProjectCommandHandler(_unitOfWorkMock.Object, _currentUserMock.Object);
        var command = new CreateProjectCommand("Test Project", "Test Description");

        var result = await handler.Handle(command, CancellationToken.None);

        result.Success.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Name.Should().Be("Test Project");
        result.Data.UserId.Should().Be(userId);
    }

    [Fact]
    public async Task CreateProjectCommandHandler_ShouldReturnFailure_WhenUserIsNotAuthenticated()
    {
        _currentUserMock.Setup(c => c.IsAuthenticated).Returns(false);

        var handler = new CreateProjectCommandHandler(_unitOfWorkMock.Object, _currentUserMock.Object);
        var command = new CreateProjectCommand("Test Project", "Test Description");

        var result = await handler.Handle(command, CancellationToken.None);

        result.Success.Should().BeFalse();
        result.Message.Should().Contain("not authenticated");
    }

    [Fact]
    public async Task GetAllProjectsQueryHandler_ShouldReturnUserProjects_WhenUserIsNotAdmin()
    {
        var userId = Guid.NewGuid();
        _currentUserMock.Setup(c => c.IsAuthenticated).Returns(true);
        _currentUserMock.Setup(c => c.UserId).Returns(userId);
        _currentUserMock.Setup(c => c.Role).Returns("User");

        var projects = new List<Project>
        {
            new() { Id = Guid.NewGuid(), Name = "Project 1", Description = "Desc 1", UserId = userId, CreatedAt = DateTime.UtcNow },
            new() { Id = Guid.NewGuid(), Name = "Project 2", Description = "Desc 2", UserId = userId, CreatedAt = DateTime.UtcNow }
        };

        _projectRepositoryMock.Setup(r => r.GetProjectsByUserIdAsync(userId)).ReturnsAsync(projects);

        var handler = new GetAllProjectsQueryHandler(_unitOfWorkMock.Object, _currentUserMock.Object);
        var result = await handler.Handle(new GetAllProjectsQuery(), CancellationToken.None);

        result.Success.Should().BeTrue();
        result.Data.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAllProjectsQueryHandler_ShouldReturnAllProjects_WhenUserIsAdmin()
    {
        var adminId = Guid.NewGuid();
        _currentUserMock.Setup(c => c.IsAuthenticated).Returns(true);
        _currentUserMock.Setup(c => c.UserId).Returns(adminId);
        _currentUserMock.Setup(c => c.Role).Returns("Admin");

        var projects = new List<Project>
        {
            new() { Id = Guid.NewGuid(), Name = "Project 1", Description = "Desc 1", UserId = Guid.NewGuid(), CreatedAt = DateTime.UtcNow },
            new() { Id = Guid.NewGuid(), Name = "Project 2", Description = "Desc 2", UserId = Guid.NewGuid(), CreatedAt = DateTime.UtcNow }
        };

        _projectRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(projects.AsEnumerable());
        var handler = new GetAllProjectsQueryHandler(_unitOfWorkMock.Object, _currentUserMock.Object);
        var result = await handler.Handle(new GetAllProjectsQuery(), CancellationToken.None);

        result.Success.Should().BeTrue();
        result.Data.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetProjectByIdQueryHandler_ShouldReturnProject_WhenUserOwnsIt()
    {
        var userId = Guid.NewGuid();
        var projectId = Guid.NewGuid();
        _currentUserMock.Setup(c => c.UserId).Returns(userId);
        _currentUserMock.Setup(c => c.Role).Returns("User");

        var project = new Project
        {
            Id = projectId,
            Name = "Test Project",
            Description = "Test Description",
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
            Tasks = new List<ProjectTask>()
        };

        _projectRepositoryMock.Setup(r => r.GetProjectWithTasksAsync(projectId)).ReturnsAsync(project);

        var handler = new GetProjectByIdQueryHandler(_unitOfWorkMock.Object, _currentUserMock.Object);
        var result = await handler.Handle(new GetProjectByIdQuery(projectId), CancellationToken.None);

        result.Success.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Id.Should().Be(projectId);
    }

    [Fact]
    public async Task UpdateProjectCommandHandler_ShouldUpdateProject_WhenUserOwnsProject()
    {
        var userId = Guid.NewGuid();
        var projectId = Guid.NewGuid();
        _currentUserMock.Setup(c => c.UserId).Returns(userId);
        _currentUserMock.Setup(c => c.Role).Returns("User");
        _currentUserMock.Setup(c => c.Email).Returns("user@example.com");

        var project = new Project
        {
            Id = projectId,
            Name = "Old Name",
            Description = "Old Desc",
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        _projectRepositoryMock.Setup(r => r.GetByIdAsync(projectId)).ReturnsAsync(project);

        var handler = new UpdateProjectCommandHandler(_unitOfWorkMock.Object, _currentUserMock.Object);
        var command = new UpdateProjectCommand(projectId, "New Name", "New Desc");

        var result = await handler.Handle(command, CancellationToken.None);

        result.Success.Should().BeTrue();
        result.Data!.Name.Should().Be("New Name");
        result.Data.Description.Should().Be("New Desc");
    }

    [Fact]
    public async Task UpdateProjectCommandHandler_ShouldReturnFailure_WhenUserDoesNotOwnProject()
    {
        var userId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var projectId = Guid.NewGuid();
        _currentUserMock.Setup(c => c.UserId).Returns(userId);
        _currentUserMock.Setup(c => c.Role).Returns("User");

        var project = new Project
        {
            Id = projectId,
            Name = "Test Project",
            Description = "Test Desc",
            UserId = otherUserId,
            CreatedAt = DateTime.UtcNow
        };

        _projectRepositoryMock.Setup(r => r.GetByIdAsync(projectId)).ReturnsAsync(project);

        var handler = new UpdateProjectCommandHandler(_unitOfWorkMock.Object, _currentUserMock.Object);
        var command = new UpdateProjectCommand(projectId, "New Name", "New Desc");

        var result = await handler.Handle(command, CancellationToken.None);

        result.Success.Should().BeFalse();
        result.Message.Should().Contain("permission");
    }

    [Fact]
    public async Task DeleteProjectCommandHandler_ShouldDeleteProject_WhenUserOwnsProject()
    {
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

        var handler = new DeleteProjectCommandHandler(_unitOfWorkMock.Object, _currentUserMock.Object);
        var result = await handler.Handle(new DeleteProjectCommand(projectId), CancellationToken.None);

        result.Success.Should().BeTrue();
        result.Message.Should().Contain("deleted successfully");
    }

    [Fact]
    public async Task DeleteProjectCommandHandler_ShouldReturnFailure_WhenUserDoesNotOwnProject()
    {
        var userId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var projectId = Guid.NewGuid();
        _currentUserMock.Setup(c => c.UserId).Returns(userId);
        _currentUserMock.Setup(c => c.Role).Returns("User");

        var project = new Project
        {
            Id = projectId,
            Name = "Test Project",
            UserId = otherUserId,
            CreatedAt = DateTime.UtcNow
        };

        _projectRepositoryMock.Setup(r => r.GetByIdAsync(projectId)).ReturnsAsync(project);

        var handler = new DeleteProjectCommandHandler(_unitOfWorkMock.Object, _currentUserMock.Object);
        var result = await handler.Handle(new DeleteProjectCommand(projectId), CancellationToken.None);

        result.Success.Should().BeFalse();
        result.Message.Should().Contain("permission");
    }
}