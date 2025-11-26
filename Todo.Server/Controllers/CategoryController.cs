using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Todo.Core.Entities.Categories;
using Todo.Core.Entities.TodoItems;

namespace Todo.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _service;
        private readonly IMapper _mapper;

        public CategoryController(ICategoryService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();

            return Ok(result);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _service.GetByIdAsync(id);

            if (item == null) return Forbid();

            var itemRequest = _mapper.Map<CategoryDtoRequest>(item);

            return Ok(itemRequest);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CategoryDtoResponse dto)
        {
            var item = _mapper.Map<Category>(dto);

            await _service.AddAsync(item);

            var itemRequest = _mapper.Map<CategoryDtoRequest>(item);

            return CreatedAtAction(nameof(GetById), new { id = item.Id }, itemRequest);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CategoryDtoResponse dto)
        {

            var item = await _service.GetByIdAsync(id);

            if (item == null) return NotFound("No existe esta categoria");

            item.Name = dto.Name;

            await _service.UpdateAsync(item);

            var itemRequest = _mapper.Map<CategoryDtoResponse>(item);
            return Ok(itemRequest);

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _service.GetByIdAsync(id);

            if (item == null) return NotFound("No existe un item con este id");

            await _service.DeleteAsync(id);

            return Ok("Item Eliminado");
        }

    }
}
