using System.Linq.Expressions;

namespace LeagueManager.Application.Specification
{
    public abstract class BaseSpecification<T> : ISpecification<T>
    {

        #region Criteria
        public Expression<Func<T, bool>>? Criteria { get; protected set; }
        protected BaseSpecification() { }
        protected BaseSpecification(Expression<Func<T, bool>> criteria)
        {
            Criteria = criteria;
        }
        protected void AddCriteria(Expression<Func<T, bool>> criteria)
        {
            Criteria = criteria;

        }
        #endregion

        #region OrderBy

        public Expression<Func<T, object>>? OrderBy { get; private set; }
        public Expression<Func<T, object>>? OrderByDescending { get; private set; }

        protected void AddOrderBy(Expression<Func<T, object>> orderBy)
        {
            OrderBy = orderBy;
        }
        protected void AddOrderByDescending(Expression<Func<T, object>> orderByDesc)
        {
            OrderByDescending = orderByDesc;
        }
        #endregion

        #region Includes
        public List<Expression<Func<T, object>>> Includes { get; } = new();
        protected void AddInclude(Expression<Func<T, object>> include)
        {
            Includes.Add(include);
        }
        #endregion

        #region Pagination
        public int Skip { get; protected set; }
        public int Take { get; protected set; }
        public bool IsPagingEnabled { get; protected set; }

        protected void ApplyPaging(int pageNumber, int pageSize)
        {
            if (pageNumber < 1)
                pageNumber = 1;

            if (pageSize <= 0)
                pageSize = 10;

            IsPagingEnabled = true;
            Take = pageSize;
            Skip = (pageNumber - 1) * pageSize;
        }
        #endregion

    }
}
