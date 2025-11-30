namespace BO;

public class BlDoesNotExistException : Exception
{
    public BlDoesNotExistException(string msg) : base(msg) { }
}

public class BlAlreadyExistsException : Exception
{
    public BlAlreadyExistsException(string msg) : base(msg) { }
}

public class BlInvalidActionException : Exception
{
    public BlInvalidActionException(string msg) : base(msg) { }
}

public class BlArgumentException : Exception
{
    public BlArgumentException(string msg) : base(msg) { }
}
