using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Services.Users
{
    public interface IReviewServices
    {
        public IEnumerable<Review> getReviews();

        public bool AddReview(Review review);

        public bool updateReview(Review review);

        public bool deleteReview(string reviewId);

        public Review getReviewById(string reviewId);

    }
}
