# WindowPin v1 Agentic Workflow

## Overview

This document defines the automated workflow and decision rules for Claude agents working on the WindowPin project at v1.

## Project Identity

- **Project:** WindowPin - Window Virtual Desktop Pinning Utility
- **Language:** C# (.NET 8.0 Windows Forms)
- **Version:** v1 (Stable Release)
- **Architecture:** Professionally organized with src/UI, src/Services, src/Interop

## Principles

### 1. Respect the Architecture
- Keep components in their respective namespaces
- Services in `WindowPin.Services` - no UI logic
- UI logic in `WindowPin.UI` - orchestrate services
- Interop in `WindowPin.Interop` - COM definitions only
- Don't blur boundaries between layers

### 2. Thread Safety First
- All service calls assume UI thread (except logging)
- AppLogger is the only thread-safe service (lock-based)
- Never add background threading without explicit approval
- Document any async/threading code clearly

### 3. Error Handling Strategy
- Never silently ignore errors in critical paths
- Log all exceptions with context
- Provide graceful degradation (e.g., hotkey registration failure)
- Show user-friendly error dialogs for critical issues

### 4. Code Quality Standards
- No comments except for "WHY" - code should be self-documenting
- Follow C# naming conventions (PascalCase for public, _camelCase for private)
- Keep methods focused and small
- Use null-coalescing and null-conditional operators

## Common Tasks & Decision Rules

### Task: Add a New Feature

**Pre-check:**
1. Does it fit within v1 scope? Check FEATURES.md
2. Which layer does it belong? (UI, Service, or Interop)
3. Does it require new dependencies? (Should be avoided)

**Workflow:**
1. Create the component in the appropriate namespace
2. Update ARCHITECTURE.md if adding new services
3. Add public API to API.md
4. Build and verify: `task build`
5. Test the feature manually
6. Update version docs if behavior changes

**Approval Required For:**
- New dependencies (NuGet packages)
- Changes to public API surface
- New hotkeys or hardcoded values
- Threading or async operations

### Task: Fix a Bug

**Investigation:**
1. Check the log file location: `%LOCALAPPDATA%\WindowPin\windowpin.log`
2. Examine recent commits: `git log --oneline -20`
3. Reproduce the bug locally
4. Add logging to pinpoint the issue

**Fix Workflow:**
1. Identify the component (service or UI)
2. Add defensive checks if needed
3. Ensure error logging is clear
4. Test the fix multiple times
5. Verify no regressions in related features

**Testing Checklist:**
- Does the application still start?
- Does the hotkey still work?
- Does the tray icon display correctly?
- Are errors logged with full context?

### Task: Refactor Code

**Constraints:**
- Must not change public API
- Must not change behavior
- Must pass all existing tests (if any)
- Must not reduce code clarity

**Allowed Refactorings:**
- Extracting helper methods
- Improving variable names
- Reorganizing code within a method
- Consolidating similar logic

**Blocked Refactorings:**
- Changing namespace structure without approval
- Moving components between layers
- Removing "unused" code (might be for future use)
- Introducing new patterns or frameworks

### Task: Update Documentation

**When to Update:**
- Public API changes
- Architecture changes
- New features added
- Breaking behavior changes

**Documentation Files:**
- **FEATURES.md** - What does the app do?
- **ARCHITECTURE.md** - How is it organized?
- **API.md** - How do developers use it?
- **workflow.md** - How do agents work on it? (this file)

**Review Checklist:**
- Is the content accurate to current code?
- Are examples still valid?
- Are version numbers correct?
- Are cross-references still accurate?

### Task: Build or Run Application

**Standard Commands:**
```bash
# Development build
task build:debug

# Release build
task build

# Run after building
task run

# Clean build
task clean
```

**Build Verification:**
- 0 errors expected
- 0 warnings expected
- Executable should be ~149 KB (Release)

## Code Review Checklist

