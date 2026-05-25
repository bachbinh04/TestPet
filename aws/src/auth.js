import { GetSecretValueCommand, SecretsManagerClient } from "@aws-sdk/client-secrets-manager";

const secretsManager = new SecretsManagerClient({});
let cachedSmartPetApiKey;

export async function requireSmartPetApiKey(event) {
  const expected = await getSmartPetApiKey();
  const actual = event.headers?.["x-api-key"] ?? event.headers?.["X-Api-Key"] ?? event.headers?.["X-API-Key"];

  if (!actual || actual !== expected) {
    return {
      statusCode: 401,
      headers: { "content-type": "application/json; charset=utf-8" },
      body: JSON.stringify({ message: "Unauthorized" }),
    };
  }

  return null;
}

export async function getSecretJson(secretId) {
  const result = await secretsManager.send(new GetSecretValueCommand({ SecretId: secretId }));
  return JSON.parse(result.SecretString ?? "{}");
}

async function getSmartPetApiKey() {
  if (cachedSmartPetApiKey) {
    return cachedSmartPetApiKey;
  }

  const secret = await getSecretJson(process.env.SMART_PET_API_KEY_SECRET_NAME);
  cachedSmartPetApiKey = secret.SMART_PET_API_KEY;

  if (!cachedSmartPetApiKey) {
    throw new Error("Missing SMART_PET_API_KEY in AWS Secrets Manager secret.");
  }

  return cachedSmartPetApiKey;
}
