using System;

namespace TaskManagerAPI.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string resource, object id)
    : base ($"${resource} dengan id ${id} tidak ditemukan."){}
}

public class ForbiddenException : Exception
{
    public ForbiddenException() : base("Anda tidak memiliki akses ke resource ini."){}
}

