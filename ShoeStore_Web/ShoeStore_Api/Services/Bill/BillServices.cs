using GenericRepository.GenericRepository;
using ShoeStore_Api.Models;
using ShoeStore_Api.Models.Tables;
using static Org.BouncyCastle.Asn1.Cmp.Challenge;

namespace ShoeStore_Api.Services.Brands
{
    public class BillServices : IBillServices
    {
        private readonly IGenericRepository<Bill, string> billRepo;
        public BillServices(IGenericRepository<Bill, string> billRepo)
        {
            this.billRepo = billRepo;
        }

        public bool AddBill(Bill bill)
        {
            int result = billRepo.Insert(bill);
            billRepo.SaveChanges();
            return result > 0;
        }

        public bool DeleteBill(string billId)
        {
            if(billId == null)
            {
                throw new ArgumentNullException("BillId is null");
            }
            var bill =billRepo.SelectWithKey(billId);
            if(bill == null)
            {
                throw new ArgumentNullException("bill doen't exist!");
            }
            bill.IsDelete = true;
            int result = billRepo.Update(bill);
            billRepo.SaveChanges();
            return result > 0;
        }

        public IEnumerable<Bill> getBills()
        {
            return billRepo.Select().Where(x=>x.IsDelete==false).ToList();
        }

        public Bill GetBillById(string billId)
        {
            if (billId == null)
            {
                throw new ArgumentNullException("BillId is null");
            }
            var bill= billRepo.SelectWithKey(billId);
            if(bill == null)
            {
                throw new ArgumentNullException("Bill doen't exist!");
            }
            return bill;
        }

        public bool UpdateBill(Bill bill)
        {
            int result = billRepo.Update(bill);
            billRepo.SaveChanges();
            return result > 0;
        }

        public Bill GetBillByUserId(string userId)
        {
            if (userId == null)
            {
                throw new ArgumentNullException("UserId is null");
            }
            return billRepo.Select().Where(x=>x.UserId==userId && x.IsDelete==false && x.Status=="CART").FirstOrDefault();
        }

        
    }

}
