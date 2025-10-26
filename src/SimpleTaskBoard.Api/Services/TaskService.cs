using Microsoft.EntityFrameworkCore;
using SimpleTaskBoard.src.SimpleTaskBoard.Core.Interfaces;
using SimpleTaskBoard.src.SimpleTaskBoard.Core.Models;
using SimpleTaskBoard.src.SimpleTaskBoard.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace SimpleTaskBoard.src.SimpleTaskBoard.Api.Services
{
    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _db;


        public TaskService(ApplicationDbContext db)
        {
            _db = db;
        }


        public async Task<TaskItem> CreateAsync(TaskItem item)
        {
            var column = await _db.Columns.FindAsync(item.ColumnId);
            if (column == null) throw new ArgumentException("Column not found");


            _db.Tasks.Add(item);
            await _db.SaveChangesAsync();
            return item;
        }


        public async Task<TaskItem> GetAsync(Guid id)
        {
            return await _db.Tasks.Include(t => t.Column).FirstOrDefaultAsync(t => t.Id == id);
        }


        public async Task<IEnumerable<TaskItem>> GetByColumnAsync(Guid columnId, bool sortAlphabetical = false)
        {
            var query = _db.Tasks.Where(t => t.ColumnId == columnId);


            if (sortAlphabetical)
                query = query.OrderByDescending(t => t.Favorite).ThenBy(t => t.Name);
            else
                query = query.OrderBy(t => t.SortOrder);


            return await query.ToListAsync();
        }


        public async Task<TaskItem> UpdateAsync(TaskItem item)
        {
            var existing = await _db.Tasks.FindAsync(item.Id);
            if (existing == null) throw new ArgumentException("Task not found");


            existing.Name = item.Name;
            existing.Description = item.Description;
            existing.Deadline = item.Deadline;
            existing.Favorite = item.Favorite;
            existing.AttachmentUrl = item.AttachmentUrl;
            existing.SortOrder = item.SortOrder;
            existing.ColumnId = item.ColumnId;


            await _db.SaveChangesAsync();
            return existing;
        }


        public async Task DeleteAsync(Guid id)
        {
            var item = await _db.Tasks.FindAsync(id);
            if (item == null) throw new ArgumentException("Task not found");


            _db.Tasks.Remove(item);
            await _db.SaveChangesAsync();
        }


        public async Task MoveTaskAsync(Guid taskId, Guid destinationColumnId, int destinationOrder)
        {
            var task = await _db.Tasks.FindAsync(taskId);
            if (task == null) throw new ArgumentException("Task not found");


            var destColumn = await _db.Columns.FindAsync(destinationColumnId);
            if (destColumn == null) throw new ArgumentException("Destination column not found");


            task.ColumnId = destinationColumnId;
            task.SortOrder = destinationOrder;


            await _db.SaveChangesAsync();
        }
    }
}