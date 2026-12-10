using System.Linq.Expressions;

namespace OnlineEdu.Business.Abstract;

public interface IGenericSerivces<T> where T : class
{
    List<T> TGetList();
    List<T> TGetByFilterList(Expression<Func<T, bool>> predicate);

    T TGetByFilter(Expression<Func<T, bool>> predicate);
    T TGetById(int id);
    
    void TCreate(T entity);
    void TUpdate(T entity);
    void TDelete(int id);
    
    int TCount();
    int TFilteredCount(Expression<Func<T, bool>> predicate);    

}
