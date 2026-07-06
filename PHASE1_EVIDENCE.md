# Phase 1 Evidence Checklist

Use this file as your submission evidence for Phase 1.

## 1) Run Command (single command)
```bash
docker compose -f docker-compose.phase1.yml up --build
```

## 2) URLs to verify
- Swagger: http://localhost:5027/swagger

## 3) Suggested demo flow (and what to capture)

### Step A - System up
- Action:
  - Run compose command above.
- Screenshot:
  - Terminal showing both containers up: monolith-api + phase1-sql.

### Step B - Login and get JWT
- Action:
  - In Swagger: POST /api/Auth/login
- Request body example:
```json
{
  "email": "admin@example.com",
  "password": "Admin123!"
}
```
- Screenshot:
  - Successful response with token.

### Step C - Create product (gift)
- Action:
  - Authorize in Swagger with Bearer token.
  - POST /api/Gifts
- Request body example:
```json
{
  "name": "Phase1 Gift",
  "price": 50,
  "category": "Demo",
  "donatorId": 1
}
```
- Screenshot:
  - 201/200 response for created gift.

### Step D - Place order
- Action:
  - POST /api/purchases with GiftId + Quantity
  - POST /api/purchases/confirm
- Request body example:
```json
{
  "giftId": 1,
  "quantity": 1
}
```
- Screenshot:
  - successful add + confirm responses.

### Step E - Verify inventory effect
- Action:
  - GET /api/Gifts
  - confirm product/order-related fields changed as expected.
- Screenshot:
  - output proving order impacted product/inventory-related state.

## 4) Required text to include in submission
- Architecture diagram: from PHASE1_MONOLITH.md
- Endpoints list: from PHASE1_MONOLITH.md
- Three scale problems: from PHASE1_MONOLITH.md

## 5) Stop command
```bash
docker compose -f docker-compose.phase1.yml down
```
