using System.Linq.Expressions;
using ProjectTaskManager.Domain.Common;

namespace ProjectTaskManager.Domain.Interfaces;

public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
    Task<bool> ExistsAsync(Guid id);
}

public interface IProjectRepository : IRepository<Entities.Project>
{
    Task<IEnumerable<Entities.Project>> GetProjectsByUserIdAsync(Guid userId);
    Task<Entities.Project?> GetProjectWithTasksAsync(Guid id);
}

public interface ITaskRepository : IRepository<Entities.ProjectTask>
{
    Task<IEnumerable<Entities.ProjectTask>> GetTasksByProjectIdAsync(Guid projectId);
    Task<Entities.ProjectTask?> GetTaskWithProjectAsync(Guid id);
}

public interface IUserRepository : IRepository<Entities.User>
{
    Task<Entities.User?> GetByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
}
