# Contributor instructions

- Target .NET 10 and keep all Macro Deck packages pinned to the same stable SDK version in `Directory.Packages.props`.
- Build with `dotnet build SpicetifyDeck.slnx -c Release -warnaserror` and run tests with `dotnet test SpicetifyDeck.slnx -c Release`.
- Keep the manifest version and project version in sync. Store releases are built from published `v*` tags through the release workflow.
- Preserve existing user configuration when changing Spotify or Spicetify settings. Document platform-specific behavior and test it on the affected platform.
- Do not commit build output, secrets, signing keys, or locally generated plugin packages.
