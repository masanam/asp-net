using System;

namespace TaskManagerAPI.Services;
public interface IGuidService  { Guid GetId(); }

public class TransientGuidService : IGuidService
{
    private readonly Guid _id= Guid.NewGuid();
    public Guid GetId() => _id;
}

public class ScopeGuidService : IGuidService
{
    private readonly Guid _id = Guid.NewGuid();
    public Guid GetId() => _id;
}

public class SingletonGuidService : IGuidService
{
    private readonly Guid _id = Guid.NewGuid();
    public Guid GetId() => _id;
}
