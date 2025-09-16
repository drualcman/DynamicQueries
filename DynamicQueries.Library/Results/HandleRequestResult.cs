namespace DynamicQueries.Library.Results;
public class HandleRequestResult<TResult>
{
    public bool Success { get; private set; }
    public TResult SuccessValue { get; private set; }
    public string ErrorMessage { get; private set; }

    public HandleRequestResult(TResult result)
    {
        Success = true;
        SuccessValue = result;
    }

    public HandleRequestResult(string errorMessage)
    {
        Success = false;
        ErrorMessage = errorMessage;
    }
}
