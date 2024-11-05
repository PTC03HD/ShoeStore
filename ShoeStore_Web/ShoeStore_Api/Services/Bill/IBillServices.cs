using ShoeStore_Api.Models;
using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Services.Brands
{
    public interface IBillServices
    {
        public IEnumerable<Bill> getBills();

        public bool AddBill(Bill bill);

        public bool UpdateBill(Bill bill);

        public bool DeleteBill(string billId);

        public Bill GetBillById(string billId);

        public Bill GetBillByUserId(string userId);
    }
}
