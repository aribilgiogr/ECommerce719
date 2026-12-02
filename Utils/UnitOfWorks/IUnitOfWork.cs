using Microsoft.EntityFrameworkCore;
using Utils.Data;
using Utils.Models;

namespace Utils.UnitOfWorks
{
    public interface IUnitOfWork<TContext> : IAsyncDisposable where TContext : DbContext
    {
        IRepository<TEntity> GetRepository<TEntity>() where TEntity : class;
        // Commit işlemi genel anlamda veritabanına yapılan değişikliklerin kalıcı hale getirilmesi anlamına gelir. Bu işlem, bir veya birden fazla veri tabanı işlemini tek bir bütün olarak ele alır ve tüm işlemlerin başarılı bir şekilde tamamlanmasını sağlar. Eğer herhangi bir işlem başarısız olursa, tüm işlemler geri alınır (rollback) ve veritabanı önceki durumuna döner. Bu sayede veri bütünlüğü korunur ve tutarsızlıklar önlenir.
        Task<Reply> CommitAsync(CancellationToken cancellationToken = default);

        // Birden fazla veritabanı bağlantısı (DbContext) kullanıldığında, her bir bağlantının kendi transaction yönetimi vardır. Bu nedenle, birden fazla DbContext kullanıldığında, her bir DbContext için ayrı ayrı CommitAsync çağrısı yapılmalıdır. Bu, her bir DbContext'in kendi transaction'ını yönetmesini ve gerektiğinde rollback yapabilmesini sağlar.
        TContext Context { get; }
    }
}
