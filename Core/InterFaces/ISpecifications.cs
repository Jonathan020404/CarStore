using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Core.Entities;

namespace Core.InterFaces
{
    public interface ISpecifications <T> where T : BaseEntity
    {
        Expression<Func<T, bool>>? Predicate { get; }
        Expression<Func<T, Object>>? OrderByAscending {get;}
        Expression<Func<T, Object>>? OrderByDescending {get;}
        List<Expression<Func<T, object>>> Includes {get;}
        List<String> ThenIncludes {get;}

    }
}