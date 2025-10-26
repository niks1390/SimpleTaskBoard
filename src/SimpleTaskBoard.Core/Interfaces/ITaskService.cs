using SimpleTaskBoard.src.SimpleTaskBoard.Core.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SimpleTaskBoard.src.SimpleTaskBoard.Core.Interfaces
{
    public interface ITaskService
    {
        Task<TaskItem> CreateAsync(TaskItem item);
        Task<TaskItem> GetAsync(Guid id);
        Task<IEnumerable<TaskItem>> GetByColumnAsync(Guid columnId, bool sortAlphabetical = false);
        Task<TaskItem> UpdateAsync(TaskItem item);
        Task DeleteAsync(Guid id);
        Task MoveTaskAsync(Guid taskId, Guid destinationColumnId, int destinationOrder);
    }
}