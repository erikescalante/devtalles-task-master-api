using Microsoft.AspNetCore.Mvc;
using TaskMasterAPI.Models;
using TaskMasterAPI.Services;
using Task = System.Threading.Tasks.Task;

namespace TaskMasterAPI.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class TaskController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Task>> GetTasks() => Ok(TaskDataStore.Current.Tasks);
    
    [HttpGet("{id:int}")]
    public ActionResult<Models.Task> GetTask(int id)
    {
        Models.Task? task = TaskDataStore.Current.Tasks.FirstOrDefault(t => t.Id == id);
        if (task is null) return NotFound("404: Task not found");

        return Ok(task);
    }

    [HttpPost]
    public ActionResult<Models.Task> CreateTask(TaskInsert taskInsert)
    {
        var newTask = new Models.Task
        {
            Id = TaskDataStore.Current.Tasks.Max(t => t.Id) + 1,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
            Title = taskInsert.Title,
            Description = taskInsert.Description
        };
        TaskDataStore.Current.Tasks.Add(newTask);
        return Ok(newTask);
    }

    [HttpPut]
    [Route("{id:int}")]
    public ActionResult<Models.Task> UpdateTask(int id, TaskInsert taskInsert)
    {
        Models.Task? task = TaskDataStore.Current.Tasks.FirstOrDefault(t => t.Id == id);
        if (task is null) return NotFound("404: Task not found");

        task.Title = taskInsert.Title;
        task.Description = taskInsert.Description;
        task.UpdatedAt = DateTime.Now;
        return task;
    }

    [HttpDelete]
    [Route("{id:int}")]
    public ActionResult<Models.Task> DeleteTask(int id)
    {
        Models.Task? task = TaskDataStore.Current.Tasks.FirstOrDefault(t => t.Id == id);
        if (task is null) return NotFound("404: Task not found");

        TaskDataStore.Current.Tasks.Remove(task);
        return NoContent();
    }
}