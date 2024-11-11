using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ShoeStore_Api.Models;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Models.IActionResult.Brand;
using ShoeStore_Api.Models.Tables;
using ShoeStore_Api.Services.Brands;

namespace ShoeStore_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandController : ControllerBase
    {
        private readonly IBrandServices _brandManger;
        public BrandController(IBrandServices brandManger)
        {
            _brandManger = brandManger;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Route("Create")]
        public IActionResult createBrand([FromBody] CreateBrandModel model)
        {
            var brandExist = _brandManger.getBrandByName(model.Name);
            if (brandExist != null)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Brand already exists!" });

            Brand brand = new Brand()
            {
                BrandId = Guid.NewGuid().ToString(),
                BrandName = model.Name,
            };
            //tao user moi
            var result = _brandManger.AddBrand(brand);
            if (!result)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Brand creation failed! Please check brand details and try again." });

            return Ok(new Response { Status = "Success", Message = "Brand created successfully!" });
        }

        [HttpGet]
        public IActionResult getAll()
        {
            try
            {
                var brands= _brandManger.getBrands();
                List<BrandResponse> brandsView = new List<BrandResponse>();
                foreach (var item in brands)
                {
                    brandsView.Add(new BrandResponse
                    {
                        Id= item.BrandId,
                        Name =item.BrandName
                    });
                }
                return Ok(brandsView);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [Authorize(Roles ="Admin")]
        [HttpPost]
        [Route("Update")]
        public IActionResult update([FromBody]UpdateBrandModel model)
        {
            var brandExist = _brandManger.getBrandById(model.Id);
            if (brandExist == null)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Brand doesn't existed!" });
            if(brandExist.BrandName == model.Name)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Brand existed!" });
            }
            brandExist.BrandName = model.Name;
            var result = _brandManger.updateBrand(brandExist);
            if (!result)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Brand update failed! Please check brand details and try again." });

            return Ok(new Response { Status = "Success", Message = "Brand updated successfully!" });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Route("Delete")]
        public IActionResult delete(string brandId)
        {
            var brandExist = _brandManger.getBrandById(brandId);
            if (brandExist == null)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Brand doesn't existed!" });
            var result = _brandManger.deleteBrand(brandId);
            if (!result)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Brand delete failed! Please check brand details and try again." });

            return Ok(new Response { Status = "Success", Message = "Brand deleted successfully!" });
        }
    }
}
