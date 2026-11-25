using System;

namespace com.antlersoft.HostedTools.Cloud
{
    public interface ISpecialExceptionHandling
    {
        event Func<Exception, int, int, int, ESpecialExceptionHandlingResult> SpecialExceptionEvent;
    }
}
