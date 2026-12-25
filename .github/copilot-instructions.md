# Project context for Copilot

## What this project is

Werewolf is an online chat game. It was originally built for Telegram and has expanded to support multiple chat services, including Discord. The project calls these services **platforms**.

## Runtime architecture

- **WerewolfControl** is the main application. It connects to chat platforms, receives and sends chat messages, and forwards work to one or more game nodes when needed.
- **WerewolfNode** runs and administers games. A node is configured for one platform only, but can host multiple games concurrently—for example, games in several Telegram group chats or Discord servers.
- Platform integrations adapt each chat service to the game. Keep platform-specific concerns within those integrations and preserve platform-independent game behavior in the shared game/node logic.
- Control and node are separate applications that communicate over the solution's TCP infrastructure. Preserve their existing message and protocol contracts when changing either side.

## When changing the solution

- Treat Telegram as one supported platform, not as the definition of the whole game. Avoid making shared game logic Telegram-specific when the behavior should also work on other platforms.
- For changes to message routing or node communication, consider both WerewolfControl and WerewolfNode, and keep their protocol behavior compatible.
- A single node handles only one platform at a time; do not assume one node can mix Telegram and Discord games. Multiple games within that node's platform are expected.
