namespace mrp.Backend.Exceptions;

public class ValidationException(string message) : Exception(message);      // -->400
public class ConflictException(string message) : Exception(message);        // --> 409
public class UnauthorizedException(string message) : Exception(message);    // --> 401
public class ForbiddenException(string message) : Exception(message);       // --> 403
public class NotFoundException(string message) : Exception(message);        //--> 404
