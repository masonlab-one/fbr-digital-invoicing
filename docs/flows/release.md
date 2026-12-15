# Release a version

_Step 11 of 11 in the [reading order](../README.md#reading-order)._

How a change reaches nuget.org. All three packages are released together, with the same version.

## Flow

```mermaid
sequenceDiagram
    autonumber
    actor Dev as Contributor
    actor M as Maintainer
    participant GH as GitHub
    participant CLA as CLA Assistant
    participant CI as ci workflow
    participant RW as release workflow
    participant NG as nuget.org

    Dev->>GH: Pull request to main
    GH->>CLA: first-time contributor?
    CLA-->>Dev: sign the CLA (one click)
    GH->>CI: dotnet test (incl. conformance kit), pack
    CI-->>GH: required check "dotnet"
    M->>GH: Squash-merge
    M->>GH: Create release with tag vX.Y.Z on main
    GH->>RW: push tag v*
    RW->>RW: Fail unless the tag is on main
    RW-->>M: Waits for "nuget" environment approval
    M->>RW: Approve
    RW->>RW: dotnet test, dotnet pack -p:Version=X.Y.Z (all packages)
    RW->>NG: NuGet/login trades the GitHub OIDC token for a 1-hour key
    RW->>NG: dotnet nuget push (skip duplicates)
```

## Before tagging

1. Move entries from each package's `PublicAPI.Unshipped.txt` to `PublicAPI.Shipped.txt` (previews may keep them).
2. Rename `[Unreleased]` in `CHANGELOG.md` to the version and date, and add a fresh `[Unreleased]`.
3. Keep the `-preview` suffix until the kit is verified against the live FBR sandbox.
4. Merge that change to `main`, then create the GitHub release.

## Guards

- `main` is protected: pull request and the `dotnet` check required, no force-push.
- The CLA must be signed before a contribution is merged.
- The `nuget` environment needs a maintainer's approval. No API key is stored.
- A version on nuget.org cannot be deleted, only unlisted.

---

<!-- nav -->
- Previous: [Architecture](../architecture.md)
- [Documentation home](../README.md)
