using ShoeStore_Api.Models;
using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Services.Brands
{
    public interface IBillItemServices
    {
        public IEnumerable<BillItem> getBillItems();

        public bool AddBillItem(BillItem billItem);

        public bool updateBillItem(BillItem billItem);

        public bool deleteBillItem(string billItemId);

        public BillItem getBillItemById(string billItemId);

    }
}
