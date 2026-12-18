// SPDX-License-Identifier: GPL-2.0-only
// powershell.exe for a Wine prefix: Wine has no Windows PowerShell. This passes its command line unchanged to
// PowerShell 7 (C:\Program Files\PowerShell\7\pwsh.exe), which takes the same switches programs give
// Windows PowerShell (-NoLogo -NoProfile -NonInteractive -ExecutionPolicy Bypass -File script args, -Command ...),
// waits for it and returns its exit code.
//
// pwsh is started as a child of this program's own caller, not of this program: scripts may check that their parent
// is the program that started them (SixM's Private-Pair.ps1 compares Win32_Process.ParentProcessId with the
// launcher's process id). Redirected standard handles (pipes or files the caller reads) are copied into the caller
// for that, and pwsh gets a new, hidden console: its console host stops at its start without a real Windows console,
// and under Proton a program can have only a bare Unix one.
//
// Build: x86_64-w64-mingw32-gcc -O2 -municode -o powershell.exe powershell-shim.c
#include <windows.h>
#include <winternl.h>
#include <wchar.h>

typedef NTSTATUS (NTAPI *query_process_fn)(HANDLE, PROCESSINFOCLASS, PVOID, ULONG, PULONG);

static const wchar_t *skip_program_name(const wchar_t *p)
{
    if (*p == L'"') {
        p++;
        while (*p && *p != L'"') p++;
        if (*p) p++;
    } else {
        while (*p && *p != L' ' && *p != L'\t') p++;
    }
    while (*p == L' ' || *p == L'\t') p++;
    return p;
}

typedef struct {
    NTSTATUS ExitStatus;
    PVOID PebBaseAddress;
    ULONG_PTR AffinityMask;
    LONG BasePriority;
    ULONG_PTR UniqueProcessId;
    ULONG_PTR InheritedFromUniqueProcessId;
} basic_info;

static DWORD parent_pid(void)
{
    query_process_fn query = (query_process_fn)GetProcAddress(GetModuleHandleW(L"ntdll.dll"), "NtQueryInformationProcess");
    basic_info info;
    if (!query || query(GetCurrentProcess(), ProcessBasicInformation, &info, sizeof info, NULL) != 0) return 0;
    return (DWORD)info.InheritedFromUniqueProcessId;
}

static BOOL redirected(HANDLE h)
{
    if (!h || h == INVALID_HANDLE_VALUE) return FALSE;
    DWORD t = GetFileType(h);
    return t == FILE_TYPE_PIPE || t == FILE_TYPE_DISK;
}

int wmain(void)
{
    wchar_t pwsh[MAX_PATH];
    DWORD n = ExpandEnvironmentStringsW(L"%ProgramW6432%\\PowerShell\\7\\pwsh.exe", pwsh, MAX_PATH);
    if (n == 0 || n > MAX_PATH || GetFileAttributesW(pwsh) == INVALID_FILE_ATTRIBUTES)
        lstrcpyW(pwsh, L"C:\\Program Files\\PowerShell\\7\\pwsh.exe");

    const wchar_t *args = skip_program_name(GetCommandLineW());
    size_t len = wcslen(pwsh) + wcslen(args) + 4;
    wchar_t *cmd = HeapAlloc(GetProcessHeap(), 0, len * sizeof(wchar_t));
    if (!cmd) return 1;
    wsprintfW(cmd, L"\"%s\" %s", pwsh, args);

    HANDLE std[3] = { GetStdHandle(STD_INPUT_HANDLE), GetStdHandle(STD_OUTPUT_HANDLE), GetStdHandle(STD_ERROR_HANDLE) };
    BOOL use_std = redirected(std[1]);

    // The caller as pwsh's parent, when it can be opened for that.
    HANDLE parent = NULL;
    DWORD ppid = parent_pid();
    if (ppid) parent = OpenProcess(PROCESS_CREATE_PROCESS | PROCESS_DUP_HANDLE, FALSE, ppid);
    LPPROC_THREAD_ATTRIBUTE_LIST attrs = NULL;
    if (parent) {
        SIZE_T size = 0;
        InitializeProcThreadAttributeList(NULL, 1, 0, &size);
        attrs = HeapAlloc(GetProcessHeap(), 0, size);
        if (!attrs || !InitializeProcThreadAttributeList(attrs, 1, 0, &size) ||
            !UpdateProcThreadAttribute(attrs, 0, PROC_THREAD_ATTRIBUTE_PARENT_PROCESS, &parent, sizeof parent, NULL, NULL)) {
            attrs = NULL;
        }
    }

    STARTUPINFOEXW si;
    ZeroMemory(&si, sizeof si);
    si.StartupInfo.cb = attrs ? sizeof si : sizeof si.StartupInfo;
    si.StartupInfo.dwFlags = STARTF_USESHOWWINDOW;
    si.StartupInfo.wShowWindow = SW_HIDE;
    si.lpAttributeList = attrs;

    // With another parent, the handles pwsh inherits are the parent's: the redirected ones are copied there first.
    HANDLE in_parent[3] = { NULL, NULL, NULL };
    if (use_std) {
        si.StartupInfo.dwFlags |= STARTF_USESTDHANDLES;
        HANDLE *slots[3] = { &si.StartupInfo.hStdInput, &si.StartupInfo.hStdOutput, &si.StartupInfo.hStdError };
        for (int i = 0; i < 3; i++) {
            if (i == 0 && !redirected(std[0])) continue;
            if (attrs) {
                if (DuplicateHandle(GetCurrentProcess(), std[i], parent, &in_parent[i], 0, TRUE, DUPLICATE_SAME_ACCESS))
                    *slots[i] = in_parent[i];
            } else {
                *slots[i] = std[i];
            }
        }
    }

    PROCESS_INFORMATION pi;
    DWORD flags = CREATE_NEW_CONSOLE | (attrs ? EXTENDED_STARTUPINFO_PRESENT : 0);
    BOOL ok = CreateProcessW(pwsh, cmd, NULL, NULL, TRUE, flags, NULL, NULL, (STARTUPINFOW *)&si, &pi);
    if (!ok && attrs) {
        // Not possible with that parent: as this program's own child, with its own handles.
        si.StartupInfo.cb = sizeof si.StartupInfo;
        if (use_std) {
            si.StartupInfo.hStdInput = redirected(std[0]) ? std[0] : NULL;
            si.StartupInfo.hStdOutput = std[1];
            si.StartupInfo.hStdError = std[2];
        }
        ok = CreateProcessW(pwsh, cmd, NULL, NULL, TRUE, CREATE_NEW_CONSOLE, NULL, NULL, &si.StartupInfo, &pi);
    }
    // The copies in the parent are pwsh's now (or not needed): the parent's own are closed.
    for (int i = 0; i < 3; i++)
        if (in_parent[i]) DuplicateHandle(parent, in_parent[i], NULL, NULL, 0, FALSE, DUPLICATE_CLOSE_SOURCE);
    if (!ok) {
        DWORD e = GetLastError();
        char msg[] = "powershell.exe: PowerShell 7 (pwsh.exe) could not be started.\r\n";
        DWORD w;
        WriteFile(std[2], msg, sizeof msg - 1, &w, NULL);
        return e ? (int)e : 1;
    }
    WaitForSingleObject(pi.hProcess, INFINITE);
    DWORD code = 1;
    GetExitCodeProcess(pi.hProcess, &code);
    CloseHandle(pi.hThread);
    CloseHandle(pi.hProcess);
    return (int)code;
}
