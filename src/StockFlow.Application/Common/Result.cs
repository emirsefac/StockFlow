namespace StockFlow.Application.Common;

/// <summary>İşlem sonucunu (başarı/hata mesajı) taşıyan basit sonuç tipi.</summary>
public class Result
{
    public bool Success { get; init; }
    public string? Error { get; init; }

    public static Result Ok() => new() { Success = true };
    public static Result Fail(string error) => new() { Success = false, Error = error };
}

public class Result<T> : Result
{
    public T? Data { get; init; }

    public static Result<T> Ok(T data) => new() { Success = true, Data = data };
    public static new Result<T> Fail(string error) => new() { Success = false, Error = error };
}
