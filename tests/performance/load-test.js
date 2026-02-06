import http from 'k6/http';
import { check, sleep } from 'k6';

export const options = {
  stages: [
    { duration: '30s', target: 20 }, // Ramp up to 20 users
    { duration: '1m', target: 20 },  // Stay at 20 users
    { duration: '10s', target: 0 },  // Ramp down to 0 users
  ],
  thresholds: {
    http_req_duration: ['p(95)<500'], // 95% of requests should be below 500ms
  },
};

const BASE_URL = 'http://localhost:5000/api'; // Adjust to your API Gateway URL

export default function () {
  // Test Catalog Service
  const catalogRes = http.get(`${BASE_URL}/products`);
  check(catalogRes, {
    'catalog status is 200': (r) => r.status === 200,
    'catalog has items': (r) => r.json('products.length') > 0,
  });

  // Test Product Details
  if (catalogRes.status === 200) {
      const products = catalogRes.json('products');
      if (products && products.length > 0) {
          const productId = products[0].id;
          const detailRes = http.get(`${BASE_URL}/products/${productId}`);
          check(detailRes, {
              'detail status is 200': (r) => r.status === 200,
          });
      }
  }

  sleep(1);
}
