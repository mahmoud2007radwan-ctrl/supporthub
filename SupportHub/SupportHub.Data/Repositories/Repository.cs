using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace SupportHub.Data.Repositories;

public class Repository<T, TKey> : IRepository<T, TKey> where T : class
{
    protected readonly ApplicationDbContext Context;
    protected readonly DbSet<T> Set;

    public Repository(ApplicationDbContext context)
    {
        Context = context;
        Set = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(TKey id) =>
        await Set.FindAsync(new object[] { id! });

    public async Task<List<T>> GetAllAsync() =>
        await Set.AsNoTracking().ToListAsync();

    public async Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate) =>
        await Set.AsNoTracking().Where(predicate).ToListAsync();

    public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate) =>
        await Set.AnyAsync(predicate);

    public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null) =>
        predicate is null ? await Set.CountAsync() : await Set.CountAsync(predicate);

    public async Task AddAsync(T entity) => await Set.AddAsync(entity);

    public void Update(T entity) => Set.Update(entity);

    public void Remove(T entity) => Set.Remove(entity);

    public async Task<int> SaveChangesAsync() => await Context.SaveChangesAsync();
}
