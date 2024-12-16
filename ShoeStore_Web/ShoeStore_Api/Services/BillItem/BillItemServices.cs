using GenericRepository.GenericRepository;
using ShoeStore_Api.Models;
using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Services.Brands
{
    public class BillItemServices : IBillItemServices
    {
        private readonly IGenericRepository<BillItem, string> billItemRepo;
        public BillItemServices(IGenericRepository<BillItem, string> billItemRepo)
        {
            this.billItemRepo = billItemRepo;
        }

        public bool AddBillItem(BillItem billItem)
        {
            int result= billItemRepo.Insert(billItem);
            billItemRepo.SaveChanges();
            return result > 0;
        }

        public bool deleteBillItem(string billItemId)
        {
            if(billItemId == null)
            {
                throw new ArgumentNullException("billItemId is null");
            }
            var billitem= billItemRepo.SelectWithKey(billItemId);
            if(billitem == null)
            {
                throw new AggregateException("billitem doen't exist");
            }
            billitem.IsDelete = true;
            int result=billItemRepo.Update(billitem);
            billItemRepo.SaveChanges();
            return result > 0;
        }

        public IEnumerable<BillItem> getBillItems()
        {
            return billItemRepo.Select().Where(x=>x.IsDelete==false).ToList();
        }

        public BillItem getBillItemById(string billItemId)
        {
            if (billItemId == null)
            {
                throw new ArgumentNullException("billItemId is null");
            }
            var billitem = billItemRepo.SelectWithKey(billItemId);
            if (billitem == null)
            {
                throw new AggregateException("billitem doen't exist");
            }
            return billitem;
        }

        public bool updateBillItem(BillItem billItem)
        {
            int result = billItemRepo.Update(billItem);
            billItemRepo.SaveChanges();
            return result > 0;
        }
    }

}
