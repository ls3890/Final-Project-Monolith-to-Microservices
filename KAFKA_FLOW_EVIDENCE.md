# Kafka Flow Evidence Checklist

## 1) Start full stack
```bash
docker compose -f docker-compose.yml up --build
```

## 2) Trigger order creation
- Call OrderService create order endpoint (through gateway or service).
- This publishes `OrderPlaced` to:
  - RabbitMQ queue (existing flow)
  - Kafka topic `order-placed-kafka` (new flow)

## 3) Verify Kafka consumer output
Check NotificationService logs:
```bash
docker compose -f docker-compose.yml logs -f notificationservice
```
Expected log includes:
- Kafka topic name
- partition and offset
- CorrelationId
- payload

## 4) Verify broker services up
```bash
docker compose -f docker-compose.yml ps
```
Expected running:
- kafka
- zookeeper
- rabbitmq

## 5) Evidence screenshots
- Running containers with kafka + rabbitmq
- NotificationService log line showing Kafka consumption with CorrelationId
- OrderService log line showing Kafka publish

## 6) Stop
```bash
docker compose -f docker-compose.yml down
```
