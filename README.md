# SampleFormUIStructure

VB.NET WinForms test suite targeting `.NET Framework 4.8`.

Goal: provide deterministic, static `InitializeComponent` structures for parser/analyzer testing.

## Projects

- `SampleForms.BasicControls`: `Form01_BasicControls`
- `SampleForms.LayoutContainers`: `Form02_LayoutContainers`
- `SampleForms.TabAndSplit`: `Form03_TabAndSplit`
- `SampleForms.MenusToolbars`: `Form04_MenusToolbars`
- `SampleForms.DataViews`: `Form05_DataViews`
- `SampleForms.DeepNesting`: `Form06_DeepNesting`
- `SampleForms.MultiFormPack`: `FormM01_LoginLike`, `FormM02_FilterPanel`, `FormM03_GridAndDetails`

## Notes

- Only standard visual WinForms controls are used.
- No runtime control creation is included.
- Forms are independent and deterministic.
