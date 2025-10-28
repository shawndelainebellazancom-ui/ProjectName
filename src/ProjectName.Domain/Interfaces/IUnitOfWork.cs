using ProjectName.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectName.Domain.Interfaces
{

    public interface IUnitOfWork : IDisposable
    {
        IRepository<Prompt> Prompts { get; }
        IRepository<Persona> Personas { get; }
        IRepository<Intent> Intents { get; }
        IRepository<Context> Contexts { get; }
        IRepository<Format> Formats { get; }
        IRepository<Constraint> Constraints { get; }
        IRepository<Thought> Thoughts { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);
        Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
    }
}
