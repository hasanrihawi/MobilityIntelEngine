using LinqKit;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;

namespace Service.DataAccess.Specifications
{
    public class SearchCriteriaSpec<T> : BaseSpecification<T> where T : BaseModel
    {
        public SearchCriteriaSpec() : base() { }

        public SearchCriteriaSpec(Expression<Func<T, bool>> criteria) : base(criteria) { }

        public void And(Expression<Func<T, bool>> newCriteria)
        {
            if (Criteria == null)
                Criteria = newCriteria;
            else
                Criteria = Criteria.And(newCriteria);
        }

        public void Or(Expression<Func<T, bool>> newCriteria)
        {
            Criteria = Criteria.Or(newCriteria);
        }
    }
}