When reviewing or modifying code, ensure:

### Architecture
- [ ] Component is in correct namespace
- [ ] Responsibilities are clear
- [ ] Services don't contain UI logic
- [ ] UI doesn't access Interop directly

### Code Quality
- [ ] No unnecessary comments
- [ ] Proper null handling (? and ??)
- [ ] Resources are disposed (IDisposable)
- [ ] Error messages are user-friendly

### Logging
- [ ] Errors are logged with context
- [ ] Log messages are actionable
- [ ] No sensitive information in logs
- [ ] Log levels are appropriate

### Testing
- [ ] Application starts without errors
- [ ] Hotkey responds to input
- [ ] Tray icon shows correct state
- [ ] Pin/unpin operations work
- [ ] Error dialogs display correctly

## Deployment & Release

### Pre-Release Checklist
- [ ] All features documented in FEATURES.md
- [ ] API documentation updated in API.md
- [ ] Architecture documentation current
- [ ] No TODOs or FIXMEs in source
- [ ] Version number consistent
- [ ] Build succeeds with 0 warnings
- [ ] Manual testing complete

### Version Numbering
- v1.x = Bug fixes and minor improvements
- v2.x = New features or architecture changes
- v3.x = Major redesign or breaking changes

### Release Process
1. Tag git commit: `git tag v1.x.x`
2. Build release: `task build --configuration Release`
3. Verify executable: Check file size and functionality
4. Archive with version: `WindowPin-v1.x.x.exe`

## Handling Dependencies

### Current State
- **Zero NuGet dependencies** (pure .NET Framework)
- **Dependency on:** .NET 8.0 Windows Forms, Windows 10+ COM APIs

### Adding Dependencies
**Very strictly controlled:**
- Requires explicit approval
- Must solve a critical problem
- No alternatives exist
- Doesn't increase attack surface

**Never for:**
- Convenience (write it ourselves)
- "Industry standard" (not needed for v1)
- Configuration (hardcoded values fine for v1)
- Logging (AppLogger sufficient)

## Security Considerations

### In Scope
- Input validation for window titles (truncation prevents injection)
- Secure file access (AppLogger uses proper locking)
- No elevation of privileges
- No execution of user input

### Out of Scope (for v1)
- Certificate pinning
- Network communication
- Data encryption
- Remote access features

## Performance Guidelines

### Acceptable Ranges (v1)
- Startup time: < 200ms
- Hotkey response: < 100ms
- Memory usage: < 100 MB
- Log file: < 10 MB per month

### Optimization Order
1. Fix blocking operations (hotkey lag)
2. Reduce startup time
3. Reduce memory footprint
4. Everything else

## Testing Strategy

