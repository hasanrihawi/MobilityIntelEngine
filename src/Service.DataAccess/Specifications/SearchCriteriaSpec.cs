using LinqKit;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;

namespace Service.DataAccess.Specifications
{
    public class SearchCriteriaSpec<T> : BaseSpecification<T> where T : BaseEntity
    {
        public SearchCriteriaSpec(bool includeDeletedRows = false) : base(includeDeletedRows) { }

        public void AddCriteria(Expression<Func<T, bool>> newCriteria)
        {
            if (Criteria == null)
                Criteria = newCriteria;
            else
                Criteria = Criteria.And(newCriteria);
        }

        public void OrCriteria(Expression<Func<T, bool>> newCriteria)
        {
            Criteria = Criteria.Or(newCriteria);
        }
    }
}
