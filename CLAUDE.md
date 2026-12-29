# Collection Sections, our fork

@standards/guidelines.md

Read the guidelines above in full before writing or reviewing C# here. What is particular to this repo:

- **It is a fork.** Upstream's code is upstream's design and style: leave both alone, its reflection into Jellyfin and Home Screen Sections included. Our changes are small, each its own commit, marked `homelab:` where they sit in upstream's files; anything larger goes in a new file. The branch `homelab/<version>` carries them on upstream's `main`, which has the fix for rows frozen since Jellyfin's start (its #29) that 2.3.11.0 lacks.
- **The rules bind the lines we change,** not upstream's. The fork point is in `tests/check`.
- **Nothing is offered upstream:** no pull requests, issues or comments.
- **Official hooks first.** Private access to Jellyfin, or replacing one of its services, only after a conversation with the maintainer. Rewriting running code is banned in what we add. An exception to a rule needs its written reason beside the code.
- **Controller actions here name Jellyfin's types in their signatures.** A type the server no longer has would stop it starting, so a build for a new Jellyfin version is started against that version before it ships. Add no more of them.
- **This repo is public:** nothing private in a file or a commit message: no names, addresses or hosts, and no notes about a running server. Test data uses made-up names (alice, example.com).

## Build and test

```sh
tests/run       # our tests, against the Jellyfin version we ship for; needs the .NET 10 SDK. Not in upstream's solution
tests/check     # the rules in standards/, on our lines; also names the commit we forked at
dotnet build src/Jellyfin.Plugin.CollectionSections/Jellyfin.Plugin.CollectionSections.csproj -c Release -p:JellyfinVersion=12.4.0 -o build
```

The tests don't see how Jellyfin loads the plugin or keeps a collection: after a change, add and remove a title in a real Jellyfin and see the row follow without a restart. Home Screen Sections keeps its rows for a while, so make sure the plugin itself was asked (its log says so).

A release is a tag `<version>-homelab.<n>`; `.github/workflows/homelab-release.yml` runs both scripts, then builds it. `standards/` is a copy shared between repos: don't edit it here.
