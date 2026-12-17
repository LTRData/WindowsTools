# Building and verifying WindowsTools

Use a .NET SDK on Windows that recognizes all project targets being restored, Windows desktop build components, and a Visual Studio/MSBuild version supporting WindowsTools.slnx. ColorList uses WPF and declares net40/net10.0-windows; GraphViewer uses WinForms and net35/net40 plus net10.0-windows/net11.0-windows. Dataviewer, FileOpen and QuickBrowser use WinForms and retain net20/net40 plus net10.0-windows/net11.0-windows. GraphViewer.Review targets net10.0-windows and references GraphViewer. Selecting a framework for a build does not limit its implicit restore to that framework; the multi-target projects declaring net11.0-windows require an SDK that recognizes it. Install the relevant reference assemblies and Windows Desktop Runtime. Windows targeting during build does not provide a Unix runtime.

```powershell
dotnet build ColorList/ColorList.csproj -c Release -f net10.0-windows
dotnet build GraphViewer/GraphViewer.vbproj -c Release -f net10.0-windows
dotnet run --project GraphViewer.Review/GraphViewer.Review.csproj -c Release -f net10.0-windows
```

Directory.Build.props sets most outputs to bin/Release/<framework>/ or bin/Debug/<framework>/; GraphViewer overrides to root Release/<framework>/ or Debug/<framework>/. Preserve VB Option Strict/Explicit and the existing designer/resource settings. GraphViewer's historical bitmap/icon resources require the full Windows MSBuild resource toolchain for net35/net40. From a Visual Studio Developer shell after restore:

```powershell
msbuild GraphViewer/GraphViewer.vbproj /p:Configuration=Release /p:TargetFramework=net35
msbuild GraphViewer/GraphViewer.vbproj /p:Configuration=Release /p:TargetFramework=net40
```

See [docs/graphviewer-migration.md](docs/graphviewer-migration.md) and [.github/workflows/graphviewer-review.yml](.github/workflows/graphviewer-review.yml) for the local producer-package workflow, fresh package resolution and focused review. GraphViewer references MathExpression 1.1.0 and FunctionPlotting 1.2.0; Dataviewer restores System.Data.Odbc on modern targets and requires a matching native ODBC driver at runtime. Verify resolved packages; use local feeds, not package publication, for coordinated changes.

GraphViewer.Review checks GDI+ drawing, five image encoders, print margins/graphics state, diagnostics and overlays/resize; it does not send physical print jobs. GRAPHVIEWER_REVIEW_OUTPUT can retain sample output. Verify actual UI appearance, DPI, resources/icons, saved preferences and relevant printer behavior separately. For Dataviewer use a disposable database; for FileOpen use harmless local fixtures and confirm runtime-specific launch behavior; for QuickBrowser use controlled pages and check placement, zoom and kiosk mode. Never expose real connection strings or invoke untrusted executables. Report commands, actual OS/framework, UI/functional coverage and unavailable targets.
