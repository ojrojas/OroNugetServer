using System.Linq.Expressions;

namespace OroNugetServer.Domain.Abstracts;

public interface Specification<T>
{
    Expression<Func<T, bool>> Specify { get; }
}