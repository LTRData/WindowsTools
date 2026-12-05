# WindowsTools agent instructions

Read [README.md](README.md), [ARCHITECTURE.md](ARCHITECTURE.md), [BUILD.md](BUILD.md) and [CONTRIBUTING.md](CONTRIBUTING.md). Independent Windows desktop applications and a GraphViewer review executable, using Windows Forms or WPF rather than one shared UI framework.

- Keep each application's behavior and runtime targets separate. Preserve WinForms/WPF designer-generated files, resource identities, project settings and editable icon sources; do not regenerate or replace them unnecessarily.
- GraphViewer delegates expression parsing/evaluation and plot geometry to LTRData.MathExpression and LTRData.FunctionPlotting. Keep its System.Drawing renderer and application state in this project; do not duplicate parser or numerical geometry logic or introduce SkiaSharp without approval.
- Preserve committed graph state, overlay behavior, viewport changes, finite-run sampling, numerical derivative/integral limits, printing and export contracts. Follow graphviewer-migration.md and Library's expression specification.
- Dataviewer edits ODBC rows through its data adapter; test against a disposable database and preserve parameter/connection handling, error reporting and per-user settings. Never expose real credentials or use production databases in tests.
- FileOpen and QuickBrowser have platform/runtime-specific behavior (shell execution defaults and legacy WebBrowser engine). Do not claim modern browser compatibility or silently redesign launch semantics or replace the browser engine.
- Preserve old .NET Framework targets and modern Windows TFMs, full MSBuild resource requirements, VB Option Strict and local style. Verify native UI/printing/resource behavior separately from compilation. Preserve MIT, artwork provenance and trademark distinctions in README.
- Use the focused GraphViewer.Review and package workflow when relevant, and test other applications independently. Report exact commands, framework, dependency versions, UI checks and unavailable targets. Do not change release/signing/publishing settings or merge PRs without authorization.
