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
    public class BaaderService
    {
        private readonly BaaderRepo baader_repo;

        public BaaderService()
        {
            baader_repo = new BaaderRepo();
        }

        public List<Baader> RetrieveBaaderData(bool boolOnlyLast, DateTime? startDateTime, DateTime? endDateTime)
        {
            return baader_repo.RetrieveBaaderData(boolOnlyLast, startDateTime, endDateTime);
        }

    }
}
