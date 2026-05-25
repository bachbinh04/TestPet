import { PutObjectCommand, S3Client } from "@aws-sdk/client-s3";
import { getSignedUrl } from "@aws-sdk/s3-request-presigner";
import { requireSmartPetApiKey } from "./auth.js";

const s3 = new S3Client({});

export const handler = async (event) => {
  const unauthorized = await requireSmartPetApiKey(event);
  if (unauthorized) {
    return unauthorized;
  }

  const body = JSON.parse(event.body ?? "{}");
  const extension = String(body.extension ?? "png").replace(/[^a-z0-9]/gi, "");
  const key = `screenshots/${Date.now()}.${extension || "png"}`;
  const contentType = String(body.contentType ?? "image/png");

  const uploadUrl = await getSignedUrl(
    s3,
    new PutObjectCommand({
      Bucket: process.env.PET_ASSET_BUCKET,
      Key: key,
      ContentType: contentType,
    }),
    { expiresIn: 300 },
  );

  return json(200, {
    key,
    uploadUrl,
    expiresInSeconds: 300,
  });
};

function json(statusCode, body) {
  return {
    statusCode,
    headers: { "content-type": "application/json; charset=utf-8" },
    body: JSON.stringify(body),
  };
}
