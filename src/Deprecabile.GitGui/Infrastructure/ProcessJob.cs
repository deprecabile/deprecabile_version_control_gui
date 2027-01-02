using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace Deprecabile.GitGui.Infrastructure;

/// <summary>
/// Job di Windows che raccoglie un processo e tutti i suoi discendenti. L'elenco dei figli non basta a
/// terminarli: la shell di git interrompe la catena dei genitori e lascerebbe processi orfani.
/// </summary>
internal sealed class ProcessJob : IDisposable
{
    private readonly SafeFileHandle handle;

    public ProcessJob()
    {
        handle = CreateJobObject(0, null);
        if (handle.IsInvalid) throw new Win32Exception();
    }

    /// <summary>Aggiunge un processo appena avviato. È falso se Windows rifiuta, di solito perché è già terminato.</summary>
    public bool TryAdd(Process process) => AssignProcessToJobObject(handle, process.SafeHandle);

    public void Terminate()
    {
        if (!TerminateJobObject(handle, 1)) throw new Win32Exception();
    }

    /// <summary>Chiude il job senza terminare nulla: git può aver avviato un servizio destinato a restare.</summary>
    public void Dispose() => handle.Dispose();

    [DllImport("kernel32.dll", EntryPoint = "CreateJobObjectW", SetLastError = true, CharSet = CharSet.Unicode)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern SafeFileHandle CreateJobObject(nint attributes, string? name);

    [DllImport("kernel32.dll", SetLastError = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool AssignProcessToJobObject(SafeFileHandle job, SafeProcessHandle process);

    [DllImport("kernel32.dll", SetLastError = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool TerminateJobObject(SafeFileHandle job, uint exitCode);
}
