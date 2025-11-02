# Seed Data Reference

This document describes the seed data automatically created when the application first starts.

## Products

### 1. T-Shirt

- **ID**: 1
- **Name**: "T-Shirt"
- **Description**: "Comfortable cotton t-shirt"
- **Active**: true

#### Variant Options

- **Color**: Red, Blue
- **Size**: S, M

#### Variants

| SKU       | Color | Size | Price | Stock | Label   |
| --------- | ----- | ---- | ----- | ----- | ------- |
| TS-RED-S  | Red   | S    | 299   | 10    | Red, S  |
| TS-RED-M  | Red   | M    | 299   | 5     | Red, M  |
| TS-BLUE-S | Blue  | S    | 299   | 8     | Blue, S |
| TS-BLUE-M | Blue  | M    | 299   | 12    | Blue, M |

### 2. Jeans

- **ID**: 2
- **Name**: "Jeans"
- **Description**: "Classic denim jeans"
- **Active**: true

#### Variant Options

- **Size**: L, XL

#### Variants

| SKU      | Size | Price | Stock | Label |
| -------- | ---- | ----- | ----- | ----- |
| JEANS-L  | L    | 899   | 15    | L     |
| JEANS-XL | XL   | 899   | 20    | XL    |

## Bundles

### 1. Back-to-School Set

- **ID**: 1
- **Name**: "Back-to-School Set"
- **Bundle Price**: 999
- **Active**: true

#### Items

| Type    | Item                     | Quantity |
| ------- | ------------------------ | -------- |
| VARIANT | TS-RED-S (Variant ID: 1) | 1        |
| VARIANT | JEANS-L (Variant ID: 5)  | 1        |

**Stock Calculation**:

- TS-RED-S: 10 stock / 1 qty = 10
- JEANS-L: 15 stock / 1 qty = 15
- **Bundle Stock**: MIN(10, 15) = **10**

### 2. Summer Combo

- **ID**: 2
- **Name**: "Summer Combo"
- **Bundle Price**: 1299
- **Active**: true

#### Items

| Type    | Item                     | Quantity |
| ------- | ------------------------ | -------- |
| MASTER  | T-Shirt (Master ID: 1)   | 2        |
| VARIANT | JEANS-XL (Variant ID: 6) | 1        |

**Stock Calculation**:

- T-Shirt MASTER: Sum of all active variants (10+5+8+12 = 35) / 2 qty = 17
- JEANS-XL: 20 stock / 1 qty = 20
- **Bundle Stock**: MIN(17, 20) = **17**

## Demo Flow

### Quick Demo Steps

1. **View Products**

   ```
   GET /api/products
   ```

2. **Create a New Product with Variants**

   ```
   POST /api/products
   {
     "name": "Sneakers",
     "description": "Running shoes",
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
   }
   ```

3. **Bulk Create Variants**

   ```
   POST /api/products/1/variants:bulk
   {
     "variants": [
       {
         "sku": "TS-RED-S",
         "price": 299,
         "stockQty": 10,
         "optionMap": {
           "Color": "Red",
           "Size": "S"
         }
       }
     ]
   }
   ```

4. **Check Bundle Stock**

   ```
   GET /api/bundles/1/stock
   ```

5. **Reserve Bundle**
   ```
   POST /api/bundles/1/reserve
   {
     "qty": 2
   }
   ```

## Video Demo Script

See [VIDEO_SCRIPT.md](./VIDEO_SCRIPT.md) for a detailed narration script for recording a demo video.
