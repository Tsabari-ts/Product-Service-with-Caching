# Product Service with Caching
## How to run

1. **Build the solution**:
```bash
dotnet build "ProductServiceWithCaching\ProductServiceWithCaching.sln"

# 2. Run the API project
dotnet run --project "ProductServiceWithCaching\ProductServiceWithCaching.csproj"

# 3. Open Swagger in your browser
http://localhost:5161/swagger

# 4. Run the tests
dotnet test "ProductServiceWithCachingTests\ProductServiceWithCachingTests.csproj"



##Example request flow (via Swagger)

# 1. Create a product – Use the POST /api/products endpoint
# 2. Get a product – Use GET /api/products/{productId}
# 3. Update a product – Use PUT /api/products/{productId}
# 4. Delete a product – Use DELETE /api/products/{productId}
# 5. Manual cache invalidation – Use DELETE /api/cache/{productId} or DELETE /api/cache/all
# 6. Get all products – Use GET /api/products (main endpoint)



##Example demonstrating cache hit/miss (via Swagger)
# 1. Cache miss – first request for a product
#    Call GET /api/products/{productId}
#    The product is retrieved from the repository
#    Console log will indicate cache miss
#    Product is now stored in cache

# 2. Cache hit – subsequent request for the same product
#    Call GET /api/products/{productId} again
#    Console log will indicate cache hit
#    Response is returned faster (from cache)

# 3. Cache invalidation – after update, delete, or manual cache clear
#    Call PUT /api/products/{productId} or DELETE /api/products/{productId} → clears the cache for that product
#    Call GET /api/products/{productId} again → triggers a new cache miss
#    Console log will show the miss



