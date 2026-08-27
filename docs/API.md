# API Documentation

Base path: `/api/v1`

## Auth

### Register
`POST /auth/register`

```json
{
  "email": "candidate@example.com",
  "password": "Password123!"
}
```

### Login
`POST /auth/login`

### Refresh
`POST /auth/refresh`

## Products

### List
`GET /products?page=1&pageSize=10`

### Get
`GET /products/{id}`

### Create
`POST /products`

```json
{
  "productName": "Laptop"
}
```

### Update
`PUT /products/{id}`

```json
{
  "productName": "Business Laptop"
}
```

### Delete
`DELETE /products/{id}`

Delete requires the `Admin` role.

## HTTP status codes

- `200` successful read/update
- `201` created
- `204` deleted
- `400` validation/bad request
- `401` authentication failure
- `403` authorization failure
- `404` resource not found
- `409` duplicate/conflict
- `500` unexpected server error
