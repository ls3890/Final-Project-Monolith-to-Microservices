# מיפוי דרישות מטלת הגמר מול המימוש בפרויקט

## מה המטלה מבקשת
מטרת המטלה היא לקחת מערכת Monolith עובדת, ולהפוך אותה בהדרגה למערכת Microservices ברמת Production, עם:
- קונטיינרים
- פיצול לשירותים
- Database per service
- Polyglot persistence
- API Gateway
- BFF
- Load balancing
- Async messaging
- Saga עם פיצוי
- Cache מבוזר
- Monitoring ו-Traceability

הדומיין שנדרש: מערכת הזמנות E-commerce עם יכולות של:
- צפייה במוצרים
- ביצוע הזמנה
- שריון מלאי
- התראה ללקוח על אישור/דחייה

## מה בוצע בפועל בפרויקט הזה
הפרויקט מבוסס על מערכת Chinese Auction, ובנוסף נבנה בו זרם E-commerce מלא דרך השירותים:
- OrderService
- ProductCatalogService
- InventoryService
- NotificationService
- ApiGateway

כלומר: נשמר הדומיין המקורי של הפרויקט, אבל מומשו גם היכולות שהמטלה דורשת עבור Order/Product/Inventory/Notification.

---

## מיפוי דרישות לפי שלבים

## שלב 1 - Monolith Baseline

### דרישות
1. API יחיד ב-.NET 8 עם Orders/Products/Inventory וללא פיצול לשירותים.
2. מסד נתונים רלציוני יחיד.
3. docker-compose יחיד להרצה.
4. תיעוד: דיאגרמה, endpoints, ו-3 בעיות סקייל.

### מצב בפרויקט
- הושלם.
- תיעוד מלא קיים בקבצים:
  - [PHASE1_MONOLITH.md](PHASE1_MONOLITH.md)
  - [PHASE1_EVIDENCE.md](PHASE1_EVIDENCE.md)
  - [docker-compose.phase1.yml](docker-compose.phase1.yml)
- יש Checkpoint ברור להרצה והדגמה.

---

## שלב 2 - פיצול ל-Microservices + Database per Service + Polyglot

### דרישות
1. לפחות 4 שירותים: Order, ProductCatalog, Inventory, Notification.
2. Database per service.
3. Polyglot persistence:
   - ProductCatalog במסד Document.
   - Order במסד רלציוני.
   - עוד בחירת NoSQL נוספת.
4. ADR לכל החלטת DB עם מונחים ACID, BASE, CAP.

### מצב בפרויקט
- הושלם.
- פיצול ל-4 שירותים בוצע:
  - [OrderService](OrderService)
  - [ProductCatalogService](ProductCatalogService)
  - [InventoryService](InventoryService)
  - [NotificationService](NotificationService)
- Database per service בוצע:
  - OrderService -> SQL Server (orders)
  - ProductCatalogService -> MongoDB
  - InventoryService -> PostgreSQL
  - NotificationService -> ללא DB עסקי (Consumer שירותי אירועים)
- Polyglot בוצע ואף הורחב:
  - MongoDB (Document)
  - Redis (Key-Value cache)
  - Elasticsearch (Search)
  - Neo4j (Graph)
- ADR-ים קיימים:
  - [docs/adr/ADR-001-order-sqlserver.md](docs/adr/ADR-001-order-sqlserver.md)
  - [docs/adr/ADR-002-product-mongodb.md](docs/adr/ADR-002-product-mongodb.md)
  - [docs/adr/ADR-003-inventory-postgresql.md](docs/adr/ADR-003-inventory-postgresql.md)
  - [docs/adr/ADR-004-product-cache-redis.md](docs/adr/ADR-004-product-cache-redis.md)

---

## שלב 3 - Gateway + BFF + Load Balancing

### דרישות
1. כל התעבורה דרך Gateway.
2. BFF שמאחד מידע לפחות משני שירותים.
3. 2+ replicas לשירות אחד והוכחת איזון עומסים.

### מצב בפרויקט
- הושלם.
- Gateway עם Ocelot:
  - [ApiGateway/ocelot.json](../ApiGateway/ocelot.json)
  - [ApiGateway/Program.cs](../ApiGateway/Program.cs)
- BFF קיים:
  - endpoint: /api/bff/order-details/{orderId}
  - ממומש ב-[OrderService/Program.cs](../OrderService/Program.cs)
  - מאחד Order + Product + Inventory