### Manual Testing
- **Before Every Build:**
  - Application starts
  - Hotkey works (Ctrl+`)
  - Tray icon shows
  - Tray menu opens

- **After Changes:**
  - Related feature still works
  - No regressions in other features
  - Error messages are clear
  - Logs capture activity

### Automated Testing
- Build always completes with 0 errors
- No static analysis warnings (future)
- No dependency vulnerabilities

## Common Mistakes to Avoid

### ❌ Don't...

1. **Add logging to every line**
   - Only log state changes and errors
   - Use structured info (HWND=0x... State=pinned)

2. **Catch and swallow exceptions**
   - Always log with context
   - Let critical exceptions propagate
   - Only silent-fail for non-critical operations

3. **Add "helper" methods that aren't used**
   - Write code for current needs, not future ones
   - Remove dead code, don't comment it out

4. **Use try-catch for flow control**
   - Check conditions before attempting
   - Only catch expected exceptions

5. **Modify public API without updating docs**
   - API.md is the contract
   - Changes must be reflected immediately

6. **Leave hardcoded values without context**
   - Use named constants
   - Document "magic numbers"

7. **Write long methods**
   - Keep methods < 30 lines
   - Extract helper methods
   - Each method = one responsibility

### ✅ Do...

1. **Log at the boundaries**
   - Log before/after external calls
   - Log all errors with full context
   - Use appropriate log levels

2. **Dispose resources explicitly**
   - Icons, StreamWriters, Mutexes
   - Use IDisposable pattern
   - Call in finally or using statements

3. **Validate inputs at boundaries**
   - Window titles (truncate)
   - HRESULT codes (check)
   - File paths (ensure exist)

4. **Document complex algorithms**
   - COM initialization
   - Hotkey message processing
   - Icon generation

5. **Keep commits focused**
   - One feature per commit
   - One bug fix per commit
   - Clear commit messages

## Decision Matrix

### Should we add this feature?

| Criteria | Yes | No | Maybe |
|----------|-----|----|----|
| Fits v1 scope | ✓ | ✗ | Plan for v2 |
| No new dependencies | ✓ | ✗ | Evaluate alternatives |
| Improves core functionality | ✓ | ✗ | Consider priority |
| < 200 lines of code | ✓ | ✗ | Break into smaller pieces |
| Can be tested manually | ✓ | ✗ | Add logging first |

### Should we refactor this code?

| Criteria | Yes | No |
|----------|-----|-----|
| Improves readability | ✓ | ✗ |
| Reduces duplication | ✓ | ✗ |
| Maintains behavior | ✓ | ✗ |
| Doesn't change API | ✓ | ✗ |
| Takes < 1 hour | ✓ | ✗ |

## Escalation Path

### When to Ask for Approval
- Adding dependencies
- Changing public API
- Architectural changes
- Performance optimizations
- Security modifications
- Breaking changes

### When to Proceed
- Bug fixes within component
- Documentation updates
- Code cleanup (non-breaking)
- Logging improvements
- Adding tests

## Emergency Procedures

### Application won't start
1. Check log file: `%LOCALAPPDATA%\WindowPin\windowpin.log`
2. Verify .NET 8.0 is installed
3. Check for corrupted executable (rebuild)
4. Look for mutex issues (kill existing process)

### Hotkey doesn't work
1. Check log for "RegisterHotKey failed"
2. Verify another app isn't using Ctrl+`
3. Test with fallback (tray menu)
4. Log diagnostic info before fixing

### High memory usage
1. Check log file size (may need rotation)
2. Monitor for resource leaks (IDisposable)
3. Profile during hotkey spam
4. Check for infinite loops

## Version Control

### Branch Strategy
- `main` = stable, released code
- Feature/bug branches for development
- Always branch from main
- Never force-push to main

### Commit Message Format
```
Brief description (imperative, < 70 chars)

Optional longer explanation about the "why" not the "what"
```

### Example
```
Fix hotkey registration when user is logged in as guest

RegisterHotKey was failing silently. Now we check the HRESULT
and provide user feedback through a warning dialog.
```

---

## Quick Reference

### Most Common Commands
```bash
# Build the project
task build

# Run the application
task run

# Clean build artifacts
task clean

# View all tasks
task help
```

### Key File Locations
- Source code: `src/`
- Logs: `%LOCALAPPDATA%\WindowPin\windowpin.log`
- Executable: `bin/Release/net8.0-windows/WindowPin.exe`
- Documentation: `docs/versions/v1/`

### Key Classes
- **TrayApp** - Main UI and orchestration
- **VirtualDesktopPinHelper** - Virtual desktop pinning logic
- **AppLogger** - Logging service
- **GlobalHotkey** - Hotkey registration
- **ComInterfaces** - Windows COM wrappers

### Important Constants
- Default hotkey: `Ctrl + backtick (0xC0)`
- Log rotation: 1 MB
- Tray icon size: 16×16 pixels
- Window title truncation: 40 characters
- Balloon notification: 2 seconds

---

**Last Updated:** v1 Release  
**Maintained By:** Development Team  
**Status:** Active
