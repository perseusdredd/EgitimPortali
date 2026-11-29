namespace EgitimPortali.Data;

// Tek generic repository: Kategori, Kurs, Kullanici hepsi bunu kullanır.
public interface IRepository<T> where T : class
{
    IQueryable<T> GetAll();
    T? GetById(int id);
    void Add(T entity);
    void Update(T entity);
    void Delete(T entity);
}

public class Repository<T>(AppDbContext db) : IRepository<T> where T : class
{
    public IQueryable<T> GetAll() => db.Set<T>();
    public T? GetById(int id) => db.Set<T>().Find(id);
    public void Add(T entity) { db.Add(entity); db.SaveChanges(); }
    public void Update(T entity) { db.Update(entity); db.SaveChanges(); }
    public void Delete(T entity) { db.Remove(entity); db.SaveChanges(); }
}
