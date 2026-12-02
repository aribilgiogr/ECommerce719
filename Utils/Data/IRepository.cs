using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Utils.Data
{
    public interface IRepository<TEntity> where TEntity : class
    {
        // READ
        // enableTracking: Belirtilen tabloda (entity) değişiklerin bir görüntü (snapshot) olarak tutulup tutulmayacağını belirler. Eğer enableTracking = true ise, yapılan değişiklikler context tarafından izlenir ve SaveChanges() çağrıldığında veritabanına yansıtılır. Eğer enableTracking = false ise, yapılan değişiklikler izlenmez ve SaveChanges() çağrıldığında veritabanına yansıtılmaz.
        IQueryable<TEntity> Query(bool enableTracking = false);

        // cancellationToken: Asenkron işlemlerde iptal etme yeteneği sağlar. Eğer bir işlem uzun sürüyorsa ve kullanıcı veya sistem tarafından iptal edilmek isteniyorsa, CancellationToken kullanılarak bu işlem durdurulabilir. Bu, kaynakların gereksiz yere kullanılmasını önler ve uygulamanın daha duyarlı olmasını sağlar. Varsayılan (default) olarak CancellationToken.None kullanılır, yani iptal etme yeteneği devre dışıdır.
        Task<bool> AnyAsync(Expression<Func<TEntity, bool>>? where = null, CancellationToken cancellationToken = default);
        Task<bool> AllAsync(Expression<Func<TEntity, bool>>? where = null, CancellationToken cancellationToken = default);
        Task<int> CountAsync(Expression<Func<TEntity, bool>>? where = null, CancellationToken cancellationToken = default);

        // CREATE
        Task CreateAsync(TEntity entity, CancellationToken cancellationToken = default);
        Task CreateAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);

        // UPDATE
        void Update(TEntity entity);
        void Update(IEnumerable<TEntity> entities);

        // DELETE
        void Delete(TEntity entity);
        void Delete(IEnumerable<TEntity> entities);
        void Delete(Expression<Func<TEntity, bool>>? where = null);
    }
}
