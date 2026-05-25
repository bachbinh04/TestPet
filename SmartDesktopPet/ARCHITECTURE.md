# SmartDesktopPet Architecture

## Local-first desktop app

The WPF app owns the desktop pet experience:

- transparent always-on-top pet window
- random movement controller
- proactive speech bubble
- local settings persisted to `%APPDATA%/SmartDesktopPet/settings.json`
- chat window
- screenshot capture for chat context

The desktop app should keep AI/cloud integrations behind service interfaces so UI code stays simple and testable.

## AWS services planned

Use these services when the backend is added:

1. Amazon Bedrock: AI chat and image/screenshot reasoning.
2. API Gateway: public HTTPS API for the desktop client.
3. AWS Lambda: serverless chat, account, and sync handlers.
4. Amazon DynamoDB: user profile, pet state, and settings sync.
5. Amazon S3: pet assets, screenshot uploads, and backups.
6. Amazon Cognito: user login and token management.
7. Amazon CloudWatch: logs, metrics, alarms, and error tracing.

## Upgrade path

1. Keep the WPF app local-only until movement, settings, and chat UI are stable.
2. Add an `IAiChatService` interface.
3. Implement a local assistant first, then a Bedrock-backed assistant later.
4. Upload screenshots to S3 only after the user confirms sending them.
5. Store only small app state in DynamoDB; keep large binary files in S3.
