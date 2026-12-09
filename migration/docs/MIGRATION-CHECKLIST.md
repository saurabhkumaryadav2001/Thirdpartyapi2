# .NET Framework to .NET 8 migration checklist

## Discovery
- [ ] Record exact framework target for every project (4.0, 4.5, 4.7.2, 4.8).
- [ ] Inventory Web Forms, MVC 5, Web API 2, Windows Services, WCF, ASMX, COM and native dependencies.
- [ ] List NuGet packages and check modern .NET compatibility.
- [ ] Search for System.Web, remoting, AppDomain, GAC, registry and Windows-only APIs.
- [ ] Capture API contracts, auth flows, database behaviour and deployment assumptions.

## Prepare
- [ ] Create a migration branch and retain a deployable legacy baseline.
- [ ] Add characterization/unit/integration tests before refactoring.
- [ ] Extract business logic from Global.asax, controllers and static helpers.
- [ ] Separate DTO/domain logic from framework-specific code.

## Port
- [ ] Convert to SDK-style project and net8.0.
- [ ] Replace packages.config with PackageReference.
- [ ] Replace Global.asax/Startup with Program.cs and middleware.
- [ ] Replace System.Web.Http with ASP.NET Core MVC.
- [ ] Replace ConfigurationManager with IConfiguration/options.
- [ ] Replace manual HttpClient creation with IHttpClientFactory.
- [ ] Replace HttpModules/filters with middleware/filters as appropriate.
- [ ] Review JSON serializer differences.
- [ ] Review authentication, authorization, CORS, cookies, sessions and CSRF.
- [ ] Review EF/ADO.NET/Dapper provider and transaction behaviour.
- [ ] Replace unsupported packages and platform APIs.

## Validate
- [ ] Run unit and integration tests.
- [ ] Verify status codes, headers, serialization, date/time and null handling.
- [ ] Test provider timeouts, retries and throttling.
- [ ] Test SQL queries, transactions and connection pooling.
- [ ] Validate health checks, logging, TLS, secrets and deployment.
- [ ] Canary release, monitor and retain rollback.
