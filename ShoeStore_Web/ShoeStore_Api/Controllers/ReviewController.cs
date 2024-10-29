using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Models.IActionResult.Brand;
using ShoeStore_Api.Models.IActionResult.Categories;
using ShoeStore_Api.Models.Tables;
using ShoeStore_Api.Services.Products;
using ShoeStore_Api.Services.Users;
using System.Security.Claims;

namespace ShoeStore_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewServices _reviewServices;
        private readonly IUserServices _userServices;
        private readonly IProductServices _productServices;
        public ReviewController(IReviewServices reviewServices,IUserServices userServices,IProductServices productServices)
        {
            _reviewServices = reviewServices;
            _userServices = userServices;
            _productServices = productServices;
        }

        [HttpGet]
        [Route("All")]
        public IActionResult getAllByProductId(string productId)
        {
            var product = _productServices.getProductById(productId);
            if(product == null)
            {
                StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Product doesn't existed!" });
            }
            try
            {
                var reviews = _reviewServices.getReviews().Where(x=>x.ProductId==productId);
                List<ReviewResponse> reviewsView = new List<ReviewResponse>();
                foreach (var item in reviews)
                {
                    reviewsView.Add(new ReviewResponse
                    {
                        ReviewId=item.ReviewId,
                        ProductId=item.ProductId,
                        UserId=item.UserId,
                        ReviewContent=item.ReviewContent,
                        Rating=item.Rating,
                    });
                }
                return Ok(reviewsView);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("Create")]
        public IActionResult createReview([FromBody] CreateReviewModel model)
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var userLogin =_userServices.GetUserByEmail(email);

            Review review = new Review()
            {
                ReviewId= Guid.NewGuid().ToString(),
                ProductId= model.ProductId,
                UserId = userLogin.UserId,
                ReviewContent=model.ReviewContent,
                Rating=model.Rating,
                IsDelete=false,
            };
            try{
                _reviewServices.AddReview(review);
            }catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Review creation failed! Please check review details and try again." });
            }
            

            return Ok(new Response { Status = "Success", Message = "Review created successfully!" });
        }

        [Authorize]
        [HttpPost]
        [Route("Update")]
        public IActionResult updateReview([FromBody] UpdateReviewModel model)
        {

            var review=_reviewServices.getReviewById(model.ReviewId);
            if(review == null)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Review doen't exist" });
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var userLogin = _userServices.GetUserByEmail(email);
            if (userLogin.UserId != review.UserId)
                return Unauthorized(new Response { Status = "Error", Message = "you don't have permission here" });

            review.ReviewContent = model.ReviewContent;
            review.Rating = model.Rating;
            try
            {
                _reviewServices.updateReview(review);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Review update failed! Please check review details and try again." });
            }


            return Ok(new Response { Status = "Success", Message = "Review update successfully!" });
        }

        [Authorize]
        [HttpPost]
        [Route("Delete")]
        public IActionResult deleteReview(string reviewId)
        {
            var review = _reviewServices.getReviewById(reviewId);
            if (review == null)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Review doesn't exist!" });
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var userLogin = _userServices.GetUserByEmail(email);
            if (userLogin.UserId != review.UserId)
                return Unauthorized(new Response { Status = "Error", Message = "you don't have permission here" });
            try
            {
                _reviewServices.deleteReview(reviewId);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Review delete failed! Please check review details and try again." });
            }
            return Ok(new Response { Status = "Success", Message = "Review update successfully!" });
        }


    }
}
