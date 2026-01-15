namespace BO;

public class BlDoesNotExistException : Exception
{
    public BlDoesNotExistException(string msg) : base(msg) { }
    public BlDoesNotExistException(string msg, DO.DalDoesNotExistException ex) : base(msg) { }
}

public class BlAlreadyExistsException : Exception
{
    public BlAlreadyExistsException(string msg) : base(msg) { }
    public BlAlreadyExistsException(string msg, DO.DalAlreadyExistException ex) : base(msg) { }
}

public class BlInvalidActionException : Exception
{
    public BlInvalidActionException(string msg) : base(msg) { }
    public BlInvalidActionException(string msg, Exception ex) : base(msg) { }
}

public class BlArgumentException : Exception
{
    public BlArgumentException(string msg) : base(msg) { }
    public BlArgumentException(string msg, DO.DalXMLFileLoadCreateException ex) : base(msg) { }
}

