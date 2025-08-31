using Abstractions.Interfaces;

namespace Application.Uteis;

public class ResultOutput<TOutput> : IResultOutput<TOutput>
{
    public bool Success { get; set; }
    public TOutput Data { get; set; }
    public string Message { get; set; }

    public IResultOutput<TOutput> OperationOutputSuccess(TOutput data, string message) => new ResultOutput<TOutput> { Success = true, Data = data, Message = message };
    public IResultOutput<TOutput> OperationOutputError(string message) => new ResultOutput<TOutput> { Success = false, Message = message };
    public IResultOutput<TOutput> OperationOutputCustomer(bool success, TOutput data, string message) => new ResultOutput<TOutput> { Success = success, Data = data, Message = message };
}
