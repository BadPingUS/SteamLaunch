# Security

SteamLaunch reads local Steam library and account metadata, including the most
recent account's Steam ID and account name. It passes that identity to the game
through environment variables. It does not prompt for Steam credentials or
send this metadata to a service itself.

Configuration files choose an executable and its arguments. Treat them as
trusted local input and review configurations received from someone else.

Do not attach `loginusers.vdf`, credentials, tokens, account identifiers, or
unredacted environment dumps to public issues. Use synthetic account data in
reproductions.

For a sensitive report, use GitHub's **Report a vulnerability** option if the
repository offers it. Otherwise, ask a BadPingUS maintainer for a private
reporting channel before sharing details. No response-time commitment or
security support window is currently defined.
