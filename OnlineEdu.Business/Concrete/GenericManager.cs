using OnlineEdu.Business.Abstract;
using OnlineEdu.DataAccess.Abstract;
using System.Linq.Expressions;

namespace OnlineEdu.Business.Concrete;

public class GenericManager<T>(IRepository<T> _repository) : IGenericSerivces<T> where T : class
{
    public void TCreate(T entity)
    {
        _repository.Create(entity);
    }
    public void TDelete(int id)
    {
        _repository.Delete(id);
    }
    public int TCount()
    {
        return _repository.Count();
    }
    public int TFilteredCount(Expression<Func<T, bool>> predicate)
    {
        return _repository.FilteredCount(predicate);
    }
    public List<T> TGetByFilterList(Expression<Func<T, bool>> predicate)
    {
        return _repository.GetByFilterList(predicate);
    }
    public T TGetByFilter(Expression<Func<T, bool>> predicate)
    {
        return _repository.GetByFilter(predicate);
    }
    public T TGetById(int id)
    {
        return _repository.GetById(id);
    }
    public List<T> TGetList()
    {
        return _repository.GetList();
    }
    public void TUpdate(T entity)
    {
        _repository.Update(entity);
    }
}
