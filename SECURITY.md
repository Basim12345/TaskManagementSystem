# Security Policy

## Reporting a vulnerability

Please do not publish security-sensitive issues or secrets in a public issue. Contact the repository owner privately with the issue, its impact, and steps to reproduce it.

## Deployment checklist

- Replace the development JWT signing key with a long, unique secret.
- Configure production connection strings and secrets outside source control.
- Use HTTPS and restrict CORS to the deployed frontend origin.
- Change or remove the seeded demonstration accounts before public deployment.
