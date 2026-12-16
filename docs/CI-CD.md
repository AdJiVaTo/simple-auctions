# CI/CD

## Continuous Integration (CI)

We use GitHub Actions to automatically build and test our application. The workflow runs when a pull request is created or updated for `dev` or `main`, and when changes are pushed to these branches.

The workflow includes:

- Building the application.
- Running unit tests with xUnit.
- Running integration tests with a temporary MySQL database.
- Running API tests with Postman and Newman.
- Running security checks.
- Saving test results as artifacts.

## Security

We use Gitleaks to check the repository for exposed secrets. We also use static code analysis to identify potential problems in the code.

Our dependency gate checks NuGet packages for known vulnerabilities. If a High or Critical vulnerability is found, the workflow fails and deployment is blocked.

One security risk is exposing database passwords or API keys in the source code. To reduce this risk, we store sensitive information in GitHub Secrets and environment variables.

## Quality Gate

Both `dev` and `main` are protected by a ruleset called CI Quality Gate.

The following checks must pass before a pull request can be merged:

- Security
- Build
- Unit Tests
- Integration Tests
- API Tests

## Test Reports

Test results are saved as artifacts in GitHub Actions and are available for 30 days.

- Unit tests: TRX report.
- Integration tests: TRX report.
- API tests: JUnit XML reports.

These reports can be downloaded from the workflow run.

## Continuous Deployment (CD)

The application is hosted on Render using Docker. The MySQL database is hosted on Railway.

The deployment workflow is configured to run automatically when changes are merged into `main` and all required CI checks have passed.

After deployment, the workflow checks the `/health` endpoint to verify that the API is running.

## Database

The production database is hosted on Railway. Integration tests and API tests use separate temporary MySQL databases in GitHub Actions.

The production database user has limited permissions to reduce security risks.

## Branch Strategy

We work in separate feature branches and create pull requests to `dev`. When the application is tested and ready for release, changes are merged from `dev` into `main`.