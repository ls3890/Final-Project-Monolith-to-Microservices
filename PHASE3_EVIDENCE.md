# Phase 3 Evidence Checklist

## 1) Start stack with scaled catalog replicas
```bash
docker compose -f docker-compose.yml up --build --scale productcatalogservice=2
```

## 2) Prove gateway entry point
- Call only via gateway base URL:
  - http://localhost:8080
- Screenshot:
  - API call through gateway succeeds.

## 3) Prove BFF aggregation
- Endpoint:
  - GET http://localhost:8080/api/bff/order-details/{orderId}
- Expected:
  - response includes order + product + inventory fields.
- Screenshot:
  - response payload showing aggregated data.

## 4) Prove load balancing
- Repeatedly call product endpoint through gateway.
- Observe response header:
  - X-Container-Id
- Expected:
  - value alternates across replica container IDs.

Example (PowerShell):
```powershell
1..10 | ForEach-Object {
  try {
    $r = Invoke-WebRequest -Uri "http://localhost:8080/api/products" -UseBasicParsing
    "Status=$($r.StatusCode) X-Container-Id=$($r.Headers['X-Container-Id'])"
  } catch {
    $_.Exception.Message
  }
}
```

- Screenshot:
  - terminal output showing at least two distinct container IDs.

## 5) Kill one replica and verify continuity
- Find productcatalogservice containers and stop one.
- Keep calling endpoint via gateway.
- Expected:
  - requests continue to succeed.

Example:
```bash
docker ps --format "{{.Names}}" | findstr productcatalogservice
docker stop <one_replica_name>
```

- Screenshot:
  - service still responds after one replica is stopped.

## 6) Stop stack
```bash
docker compose -f docker-compose.yml down
```
