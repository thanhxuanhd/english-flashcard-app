// Dev-server proxy: forwards /api calls to the backend.
// Under Aspire, the API URL is injected via service-discovery env vars (WithReference(api)).
const target =
  process.env['services__api__https__0'] ||
  process.env['services__api__http__0'] ||
  process.env.API_URL ||
  'http://localhost:5240';

module.exports = {
  '/api': {
    target,
    secure: false,
    changeOrigin: true,
  },
};
