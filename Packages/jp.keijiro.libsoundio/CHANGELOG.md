# Changelog

## [1.0.7] - 2026-12-03

- Raised the minimum Unity version to 6000.3 (Unity 6.3).
- Removed legacy code paths for Unity versions earlier than 2021.2.
- Added changelog, documentation, and license URLs to the package manifest.
- Added `CHANGELOG.md` to the package.

## [1.0.6] - 2025-10-09

- Updated the macOS libsoundio binary to fix compatibility issues with macOS 26
  Tahoe.

## [1.0.5] - 2023-10-20

- Improved multi-track I/O support on macOS. The previous binary only handled
  the first two channels of multi-track devices (e.g., Roland MC-101 provides
  five stereo tracks); it now exposes all ten channels with a non-regular
  channel layout.

## [1.0.4] - 2022-01-28

- Modified the plugin metadata to fix an issue where the standalone player
  threw `DllNotFoundException` on Apple silicon.

## [1.0.3] - 2021-08-17

- Added .NET Standard 2.1 support on Unity 2021.2.
- Removed the NuGet dependency to avoid DLL conflicts.

## [1.0.2] - 2021-07-21

- Added Apple silicon support.

## [1.0.1] - 2020-03-08

- Simplified the plugin settings to avoid an issue with Burst.
- Fixed the usage of `AtomicSafetyHandle`.

## [1.0.0] - 2020-02-18

- Initial release.
