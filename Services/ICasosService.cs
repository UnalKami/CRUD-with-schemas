public interface ICasosService<T> where T:class
{
    Task Add(T entity);
    Task<IEnumerable<T>> GetAll();
    Task<int> DeleteById(int id);
    Task<int> UpdateById(int id, T entity);
}