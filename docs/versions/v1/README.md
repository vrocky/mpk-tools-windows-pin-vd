# WindowPin v1 Documentation

Complete documentation for WindowPin v1 release.

## Quick Links

- **[FEATURES.md](./FEATURES.md)** - What can WindowPin do?
- **[ARCHITECTURE.md](./ARCHITECTURE.md)** - How is it organized?
- **[API.md](./API.md)** - How do you use it?
- **[Agentic Workflow](./.agent/v1/workflow.md)** - How do agents work on it?

## What is WindowPin?

WindowPin is a lightweight Windows utility that allows you to pin windows to appear on all virtual desktops simultaneously using the Ctrl+` (backtick) hotkey. Originally written as an AutoHotkey script, WindowPin has been rewritten in C# for improved performance and maintainability.

## Key Features

- 🎯 **Global Hotkey** - Press Ctrl+` to toggle pinning
- 🖼️ **System Tray** - Visual indicator with context menu
- 📝 **Detailed Logging** - Complete activity log for troubleshooting
- 🔒 **Single Instance** - Only one instance can run at a time
- 🚀 **Lightweight** - ~50 MB memory footprint with .NET runtime
- ✅ **No Dependencies** - Pure .NET 8.0, no external packages

## System Requirements

- **OS:** Windows 10 (1809+) or Windows 11
- **.NET:** .NET 8.0 Windows Forms
- **Architecture:** x64 (compiled as AnyCPU)
- **Privileges:** User-level (no admin required)

## Project Structure

```
WindowPin/
├── src/                          Source code
│   ├── Program.cs               Entry point
│   ├── UI/
│   │   └── TrayApp.cs           Tray UI component
│   ├── Services/
│   │   ├── AppLogger.cs         Logging service
│   │   ├── GlobalHotkey.cs      Hotkey registration
│   │   └── VirtualDesktopPinHelper.cs  Pinning logic
│   └── Interop/
│       └── ComInterfaces.cs     Windows COM wrappers
├── docs/versions/v1/            Documentation (this version)
├── .agent/v1/                   Agentic workflow guide
├── Taskfile.dev.yml             Development tasks
└── WindowPin.csproj             Project file
```

## Getting Started

### Build
```bash
task build
```

### Run
```bash
task run
```

### Clean
```bash
task clean:full
```

### View Logs
Press right-click → "Open Log File" in the tray menu, or navigate to:
```
%LOCALAPPDATA%\WindowPin\windowpin.log
```

## Documentation Structure

