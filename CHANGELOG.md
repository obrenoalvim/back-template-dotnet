# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## [Unreleased]

### Fixed

- `GET /api/books` returned 500 as soon as there was one book, because each author listed its books again in the JSON.

- Two registrations with the same email at the same time returned 500 to one of them. It now gets 409.
- Unexpected errors are sent as `application/problem+json`. They used to go out as plain `application/json`.
- A request cancelled by the client is no longer logged as a server error.

### Security

- `POST /api/auth/register` answers 400 to an invalid email or a password shorter than 8 characters. Empty passwords used to be accepted.
