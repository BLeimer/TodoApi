using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Todo.Core.Entities.TodoItems;
using Todo.Core.Enum;

namespace Todo.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TodoController : ControllerBase
    {
        private readonly ITodoItemService _service;
        private readonly IMapper _mapper;

        public TodoController(ITodoItemService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            int userId = GetAuthenticatedUserId();

            var items = await _service.GetAllAsync();
            var filtered = items.Where(t => t.UserId == userId);

            return Ok(filtered);
        }


        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            int userId = GetAuthenticatedUserId();

            var item = await _service.GetByIdAsync(id);

            if (item == null || item.UserId != userId)
                return Forbid(); 

            return Ok(item);
        }


        [HttpPost]
        public async Task<IActionResult> Create(TodoItemDtoResponse dto)
        {
            int userId = GetAuthenticatedUserId();

            var item = _mapper.Map<TodoItem>(dto);
            item.Date = DateTime.Now;
            item.Status = Core.Enum.Status.Pending;
            item.UserId = userId;        

            await _service.AddAsync(item);

            var itemRequest = _mapper.Map<TodoItemDtoRequest>(item);

            return CreatedAtAction(nameof(GetById), new { id = item.Id }, itemRequest);
        }


        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, TodoItemDtoResponse dto)
        {
            int userId = GetAuthenticatedUserId();

            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();

            // Validar dueño del item
            if (item.UserId != userId) return Forbid();

            // Actualizar solo los campos editables
            item.Description = dto.Description;

            await _service.UpdateAsync(item);

            var itemResponse = _mapper.Map<TodoItemDtoRequest>(item);
            return Ok(itemResponse);
        }


        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            int userId = GetAuthenticatedUserId();

            var item = await _service.GetByIdAsync(id);

            if (item == null) return NotFound();

            bool isOwner = item.UserId == userId;
            if (!isOwner)
                return Forbid();

            await _service.DeleteAsync(id);
            return Ok("Item eliminado");
        }


        [HttpPost("/update-status/{id}")]
        public async Task<IActionResult> UpdateStatus(int id)
        {
            if (id <= 0) return BadRequest("Id inválido");

            int userId = GetAuthenticatedUserId();

            var todoItem = await _service.GetByIdAsync(id);

            if (todoItem == null || todoItem.UserId != userId)
                return Forbid();

            todoItem.Status = Status.Completed;


            await _service.UpdateAsync(todoItem);
            return Ok("Estado actualizado");
        }

        [HttpPost("/delete-item/{id}")]
        public async Task<IActionResult> deleteItem(int id)
        {
            if (id <= 0) return BadRequest("Id inválido");

            int userId = GetAuthenticatedUserId();

            var todoItem = await _service.GetByIdAsync(id);

            if (todoItem == null || todoItem.UserId != userId)
                return Forbid();

            todoItem.Status = Status.Deleted;


            await _service.UpdateAsync(todoItem);
            return Ok("Item eliminado");
        }

        private int GetAuthenticatedUserId()
        {
            return int.Parse(User.FindFirst("userId")!.Value);
        }

    }

}