- Load balancing:
  - תמיכה ב-scale דרך Docker Compose
  - header X-Container-Id כדי להוכיח מעבר בין replicas
  - [ProductCatalogService/Controllers/ProductsController.cs](../ProductCatalogService/Controllers/ProductsController.cs)
  - תיעוד הוכחות: [PHASE3_EVIDENCE.md](PHASE3_EVIDENCE.md)

הערה: כאן נעשה שימוש ב-Docker built-in balancing, שזה תואם במפורש לחלופות המותרות במטלה.

---

## שלב 4 - Async Messaging + Saga + Cache

### דרישות
1. מעבר מזרימה סינכרונית ל-Async Messaging.
2. Saga להזמנה עם שלבי אישור/דחייה ופיצוי.
3. הדגמת failure path (Out of stock).
4. Redis cache-aside ב-ProductCatalog עם hit/miss ו-invalidation.

### מצב בפרויקט
- הושלם, עם הרחבה מעבר לדרישה.
- Broker עיקרי: RabbitMQ, עם זרם נוסף גם ב-Kafka לצורכי השוואה/הרחבה.
  - [KAFKA_RABBITMQ_COMPARISON.md](KAFKA_RABBITMQ_COMPARISON.md)
  - [KAFKA_FLOW_EVIDENCE.md](KAFKA_FLOW_EVIDENCE.md)
- Saga ממומש כולל פיצוי:
  - publish order placed + reserve command
  - Inventory reserved/rejected
  - Order confirmed/cancelled
  - Notification לשלב סופי
  - [OrderService/Controllers/OrdersController.cs](../OrderService/Controllers/OrdersController.cs)
  - [InventoryService/Program.cs](../InventoryService/Program.cs)
  - [OrderService/OrderSagaConsumer.cs](../OrderService/OrderSagaConsumer.cs)
  - [NotificationService/NotificationConsumer.cs](../NotificationService/NotificationConsumer.cs)
  - חוזים משותפים: [SharedContracts/OrderEvents.cs](../SharedContracts/OrderEvents.cs)
- Failure path מתועד:
  - [PHASE4_EVIDENCE.md](PHASE4_EVIDENCE.md)
- Cache-aside Redis ממומש עם לוגים HIT/MISS/SET/INVALIDATE:
  - [ProductCatalogService/Data/ProductRepository.cs](../ProductCatalogService/Data/ProductRepository.cs)

הערה חשובה לגבי ניסוח המטלה:
- המטלה כתבה Choreography-based Saga.
- בפרויקט קיים מימוש היברידי: גם אירועי choreography וגם orchestration ברור דרך OrderService.
- זה עדיין עומד בדרישת Saga + compensation, אך אם בודק דורש Choreography טהור בלבד, צריך לציין זאת מפורשות כהחלטה ארכיטקטונית ולהסביר למה.

---

## שלב 5 - Observability (הרחבה מעבר לקטע המצוטט בשאלה)

למרות שבציטוט שסופק מופיעים שלבים עד 4, בפרויקט קיים גם שלב Observability מלא:
- Serilog + Seq
- /health לכל שירות
- CorrelationId מקצה לקצה
- מסמכים:
  - [PHASE5_OBSERVABILITY.md](PHASE5_OBSERVABILITY.md)
  - [PHASE5_EVIDENCE.md](PHASE5_EVIDENCE.md)

בנוסף קיימות הרחבות Polyglot נוספות:
- Elasticsearch:
  - [ELASTICSEARCH_EVIDENCE.md](ELASTICSEARCH_EVIDENCE.md)
  - [ELASTICSEARCH_SEARCH.md](ELASTICSEARCH_SEARCH.md)
- Neo4j:
  - [NEO4J_EVIDENCE.md](NEO4J_EVIDENCE.md)
  - [NEO4J_RECOMMENDATIONS.md](NEO4J_RECOMMENDATIONS.md)

---

## סיכום כיסוי דרישות

- שלב 1: הושלם
- שלב 2: הושלם
- שלב 3: הושלם
- שלב 4: הושלם, עם הערת ניסוח לגבי Choreography טהור מול מימוש היברידי
- שלב 5 (אם נדרש בקורס שלכם): הושלם

מסקנה: הפרויקט מממש את כל עיקרי המטלה, כולל רובד הוכחות ותיעוד רחב. הנקודה היחידה שכדאי לנסח היטב בהגשה היא הבחירה ב-Saga היברידי (ולא Choreography טהור בלבד) כהחלטה ארכיטקטונית מודעת.
