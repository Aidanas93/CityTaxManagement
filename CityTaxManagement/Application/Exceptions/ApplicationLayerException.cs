namespace CityTaxManagement.Application.Exceptions;

public class ApplicationLayerException(string message) : Exception(message);

public class ApplicationLayerNotFoundException(string message) : Exception(message);