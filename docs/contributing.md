# Contributing

## Build and test

```bash
dotnet build Toast.Avalonia.slnx
dotnet test Toast.Avalonia.Tests
```

The tests cover the service, the stacking math and the swipe logic, plus headless UI tests that drive a real
`Toaster` with simulated mouse input. They run on .NET 8 and .NET 10.

## Avalonia 11 and 12

One codebase builds both package lines. `AvaloniaVersion` in [`Directory.Build.props`](../Directory.Build.props)
picks the Avalonia version for every project, and the package version follows it. It defaults to `11.1.0`; pass
`-p:AvaloniaVersion=12.2.1` to build, test or pack against Avalonia 12:

```bash
dotnet test Toast.Avalonia.Tests -p:AvaloniaVersion=12.2.1
```

| `AvaloniaVersion` | Package | Library targets | Test framework |
|---|---|---|---|
| `11.1.0` (default) | 11.1.0 | netstandard2.0, net8.0, net10.0 | xUnit 2 |
| `12.2.1` | 12.2.1 | net8.0, net10.0 | xUnit v3 (required by `Avalonia.Headless.XUnit` 12) |

Run the tests against both lines before a release.

## Pack

```bash
dotnet pack Toast.Avalonia -c Release -o artifacts
dotnet pack Toast.Avalonia -c Release -o artifacts -p:AvaloniaVersion=12.2.1
```

This produces `Toast.Avalonia.11.1.0.nupkg` and `Toast.Avalonia.12.2.1.nupkg`.

## Run the demo

```bash
dotnet run --project Toast.Avalonia.Demo
```

## Regenerate the screenshots and the video

Everything in [`docs/media`](media) is generated from the demo's real UI, rendered headlessly with Skia, so it can
be refreshed after any visual change:

```bash
dotnet run -c Release --project tools/Toast.Avalonia.DocsCapture -- docs/media
```

Pass `screenshots` or `video` as a second argument to generate only one of them. The video and the GIF need
[ffmpeg](https://ffmpeg.org) on the `PATH`. The tour itself (where the cursor goes, the captions) is scripted in
`tools/Toast.Avalonia.DocsCapture/Program.cs`.

## Continuous integration

[`ci.yml`](../.github/workflows/ci.yml) runs on every push and pull request to `master`. It restores, builds, tests
and packs both lines (Avalonia 11.1.0 and 12.2.1) on .NET 8 and .NET 10, and keeps the packages as build artifacts.

## Releasing

[`publish.yml`](../.github/workflows/publish.yml) publishes to NuGet when a tag named after an Avalonia version is
pushed. The tag decides both the Avalonia version the package is built against and the package version.

### One-time setup

Publishing uses [NuGet Trusted Publishing](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing): no API key
is stored in the repository. Each run gets an OIDC token from GitHub, which `NuGet/login` exchanges for a short-lived
NuGet API key.

1. On nuget.org, open your account's **Trusted Publishing** page and add a policy:
   - Repository owner: `LDATuan`
   - Repository: `Toast.Avalonia`
   - Workflow file: `publish.yml`
   - Environment: leave empty (the job runs in the `nuget` environment, which any policy without one accepts)
2. Store your nuget.org **username** (your profile name, not your email) as a repository secret:

   ```bash
   gh secret set NUGET_USER
   ```

3. Optional: add required reviewers to the `nuget` environment (Settings → Environments) if releases should wait for
   an approval.

For a private repository, nuget.org activates a new policy for 7 days. The first successful publish within that time
makes it permanent. If it lapses, use **Activate for 7 days** on the policy and publish again.

### Publish a release

```bash
git tag v11.1.0
git push origin v11.1.0
```

The workflow checks that Avalonia 11.1.0 exists, runs the tests, packs `Toast.Avalonia.11.1.0.nupkg` with its
symbol package, pushes both to NuGet through Trusted Publishing, and creates a GitHub release with the packages attached. To release both lines,
push one tag per line (for example `v11.1.0` and `v12.2.1`).

Pushing a version that is already on NuGet is skipped rather than failing.

### Try it without publishing

Run **Publish** from the Actions tab, enter a version such as `12.2.1`, and keep **dry-run** checked. It builds,
tests and packs, and uploads the packages as an artifact, without pushing anything.
