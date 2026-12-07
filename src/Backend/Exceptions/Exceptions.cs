namespace mrp.Backend.Exceptions;

public class ValidationException(string message) : Exception(message);      // -->400
public class ConflictException(string message) : Exception(message);        // --> 409
public class UnauthorizedException(string message) : Exception(message);    // --> 401
