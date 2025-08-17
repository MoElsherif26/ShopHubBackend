using AutoMapper;
using ShopHubBackend.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using ShopHubBackend.Core.DTOs;
using ShopHubBackend.API.Helper;

namespace ShopHubBackend.API.Controllers
{
    public class ProductsController : BaseController
    {
        public ProductsController(IMapper mapper, IUnitOfWork unitOfWork) : base(mapper, unitOfWork)
        {
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAllProducts()
        {
            try
            {
                var Products = await _unitOfWork.ProductRepository.GetAllAsync(p => p.Category, p => p.Images);
                var ProductsDTO = _mapper.Map<List<ProductDTO>>(Products);
                return Ok(ProductsDTO);
            }
            catch
            {
                return BadRequest(new ResponseAPI(400, "Error getting all products"));
            }
        }

        [HttpGet("get-by-id/{id:int}")]
        public async Task<IActionResult> GetProductById([FromRoute] int id)
        {
            try
            {
                var product = await _unitOfWork.ProductRepository.GetByIdAsync(id, p => p.Category, p => p.Images);
                var productDTO = _mapper.Map<ProductDTO>(product);
                return Ok(productDTO);
            }
            catch
            {
                return BadRequest(new ResponseAPI(400, "Error getting product"));
            }
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddProduct([FromForm] AddProductDTO addProductDTO)
        {
            try
            {
                await _unitOfWork.ProductRepository.AddAsync(addProductDTO);
                return Ok(new ResponseAPI(200, "Product added successfully"));
            }
            catch
            {
                return BadRequest(new ResponseAPI(400, "Error adding product"));
            }
        }
    }
}
