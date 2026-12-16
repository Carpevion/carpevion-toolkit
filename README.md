# Carpevion Toolkit

Modular Unity development utilities for XR and editor productivity. Initial source preview; not a validated release.

## Packages
- **XR Core**: Head pose in tracking space; no vendor SDK dependency.
  `https://github.com/Carpevion/carpevion-toolkit.git?path=/Packages/com.carpevion.xrcore`
- **Project Doctor**: Read-only project settings and build scene diagnostics; export text.
  `https://github.com/Carpevion/carpevion-toolkit.git?path=/Packages/com.carpevion.project-doctor`
- **Asset Auditor**: Report source files >=10 MiB and texture import limits above 2048; optional API exclusions.
  `https://github.com/Carpevion/carpevion-toolkit.git?path=/Packages/com.carpevion.asset-auditor`
- **Build Optimizer**: Dry-run recommendations and explicitly confirmed development flag changes.
  `https://github.com/Carpevion/carpevion-toolkit.git?path=/Packages/com.carpevion.build-optimizer`
- **Editor Tools**: Selection inspector and object ping utility.
  `https://github.com/Carpevion/carpevion-toolkit.git?path=/Packages/com.carpevion.editor-tools`

Install from Unity Package Manager > Add package from git URL, after merging the implementation. Unity 2022.3 LTS and Unity 6 LTS are targets, not verified compatibility claims. EditMode tests require Unity Test Framework and testables entries in the consuming project manifest. No destructive asset operations or external telemetry. License selection pending maintainer approval.


## Integrated preview capabilities

Includes XR trigger and device enumeration, largest-asset reports, missing enabled scene diagnostics, build duration/size logging and selection inspection. See [release checklist](docs/RELEASE_CHECKLIST.md) and [validation](docs/VALIDATION.md). Both metadata scripts must pass; Unity runtime validation and licensing remain required before distribution.
