using Dapper;
using Domain.Common;
using Domain.Models;
using Infrastructure.Interfaces;
using System.Data;
using System.Text;

namespace Infrastructure.Repositories;
public class TaskRepository : ITaskRepository
{
    private readonly IDbConnection _connection;

    public TaskRepository(IDbConnection connection)
    {
        _connection = connection;
    }

    public async Task CreateTaskAsync(TaskModel task)
    {
        string sql = @"INSERT INTO TASK (ID, NAME, DESCRIPTION, PRIORITY, LIMITDATE, STATUS) 
                                 VALUES (@ID, @NAME, @DESCRIPTION, @PRIORITY, @LIMITDATE, @STATUS)";

        var sqlParams = new
        {
            ID = task.Id,
            NAME = task.Name,
            DESCRIPTION = task.Description,
            PRIORITY = task.Priority.ToString(),
            LIMITDATE = task.LimitDate,
            STATUS = task.Status.ToString()
        };

        int result = await _connection.ExecuteAsync(sql, sqlParams);
    }

    public async Task DeleteTaskAsync(Guid id)
    {
        string sql = $"DELETE FROM TASK WHERE ID = @ID";

        var result = await _connection.ExecuteAsync(sql, new { ID = id });
    }

    public async Task<TaskModel?> GetTaskByIdAsync(Guid id)
    {
        string sql = @"SELECT ID, NAME, DESCRIPTION, PRIORITY, LIMITDATE, STATUS 
                        FROM TASK WHERE ID = @ID";

        var task = await _connection.QueryFirstOrDefaultAsync<TaskModel>(sql, new { ID = id });

        return task;

    }

    public async Task<PaginatedResult<TaskModel>> GetTasksAsync(TaskFilterModel filter)
    {
        var orderBy = filter.SortBy switch
        {
            "Priority" => "CASE PRIORITY WHEN 'High' THEN 1 WHEN 'Medium' THEN 2 WHEN 'Low' THEN 3 END",
            "Status" => "CASE STATUS WHEN 'PastDue' THEN 1  WHEN 'Waiting' THEN 2 WHEN 'InProgress' THEN 3 WHEN 'Completed' THEN 4 END",
            "LimitDate" => "LIMITDATE",
            "Name" => "NAME",
            _ => "CASE PRIORITY WHEN 'High' THEN 1 WHEN 'Medium' THEN 2 WHEN 'Low' THEN 3 END"
        };

        var where = new StringBuilder();

        where.Append("WHERE 1 = 1 ");

        if (!string.IsNullOrWhiteSpace(filter.Name))
            where.Append(" AND NAME LIKE @NAME");

        if (filter.Priority.HasValue)
            where.Append(" AND PRIORITY = @PRIORITY");

        if (filter.Status.HasValue)
            where.Append(" AND STATUS = @STATUS");

        if (filter.LimitDate.HasValue)
            where.Append(" AND LIMITDATE = @LIMITDATE");

        var sql = $"""
            SELECT ID, NAME, DESCRIPTION, PRIORITY, LIMITDATE, STATUS
            FROM TASK
            {where}
            ORDER BY {orderBy} {(filter.Descending ? "DESC" : "ASC")}, ID ASC
            OFFSET @OFFSET ROWS
            FETCH NEXT @PAGESIZE ROWS ONLY
            """;

        var sqlParams = new
        {
            NAME = $"%{filter.Name}%",
            PRIORITY = filter.Priority?.ToString(),
            STATUS = filter.Status?.ToString(),
            LIMITDATE = filter.LimitDate,
            OFFSET = (filter.PageNumber - 1) * filter.PageSize,
            PAGESIZE = filter.PageSize
        };

        var tasks = await _connection.QueryAsync<TaskModel>(sql.ToString(), sqlParams);

        var totalTasks = await _connection.ExecuteScalarAsync<int>($"SELECT COUNT(*) FROM TASK {where}", sqlParams);

        return new PaginatedResult<TaskModel>
        {
            Items = tasks.ToList(),
            TotalItems = totalTasks,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize,
            TotalPages = (int)Math.Ceiling((double)totalTasks / filter.PageSize)
        };
    }

    public async Task UpdateTaskAsync(TaskModel task)
    {
        string sql = @"UPDATE TASK SET 
                            NAME = @NAME,
                            DESCRIPTION = @DESCRIPTION,
                            PRIORITY = @PRIORITY,
                            LIMITDATE = @LIMITDATE,
                            STATUS = @STATUS
                            WHERE ID = @ID";

        var sqlParams = new
        {
            NAME = task.Name,
            DESCRIPTION = task.Description,
            PRIORITY = task.Priority.ToString(),
            LIMITDATE = task.LimitDate,
            STATUS = task.Status.ToString(),
            ID = task.Id
        };

        var result = await _connection.ExecuteAsync(sql, sqlParams);

    }
}
