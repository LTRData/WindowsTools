# WindowsTools architecture

Independent Windows desktop applications and a GraphViewer review executable, using Windows Forms or WPF rather than one shared UI framework.

| Project | Responsibility |
| --- | --- |
| GraphViewer | VB WinForms graph state, expression selection, viewport, rendering, print/export |
| GraphViewer.Review | Focused native rendering and UI behavior review |
| Dataviewer | VB WinForms ODBC query and editable data grid |
| ColorList | WPF system brush display |
| FileOpen | Repeated Windows file selection and process launch |
| QuickBrowser | WinForms legacy WebBrowser host, URL and kiosk/display options |

GraphViewer uses Library's MathExpression for binding/evaluation and FunctionPlotting for portable plot geometry. An application-owned System.Drawing renderer serves painting, printing and export. Preserve the committed graph model separately from formula-box edits: redraw captures formulas, resizing reprojects existing curves, overlays are retained according to the setting and export/printing use the committed plots. Numerical calculus is sampled and does not cross non-finite gaps; do not claim complete discontinuity detection. See the [migration notes](docs/graphviewer-migration.md).

Dataviewer owns ODBC connection/query and row-update orchestration, not a database engine. Updates may be consequential; protect connection data and respect driver/query limitations. FileOpen's Process.Start behavior varies between Framework and modern .NET defaults. QuickBrowser depends on the legacy Internet Explorer-based control, not a modern browser engine.

Each desktop project owns its own UI, resources and settings. Preserve the current Dataviewer/GraphViewer icons and editable SVGs, the embedded form icons and shared LTR Data AboutBox logo, and QuickBrowser's original icon. License and trademark distinctions are documented in README. Do not replace these with old template resources. Shared mathematical algorithms remain in Library; no cross-application dependency or rendering framework is required.
