namespace backend.Api.Http;

public static class HttpMethodsAllowed
{
  public static readonly string[] Methods = [
    HttpMethods.Get,
    HttpMethods.Post,
    HttpMethods.Put,
    HttpMethods.Delete,
    HttpMethods.Patch, 
  ];
}