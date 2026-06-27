using Microsoft.EntityFrameworkCore;
using ProjectTaskManager.Domain.Entities;
using ProjectTaskManager.Domain.Interfaces;
using ProjectTaskManager.Infrastructure.Data;

namespace ProjectTaskManager.Infrastructure.Repositories;

public class TaskRepository : Repository<ProjectTask>, ITaskRepository
{
    public TaskRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<ProjectTask>> GetTasksByProjectIdAsync(Guid projectId)
    {
        return await _dbSet
            .Where(t => t.ProjectId == projectId)
            .Include(t => t.Project)
            .OrderBy(t => t.DueDate)
            .ToListAsync();
    }

    public async Task<ProjectTask?> GetTaskWithProjectAsync(Guid id)
    {
        return await _dbSet
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == id);
    }
}
