using GenericRepository.GenericRepository;
using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Services.Users
{
    public class ReviewServices : IReviewServices
    {
        private readonly IGenericRepository<Review, string> reviewRepo;
        public ReviewServices(IGenericRepository<Review, string> reviewRepo)
        {
            this.reviewRepo = reviewRepo;
        }

        public bool AddReview(Review review)
        {
            if (review.ReviewId == null || review.Rating == null || review.ReviewContent == null)
                throw new ArgumentException("Review is null");
            int result= reviewRepo.Insert(review);
            return result > 0;
        }

        public bool deleteReview(string reviewId)
        {
            if (reviewId == null)
                throw new ArgumentNullException("ReviewId is null");
            var review =reviewRepo.SelectWithKey(reviewId);
            review.IsDelete = true;
            int result=reviewRepo.Update(review);
            return result > 0;
        }

        public Review getReviewById(string reviewId)
        {
            if (reviewId == null)
                throw new ArgumentNullException("ReviewId is null");
            var review = reviewRepo.SelectWithKey(reviewId);
            if (review == null)
                throw new ArgumentException("Review is null");
            return review;
        }

        public IEnumerable<Review> getReviews()
        {
            return reviewRepo.Select().Where(x=>x.IsDelete==false).ToList();
        }

        public bool updateReview(Review review)
        {
            if (review.ReviewId == null || review.Rating == null || review.ReviewContent == null)
                throw new ArgumentException("Review is null");
            int result = reviewRepo.Update(review);
            return result > 0;
        }
    }
}
