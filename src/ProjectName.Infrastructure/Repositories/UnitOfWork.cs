using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using ProjectName.Domain.Entities;
using ProjectName.Domain.Interfaces;
using ProjectName.Infrastructure.Data;

namespace ProjectName.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IDbContextTransaction? _transaction;
    private readonly Dictionary<Type, object> _repositories = [];

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Prompts = new Repository<Prompt>(context);
        Personas = new Repository<Persona>(context);
        Intents = new Repository<Intent>(context);
        Contexts = new Repository<Context>(context);
        Formats = new Repository<Format>(context);
        Constraints = new Repository<Constraint>(context);
        Thoughts = new Repository<Thought>(context);
    }

    public IRepository<Prompt> Prompts { get; }
    public IRepository<Persona> Personas { get; }
    public IRepository<Intent> Intents { get; }
    public IRepository<Context> Contexts { get; }
    public IRepository<Format> Formats { get; }
    public IRepository<Constraint> Constraints { get; }
    public IRepository<Thought> Thoughts { get; }

    public IRepository<T> Repository<T>() where T : BaseEntity
    {
        if (_repositories.TryGetValue(typeof(T), out var repository))
        {
            return (IRepository<T>)repository;
        }

        var newRepository = new Repository<T>(_context);
        _repositories.Add(typeof(T), newRepository);
        return newRepository;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}   