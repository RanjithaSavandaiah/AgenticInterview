using AgenticInterview.Application.DataTransferObjects;

namespace AgenticInterview.Application.Abstractions;

public interface IReportRenderer
{
    byte[] Render(InterviewDetails interview);
}
