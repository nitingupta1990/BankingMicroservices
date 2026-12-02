# Banking microservices

## Run with Docker Compose

Install Docker with the Compose plugin, start the Docker engine, and run from the repository root:

```powershell
docker compose up --build
```

Customer Service is available at `http://localhost:5001` and Account Service at `http://localhost:5002`. The services use their Compose DNS names (`customerservice` and `accountservice`) on the shared `banking-net` network for HTTP calls on port 8080. HTTPS is not configured for the containers; use a TLS-terminating proxy or configure certificates and HTTPS endpoints before using this setup outside development. The services currently use in-memory data, which is reset when the containers restart; no database connection strings are required.

To check Account Service can reach Customer Service, request the seeded account. The response includes its customer, fetched from Customer Service:

```powershell
Invoke-RestMethod http://localhost:5002/api/accounts/aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa
```

To check the reverse direction, create a customer and an account, then delete the customer. Customer Service calls Account Service to remove the customer's accounts before returning 204:

```powershell
$customer = Invoke-RestMethod http://localhost:5001/api/customers -Method Post -ContentType 'application/json' -Body '{"fullName":"Test Customer","email":"test@example.com","phoneNumber":"1234567890"}'
$body = @{ customerId = $customer.id; initialDeposit = 10 } | ConvertTo-Json
$account = Invoke-RestMethod http://localhost:5002/api/accounts -Method Post -ContentType 'application/json' -Body $body
Invoke-WebRequest "http://localhost:5001/api/customers/$($customer.id)" -Method Delete
```

The account should no longer be present after the delete. Stop the services with `docker compose down`.
