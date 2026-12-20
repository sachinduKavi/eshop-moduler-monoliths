using System;

namespace Shared.Pagination;

public class PaginationResult<TEntity> (int pageIndex, int PageSize, long count, IEnumerable<TEntity> data) 
  where TEntity : class
{
  public int PageIndex { get; } = pageIndex;
  public int PageSize { get; } = PageSize;  
  public long Count { get; } = count;
  public IEnumerable<TEntity> Data { get; } = data;
}
