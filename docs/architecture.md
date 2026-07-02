# Architecture

Atlas is planned as a native Windows application with a local-first architecture.

## High-level structure

- UI layer: the browsing experience, previews, filters, and navigation
- Application layer: indexing, search, tagging, and state management
- Data layer: local file system access and metadata persistence

## Design direction

The initial implementation should keep the architecture simple and modular so the product can grow without becoming brittle.

## Key considerations

- Preserve user files in place
- Avoid unnecessary imports or duplication
- Keep indexing and search fast
- Separate UI concerns from data and discovery logic
- Make future extensibility straightforward
