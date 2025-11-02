# API Examples - cURL Commands

All API requests assume the backend is running at `http://localhost:5187`.

## Products

### Get All Products (with pagination)

```bash
curl -X GET "http://localhost:5187/api/products?pageNumber=1&pageSize=10" \
  -H "Content-Type: application/json"
```

### Get Products with Search

```bash
curl -X GET "http://localhost:5187/api/products?search=T-Shirt&pageNumber=1&pageSize=10" \
  -H "Content-Type: application/json"
```

### Get Product by ID

```bash
curl -X GET "http://localhost:5187/api/products/1" \
  -H "Content-Type: application/json"
```

### Create Product

```bash
curl -X POST "http://localhost:5187/api/products" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Sneakers",
    "description": "Running shoes",
    "active": true,
    "variantOptions": [
      {
        "name": "Color",
        "values": ["Black", "White"]
      },
      {
        "name": "Size",
        "values": ["8", "9", "10"]
      }
    ]
  }'
```

### Update Product

```bash
curl -X PUT "http://localhost:5187/api/products/1" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "T-Shirt Updated",
    "description": "Updated description",
    "active": true
  }'
```

### Delete Product (Soft Delete)

```bash
curl -X DELETE "http://localhost:5187/api/products/1" \
  -H "Content-Type: application/json"
```

### Bulk Create Variants

```bash
curl -X POST "http://localhost:5187/api/products/1/variants:bulk" \
  -H "Content-Type: application/json" \
  -d '{
    "variants": [
      {
        "sku": "TS-RED-S",
        "price": 299,
        "stockQty": 10,
        "optionMap": {
          "Color": "Red",
          "Size": "S"
        }
      },
      {
        "sku": "TS-RED-M",
        "price": 299,
        "stockQty": 5,
        "optionMap": {
          "Color": "Red",
          "Size": "M"
        }
      }
    ]
  }'
```

## Variants

### Get All Variants

```bash
curl -X GET "http://localhost:5187/api/variants?pageNumber=1&pageSize=10" \
  -H "Content-Type: application/json"
```

### Get Variants with Search

```bash
curl -X GET "http://localhost:5187/api/variants?search=TS-RED&pageNumber=1&pageSize=10" \
  -H "Content-Type: application/json"
```

### Get Variant by ID

```bash
curl -X GET "http://localhost:5187/api/variants/1" \
  -H "Content-Type: application/json"
```

### Update Variant

```bash
curl -X PUT "http://localhost:5187/api/variants/1" \
  -H "Content-Type: application/json" \
  -d '{
    "price": 349,
    "stockQty": 15,
    "active": true
  }'
```

### Adjust Stock

```bash
curl -X PATCH "http://localhost:5187/api/variants/1/stock" \
  -H "Content-Type: application/json" \
  -d '{
    "delta": -3,
    "reason": "Sale"
  }'
```

## Bundles

### Get All Bundles

```bash
curl -X GET "http://localhost:5187/api/bundles?pageNumber=1&pageSize=10" \
  -H "Content-Type: application/json"
```

### Get Bundle by ID

```bash
curl -X GET "http://localhost:5187/api/bundles/1" \
  -H "Content-Type: application/json"
```

### Create Bundle

```bash
curl -X POST "http://localhost:5187/api/bundles" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Back-to-School Set",
    "bundlePrice": 999,
    "active": true,
    "items": [
      {
        "itemType": "VARIANT",
        "itemId": 1,
        "qty": 1
      },
      {
        "itemType": "VARIANT",
        "itemId": 5,
        "qty": 1
      }
    ]
  }'
```

### Update Bundle

```bash
curl -X PUT "http://localhost:5187/api/bundles/1" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Back-to-School Set Updated",
    "bundlePrice": 1099,
    "active": true,
    "items": [
      {
        "itemType": "VARIANT",
        "itemId": 1,
        "qty": 2
      }
    ]
  }'
```

### Delete Bundle

```bash
curl -X DELETE "http://localhost:5187/api/bundles/1" \
  -H "Content-Type: application/json"
```

### Get Bundle Stock

```bash
curl -X GET "http://localhost:5187/api/bundles/1/stock" \
  -H "Content-Type: application/json"
```

### Reserve Bundle

```bash
curl -X POST "http://localhost:5187/api/bundles/1/reserve" \
  -H "Content-Type: application/json" \
  -d '{
    "qty": 2
  }'
```

## Settings

### Get Stock Settings

```bash
curl -X GET "http://localhost:5187/api/settings/stock" \
  -H "Content-Type: application/json"
```

**Response:**
```json
{
  "lowStockThreshold": 3
}
```

## Error Responses

All endpoints return standard HTTP status codes:

- `200 OK` - Success
- `201 Created` - Resource created
- `204 No Content` - Success (no body)
- `400 Bad Request` - Validation error
- `404 Not Found` - Resource not found
- `409 Conflict` - Business logic error (e.g., insufficient stock)
- `500 Internal Server Error` - Server error

Error responses include ProblemDetails format:

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Invalid operation",
  "status": 400,
  "detail": "SKU 'TS-RED-S' already exists"
}
```
