namespace UnitTests;

static class TestTools
{
    public static Exception Capture(Action throwException)
    {
        try
        {
            throwException();
        }
        catch (Exception exception)
        {
            return exception;
        }

        throw new InvalidOperationException("Exception was not thrown.");
    }
}
