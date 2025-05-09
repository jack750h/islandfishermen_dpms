using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Service
{
    public class TransactionService
    {
        private readonly TransactionsRepo repo;

        public TransactionService()
        {
            repo = new TransactionsRepo();

        }

        public List<TransactionWithProduct> GetTransactionWithProducts()
        {
            return repo.GetTransactionList();
        }

        public bool UpdateTransaction(string transNo, int productId, decimal tare, decimal gross)
        {
            return repo.UpdateTransaction(transNo, productId, tare, gross);
        }

        public bool DisableTransaction(string transNo)
        {
            return repo.DisableTransaction(transNo);
        }

        public (List<ProductionReportList> transactions, decimal totalNet) GetTransactionReport(string startDate, string endDate)
        {
            return repo.GetTransactionReport(startDate, endDate);
        }

        public List<ProductionReportList> GetReportTransactions(string startDate, string endDate)
        {
            return repo.GetReportTransactions(startDate, endDate);

        }

        public decimal GetTotalNet(string startDate, string endDate)
        {
            return repo.GetTotalNet(startDate, endDate);

        }

        public List<ProductionReportList> GetReportTransactions2(string startDate, string endDate)
        {
            return repo.GetReportTransactions2(startDate, endDate);

        }

        public decimal GetTotalNet2(string startDate, string endDate)
        {
            return repo.GetTotalNet2(startDate, endDate);

        }
    }
}
