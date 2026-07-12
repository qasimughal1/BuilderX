namespace BuilderX.Abstractions.Models;

public class ProcessResult
{
    public bool Success
    {
        get
        {
            return ExitCode == 0;
        }
    }

    public int ExitCode { get; set; }

    public string StandardOutput { get; set; } = string.Empty;

    public string StandardError { get; set; } = string.Empty;
}