using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TaxiOrder.Extensions;

namespace TaxiOrder.Controllers
{
    public class BaseController : Controller
    {
        protected IQueryable<TEntity> ApplySorting<TEntity>(IQueryable<TEntity> query, string sortProperty, SortDirection? sortDir)
        {
            if (string.IsNullOrEmpty(sortProperty))
                return query;

            var entityType = typeof(TEntity);
            var property = entityType.GetProperty(sortProperty);
            if (property == null)
                return query;

            if (sortDir == null || sortDir == SortDirection.Asc)
            {
                query = query.OrderBy(sortProperty);

            }
            else
            {
                query = query.OrderByDescending(sortProperty);
            }

            return query;
        }
    }
}