### FEATURES.md
Comprehensive list of all features in v1:
- Core features (pinning, hotkeys, tray)
- Technical features (COM interfaces, logging)
- Non-features (what's not included)
- Platform requirements
- Performance characteristics

### ARCHITECTURE.md
Deep dive into how the application is organized:
- Project structure and namespaces
- Component responsibilities
- Data flow diagrams
- Design patterns used
- Thread safety strategy
- Error handling approach
- Dependencies and constraints

### API.md
Developer reference for all public APIs:
- AppLogger class (logging service)
- GlobalHotkey class (hotkey management)
- VirtualDesktopPinHelper class (pinning logic)
- Complete code examples
- Error handling guide
- Thread safety notes

### .agent/v1/workflow.md
Automated agent workflow and decision rules:
- Project principles
- Common task workflows
- Code review checklist
- Testing strategy
- Performance guidelines
- Common mistakes to avoid
- Decision matrix for features
- Emergency procedures

## Development Workflow

### For Developers

1. **Setting up:**
   ```bash
   git clone <repo>
   task build:debug
   task run
   ```

2. **Making changes:**
   - Modify code in `src/`
   - Build with `task build:debug`
   - Test manually

3. **Submitting changes:**
   - Ensure `task build` passes
   - Update relevant documentation
   - Create focused commits

### For Agents

See `.agent/v1/workflow.md` for:
- Decision rules for feature additions
- Bug fix procedures
- Refactoring guidelines
- Code quality standards
- Testing requirements

## Usage

### Using the Application

1. **Pin a window:**
   - Press `Ctrl + `` (backtick) while window is focused
   - Or right-click tray icon → "Pin / Unpin active window"

2. **View status:**
   - Check tray icon color:
     - Blue filled pin = Pinned
     - Grey hollow pin = Unpinned

3. **View logs:**
   - Right-click tray → "Open Log File"
   - Logs are in `%LOCALAPPDATA%\WindowPin\windowpin.log`

4. **Exit:**
   - Right-click tray → "Exit"
   - Or Ctrl+Alt+Delete → Task Manager if stuck

### Using the Code

```csharp
// Example: Using VirtualDesktopPinHelper
var helper = new VirtualDesktopPinHelper(logger);
bool isPinned = helper.TogglePinWindow(hwnd);
```

See [API.md](./API.md) for complete examples.

## Common Issues

### Hotkey doesn't work
1. Check if another application uses Ctrl+`
2. Try using tray menu instead
3. View logs for registration errors

### Application won't start
1. Ensure .NET 8.0 is installed
2. Check for corrupted executable
3. Look for duplicate instances (check Task Manager)

### High memory usage
1. Check log file size (should be < 1 MB)
2. View logs for continuous errors
3. Profile with Task Manager

See [workflow.md](./.agent/v1/workflow.md#emergency-procedures) for detailed troubleshooting.

## Performance

### Startup
- < 100ms to ready state
- < 200ms including .NET initialization

### Runtime
- Memory: ~50 MB
- CPU: 0-1% idle
- Hotkey response: < 50ms

### Log Management
- Auto-rotation at 1 MB
- Old logs renamed to `.old.log`
- Roughly ~10,000 operations per 1 MB

## Architecture Highlights

### Organized into Layers

```
User Input
    ↓
TrayApp (UI) ← orchestration
    ↓
Services (Business Logic)
├─ VirtualDesktopPinHelper
├─ GlobalHotkey
└─ AppLogger
    ↓
Interop (Windows APIs)
└─ ComInterfaces
```

### Thread Safety
- UI thread: TrayApp, GlobalHotkey, VirtualDesktopPinHelper
- Safe: AppLogger (lock-based)

### Error Handling
- All exceptions logged
- User-friendly error dialogs
- Graceful degradation (e.g., failed hotkey → use tray menu)

## Version Information

- **Version:** 1.0
- **.NET Target:** net8.0-windows
- **Last Updated:** v1 Release
- **Status:** Stable

## Roadmap (Future Versions)

Potential features for future versions:
- Custom hotkey configuration UI
- Pinning profiles
- Automatic window pinning rules
- Settings GUI
- Application exclusion list

See [FEATURES.md](./FEATURES.md#non-features-v1) for what's explicitly not in v1.

## Contributing

### Code Quality Standards
- Follow C# conventions (PascalCase public, _camelCase private)
- No comments except "why" - code should be self-documenting
- Keep methods small and focused
- Always log errors with context

### Testing
Before submitting:
1. ✅ Application starts
2. ✅ Hotkey works
3. ✅ Tray icon displays
4. ✅ Pin/unpin functions
5. ✅ No new errors in logs

### Documentation
Update these when making changes:
- FEATURES.md (for new features)
- ARCHITECTURE.md (for structural changes)
- API.md (for API changes)
- CHANGELOG (version history)

## License & Attribution

WindowPin v1 - A C# rewrite of the original AutoHotkey script.

Based on Virtual Desktop APIs documented in:
- https://github.com/jamesjccccc/VirtualDesktop

## Support

### Finding Help
- Check logs: `%LOCALAPPDATA%\WindowPin\windowpin.log`
- Review [ARCHITECTURE.md](./ARCHITECTURE.md) for how it works
- See [API.md](./API.md) for usage examples

### Reporting Issues
Include:
1. Windows version
2. Error message or unexpected behavior
3. Relevant log lines
4. Steps to reproduce

---

**Documentation for v1 Release**  
**Last Updated:** v1.0  
**Maintainer:** Development Team
