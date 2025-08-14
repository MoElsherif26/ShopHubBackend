using AutoMapper;
using ShopHubBackend.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using ShopHubBackend.Core.DTOs;
using ShopHubBackend.API.Helper;
using ShopHubBackend.Core.Entities;

namespace ShopHubBackend.API.Controllers
{
    public class CategoriesController : BaseController
    {
        public CategoriesController(IMapper mapper, IUnitOfWork unitOfWork) : base(mapper, unitOfWork)
        {
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAllCategories()
        {
            try
            {
                var categories = await _unitOfWork.CategoryRepository.GetAllAsync();
                var categoriesDTO = _mapper.Map<List<CategoryDTO>>(categories);
                return Ok(categoriesDTO);
            }
            catch
            {
                return BadRequest(new ResponseAPI(400, "Error getting all categories"));
            }
        }

        [HttpGet("get-by-id/{id:int}")]
        public async Task<IActionResult> GetCategoryById([FromRoute] int id)
        {
            try
            {
                var category = await _unitOfWork.CategoryRepository.GetByIdAsync(id);
                var categoryDTO = _mapper.Map<CategoryDTO>(category);
                return Ok(categoryDTO);
            }
            catch
            {
                return BadRequest(new ResponseAPI(400, "Error getting category"));
            }
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddCategory([FromBody] AddCategoryDTO addCategoryDTO)
        {
            try
            {
                var category = _mapper.Map<Category>(addCategoryDTO);
                await _unitOfWork.CategoryRepository.AddAsync(category);
                return Ok(new ResponseAPI(200, "Category added successfully"));
            }
            catch
            {
                return BadRequest(new ResponseAPI(400, "Error adding category"));
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateCategory([FromBody] UpdateCategoryDTO updateCategoryDTO)
        {
            try
            {
                var category = _mapper.Map<Category>(updateCategoryDTO);
                await _unitOfWork.CategoryRepository.UpdateAsync(category);
                return Ok(new ResponseAPI(200, "Category updated successfully"));
            }
            catch
            {
                return BadRequest(new ResponseAPI(400, "Error updating category"));
            }
        }

        [HttpDelete("delete/{id:int}")]
        public async Task<IActionResult> DeleteCategory([FromRoute] int id)
        {
            try
            {
                await _unitOfWork.CategoryRepository.DeleteAsync(id);
                return Ok(new ResponseAPI(200, "Category deleted successfully"));
            }
            catch
            {
                return BadRequest(new ResponseAPI(400, "Error deleting category"));
            }
        }
    }
}
