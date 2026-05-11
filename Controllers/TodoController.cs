using Microsoft.AspNetCore.Mvc;

namespace TodoListAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private static List<TodoItem> _todos = new List<TodoItem>
        {
            new TodoItem { Id = 1, Title = "Learn ASP.NET Core", IsCompleted = true, Priority = "High" },
            new TodoItem { Id = 2, Title = "Build REST API", IsCompleted = true, Priority = "High" },
            new TodoItem { Id = 3, Title = "Push to GitHub", IsCompleted = false, Priority = "Medium" },
            new TodoItem { Id = 4, Title = "Apply to Capgemini", IsCompleted = true, Priority = "High" },
            new TodoItem { Id = 5, Title = "Practice interview questions", IsCompleted = false, Priority = "High" }
        };

        // GET all todos
        [HttpGet]
        public IActionResult GetAll() => Ok(_todos);

        // GET completed todos only
        [HttpGet("completed")]
        public IActionResult GetCompleted()
        {
            var completed = _todos.Where(t => t.IsCompleted).ToList();
            return Ok(completed);
        }

        // GET pending todos only
        [HttpGet("pending")]
        public IActionResult GetPending()
        {
            var pending = _todos.Where(t => !t.IsCompleted).ToList();
            return Ok(pending);
        }

        // GET todo by ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null)
                return NotFound(new { message = $"Todo {id} not found" });
            return Ok(todo);
        }

        // POST add new todo
        [HttpPost]
        public IActionResult Add([FromBody] TodoItem todo)
        {
            if (string.IsNullOrEmpty(todo.Title))
                return BadRequest(new { message = "Title is required" });
            todo.Id = _todos.Count + 1;
            todo.CreatedAt = DateTime.UtcNow;
            _todos.Add(todo);
            return Ok(new { message = "Todo added!", todo });
        }

        // PUT mark as complete
        [HttpPut("{id}/complete")]
        public IActionResult Complete(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null)
                return NotFound(new { message = $"Todo {id} not found" });
            todo.IsCompleted = true;
            todo.CompletedAt = DateTime.UtcNow;
            return Ok(new { message = $"'{todo.Title}' marked as complete!", todo });
        }

        // PUT update todo
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] TodoItem updated)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null)
                return NotFound(new { message = $"Todo {id} not found" });
            todo.Title = updated.Title;
            todo.Priority = updated.Priority;
            return Ok(new { message = "Todo updated!", todo });
        }

        // DELETE todo
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null)
                return NotFound(new { message = $"Todo {id} not found" });
            _todos.Remove(todo);
            return Ok(new { message = $"'{todo.Title}' deleted!" });
        }

        // GET summary stats
        [HttpGet("summary")]
        public IActionResult GetSummary()
        {
            return Ok(new
            {
                total = _todos.Count,
                completed = _todos.Count(t => t.IsCompleted),
                pending = _todos.Count(t => !t.IsCompleted),
                highPriority = _todos.Count(t => t.Priority == "High"),
                completionRate = $"{(double)_todos.Count(t => t.IsCompleted) / _todos.Count * 100:F0}%"
            });
        }
    }

    public class TodoItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool IsCompleted { get; set; } = false;
        public string Priority { get; set; } = "Medium";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }
    }
}