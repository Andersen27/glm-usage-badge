# Authorize with a pasted API key instead of reusing the ZCode login

Z.ai publishes no OAuth flow for third-party apps: ZCode signs in through a private client and keeps its tokens encrypted in its own storage, so a badge that reuses that login has to impersonate ZCode's client or decrypt another app's files, and breaks whenever either changes. The badge therefore asks for a Coding Plan API key once, stores it in Windows Credential Manager, and sends it to the quota endpoint the same way the official Z.ai usage plugin does.
