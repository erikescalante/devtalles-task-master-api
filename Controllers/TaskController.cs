using Microsoft.AspNetCore.Mvc;
using TaskMasterAPI.Services;

namespace TaskMasterAPI.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class TaskController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Task>> GetTasks() => Ok(TaskDataStore.Current.Tasks);
    
    [HttpGet("{id}")]
    public ActionResult<Models.Task> GetTask(int id)
    {
        Models.Task? task = TaskDataStore.Current.Tasks.FirstOrDefault(t => t.Id == id);
        if (task is null) return NotFound("404: Task not found");

        return Ok(task);
    }

}