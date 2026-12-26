# Werewolf

This is a fork of Werewolf for Telegram, an online chat game originally
built for Telegram and now being expanded to support multiple chat platforms,
including Discord.

## Project Status

> [!WARNING]
> **Werewolf is currently undergoing major redevelopment and is not yet
> ready for production use or to replace existing servers.**
>
> The core framework has been modernised and Discord support has been
> implemented. However, Telegram support has not yet been reimplemented,
> and the websites and frontends still require significant work.

### Modernisation and Progress

The project is being extensively refactored to improve maintainability,
reduce code duplication, and support multiple chat platforms through a
shared, platform-independent architecture.

#### ✅ .NET 10 Upgrade

- Upgraded the bot framework to .NET 10.
- The upgraded bot framework is running successfully.
- Modernised the application architecture using standard .NET components:
  - Entity Framework Core (EF Core) for database access.
  - `ILogger` for application logging.
  - .NET Generic Host and hosting extensions.
  - Dependency injection through `IServiceProvider`.

#### ✅ Multi-Platform Architecture

- Refactored the project to support multiple chat platforms through
  a shared, platform-agnostic framework.
- Separated platform-specific communication from shared game logic.
- Implemented Discord integration.
- Telegram integration has not yet been reimplemented.

#### ✅ Code Cleanup and Consolidation

- Consolidated duplicated functionality across projects into shared
  components.
- Reduced code duplication and improved separation of responsibilities.
- Improved overall code organisation and maintainability.

#### ✅ Control / Node Communication

- Reworked communication between WerewolfControl and WerewolfNode.
- Introduced reflection-based packet serialisation and deserialisation.
- Reduced repetitive packet-handling logic, complex control flows,
  and string-based comparisons.

#### ✅ Game Logic and Role System

- Reworked the day/night cycle architecture.
- Refactored the role system to encapsulate role-specific behaviour
  within dedicated classes.
- Reduced string-based role comparisons and scattered conditional logic.
- Improved extensibility and maintainability of game mechanics.

#### ✅ Testing Support

- Added a basic bot to simplify development and testing.

### 🚧 Outstanding Work

The following areas still require development or validation:

- **Dev, admin and moderator commands:** Gameplay commands, and important administrative and moderation commands have implemented, but many other admin and moderator commands remain unimplemented.
- **Telegram integration:** Reimplement Telegram support using the new
  platform-independent architecture.
- **Websites and frontends:** Existing web components have not yet been
  tested against the modernised framework and are expected to require
  substantial additional work.
- **Testing and stabilisation:** Further testing and validation are
  required before the project can be considered production-ready.

### Current Readiness

| Component | Status |
|-----------|--------|
| .NET 10 framework upgrade | ✅ Completed |
| Modern .NET hosting, logging and dependency injection | ✅ Implemented |
| Shared multi-platform architecture | ✅ Implemented |
| Discord integration | ✅ Implemented |
| Telegram integration | ❌ Not yet implemented |
| Code consolidation and cleanup | ✅ Completed |
| Control / Node communication refactoring | ✅ Completed |
| Day/night cycle and role system refactoring | ✅ Completed |
| Basic testing bot | ✅ Implemented |
| Websites and frontends | ⚠️ Untested / significant work remaining |
| Production readiness | ❌ Not ready |

## Architecture Overview

Werewolf uses a distributed architecture that separates platform
communication from game execution.

- **WerewolfControl** connects to chat platforms and routes messages
  to one or more game nodes when needed.

- **WerewolfNode** runs and administers games. Each node serves one
  platform and may run multiple games concurrently, for example,
  across different Telegram group chats or Discord servers.

- **Platform integrations** handle platform-specific communication.
  Telegram, Discord, and other chat services are treated as independent
  platforms, while game mechanics and shared functionality remain
  platform-agnostic.

This architecture allows new chat platforms to be supported without
duplicating the underlying game logic.

## Requirements

- .NET 10
- Windows or Linux
- Database:
  - Microsoft SQL Server
  - MySQL
  - SQLite

## Language Contributions

For language file updates, please submit the XML file to the
Telegram support chat and ask for assistance.

## Development Notice

This project remains under active development.

Although significant architectural improvements have been completed,
functionality may still be incomplete, unstable, or subject to change.

**The current version should be considered a development version
rather than a production-ready replacement for existing Werewolf servers.**