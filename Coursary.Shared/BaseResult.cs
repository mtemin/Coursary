using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Refit;
using ProblemDetails = Microsoft.AspNetCore.Mvc.ProblemDetails;

namespace Coursary.Shared;

public class BaseResult
{
    [JsonIgnore]
    public HttpStatusCode Code { get; set; }
    public ProblemDetails?  ProblemDetails { get; set; } 
    private string Message { get; set; }
    
    [JsonIgnore]
    public bool IsSuccess => ProblemDetails == null;
    [JsonIgnore]
    public bool IsFailed => !IsSuccess;
    
    public static BaseResult SuccessAsNoContent()
    {
        return new BaseResult{
            Code = HttpStatusCode.NoContent,
        };
    }

    public static BaseResult ErrorAsNotFound()
    {
        return new BaseResult
        {
            Code = HttpStatusCode.NotFound,
            ProblemDetails = new ProblemDetails
            {
                Title = "Not Found",
                Detail = "The requested resource was not found",
            }
        };
    }
    
    public static BaseResult ErrorFromProblemDetails(ApiException exception)
    {
        if (string.IsNullOrEmpty(exception.Content))
        {
            return new BaseResult()
            {
                ProblemDetails = new ProblemDetails()
                {
                    Title = exception.Message,

                },
                Code = exception.StatusCode 
            };
        }

        var problemDetails = JsonSerializer.Deserialize<ProblemDetails>(exception.Content,
            new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            });

        return new BaseResult
        {
            ProblemDetails = problemDetails,
            Code = exception.StatusCode
        };
        
    }
    
    public static BaseResult Error(string title, HttpStatusCode statusCode)
    {
        return new BaseResult
        {
            Code = statusCode,
            ProblemDetails = new ProblemDetails()
            {
                Title = title,
                Status = statusCode.GetHashCode()
            }
        };
    }
    
    public static BaseResult Error(ProblemDetails problemDetails, HttpStatusCode statusCode)
    {
        return new BaseResult
        {
            Code = statusCode,
            ProblemDetails = problemDetails,
        };
    }

    public static BaseResult Error(string title, string description, HttpStatusCode statusCode)
    {
        return new BaseResult
        {
            Code = statusCode,
            ProblemDetails = new ProblemDetails
            {
                Title = title,
                Detail = description,
                Status = statusCode.GetHashCode() 
            }
        };
    }

    public static BaseResult ErrorFromValidation(IDictionary<string, object?> errors)
    {
        return new BaseResult
        {
            Code = HttpStatusCode.BadRequest,
            ProblemDetails = new ProblemDetails
            {
                Title = "Validation errors ocurred",
                Detail = "Please check the errors property for more details",
                Extensions = errors,
                Status = HttpStatusCode.BadRequest.GetHashCode() 
            }
        };
    }

}

public class BaseResult<T>: BaseResult
{
    public T? Data { get; set; }
    public string? UrlAsCreated { get; set; }
    

    
    public static BaseResult<T> SuccessAsOk(T data)
    {
        return new BaseResult<T>
        {
            Code = HttpStatusCode.OK,
            Data = data,
        };
    }
    
    public static BaseResult<T> SuccessAsCreated(T data, string url)
    {
        return new BaseResult<T>
        {
            Code = HttpStatusCode.OK,
            Data = data,
            UrlAsCreated = url,
        };
    }

    public new static BaseResult<T> ErrorFromProblemDetails(ApiException exception)
    {
        if (string.IsNullOrEmpty(exception.Content))
        {
            return new BaseResult<T>()
            {
                ProblemDetails = new ProblemDetails()
                {
                    Title = exception.Message,

                },
                Code = exception.StatusCode 
            };
        }

        var problemDetails = JsonSerializer.Deserialize<ProblemDetails>(exception.Content,
            new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            });

        return new BaseResult<T>
        {
            ProblemDetails = problemDetails,
            Code = exception.StatusCode
        };
        
    }
    
    public new static BaseResult<T> Error(string title, HttpStatusCode statusCode)
    {
        return new BaseResult<T>
        {
            Code = statusCode,
            ProblemDetails = new ProblemDetails()
            {
                Title = title,
                Status = statusCode.GetHashCode()
            }
        };
    }
    
    public new static BaseResult<T> Error(ProblemDetails problemDetails, HttpStatusCode statusCode)
    {
        return new BaseResult<T>
        {
            Code = statusCode,
            ProblemDetails = problemDetails,
        };
    }

    public new static BaseResult<T> Error(string title, string description, HttpStatusCode statusCode)
    {
        return new BaseResult<T>
        {
            Code = statusCode,
            ProblemDetails = new ProblemDetails
            {
                Title = title,
                Detail = description,
                Status = statusCode.GetHashCode() 
            }
        };
    }

    public new static BaseResult<T> ErrorFromValidation(IDictionary<string, object?> errors)
    {
        return new BaseResult<T>
        {
            Code = HttpStatusCode.BadRequest,
            ProblemDetails = new ProblemDetails
            {
                Title = "Validation errors ocurred",
                Detail = "Please check the errors property for more details",
                Extensions = errors,
                Status = HttpStatusCode.BadRequest.GetHashCode() 
            }
        };
    }
}