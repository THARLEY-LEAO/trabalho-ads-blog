namespace Abstractions.Interfaces;

public interface IUnitOfWork
{
    Task<bool> Commit();
    void Dispose();
    bool HasUnsavedChanges();
}

