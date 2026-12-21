# dotnet-api-starter

Expose a deterministic parcel weight quote through ASP.NET Core.

## Run and test

Use a clean checkout. CI runs the same commands.

```sh
dotnet build
dotnet run --no-build -- --self-test
```

## Example

Run `dotnet run --urls http://127.0.0.1:5050` and request `/quote/501`. Expect `{"cents":400}`. Each started 500 g adds 100 cents to a 200 cent base.

## Limitations

Illustrative rates only. The self-test covers the calculation and bad weights. Add integration tests for proxies, TLS and request limits before deployment.

[Contribute](CONTRIBUTING.md) · [Security](SECURITY.md) · [MIT](LICENSE)
