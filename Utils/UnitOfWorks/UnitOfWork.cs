using Microsoft.EntityFrameworkCore;
using System.Collections.Concurrent;
using Utils.Data;
using Utils.Models;

namespace Utils.UnitOfWorks
{
    public class UnitOfWork<TContext> : IUnitOfWork<TContext> where TContext : DbContext
    {
        // Bu yapı hali hazırda new operatörü ile çağırılmış Repository nesnelerini eşzamanlı (async) yapıya uygun olarak tutacaktır. Bu sayede yığın belleğin taşması (StackOverflow) engellenir, tembel yükleme (lazy-load) olarak da bilinir.
        private readonly ConcurrentDictionary<Type, object> repositories = [];

        public TContext Context { get; }

        public UnitOfWork(TContext context)
        {
            Context = context;
        }

        public async Task<Reply> CommitAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                // SSMS içinde bulunan 'execute' tuşu olarak düşünebilirsiniz.
                await Context.SaveChangesAsync(cancellationToken);
                return Reply.Success();
            }
            catch (Exception ex)
            {
                return Reply.Fail(ex.Message);
            }
        }

        // Oturum kapatıldığı zaman bellekte bu bağlantı ile ilgili ne varsa temizlenir. Bu sayede bellek sızıntısı (memory leak) engellenmiş olur.
        public ValueTask DisposeAsync() => Context.DisposeAsync();

        public IRepository<TEntity> GetRepository<TEntity>() where TEntity : class
        {
            return (IRepository<TEntity>)repositories.GetOrAdd(typeof(TEntity), _ => new Repository<TEntity>(Context));
        }
    }
}
