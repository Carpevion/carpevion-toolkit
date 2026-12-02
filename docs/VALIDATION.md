# Release gates

- Validate metadata with `python3 scripts/validate.py`.
- Install all five packages into clean Unity 2022.3 and Unity 6 projects using UPM Git URLs; add each package to manifest testables and install Unity Test Framework.
- Run EditMode tests and verify editor menus, sample usage, report cancellation and build settings confirmation.
- Test XR head pose on real OpenXR hardware; pose is tracking-space, not world-space.
- Select a license before distribution; verify package-specific tags and changelogs.
- No release until all gates pass.
