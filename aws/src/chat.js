import { getSecretJson, requireSmartPetApiKey } from "./auth.js";

let cachedApiKey;

export const handler = async (event) => {
  const unauthorized = await requireSmartPetApiKey(event);
  if (unauthorized) {
    return unauthorized;
  }

  const body = JSON.parse(event.body ?? "{}");
  const message = String(body.message ?? "");
  const imageS3Key = body.imageS3Key ?? null;
  const model = process.env.GEMINI_MODEL_ID ?? "gemini-2.5-flash";
  const apiKey = await getGeminiApiKey();

  const prompt = [
    "Bạn là SmartDesktopPet, một trợ lý desktop pet nói tiếng Việt.",
    "Chỉ trả lời dựa trên thông tin người dùng gửi từ máy tính/app.",
    "Không bịa thông tin ngoài ngữ cảnh.",
    imageS3Key ? `Người dùng đã gửi ảnh ở S3 key: ${imageS3Key}.` : "",
    `Tin nhắn: ${message}`,
  ].filter(Boolean).join("\n");

  const response = await fetch(`https://generativelanguage.googleapis.com/v1beta/models/${model}:generateContent`, {
    method: "POST",
    headers: {
      "content-type": "application/json",
      "x-goog-api-key": apiKey,
    },
    body: JSON.stringify({
      contents: [
        {
          role: "user",
          parts: [{ text: prompt }],
        },
      ],
      generationConfig: {
        maxOutputTokens: 800,
        temperature: 0.7,
      },
    }),
  });

  if (!response.ok) {
    const errorText = await response.text();
    return json(response.status, {
      reply: "Gemini API đang lỗi hoặc bị giới hạn quota. Bạn thử lại sau hoặc đổi model nhẹ hơn.",
      error: errorText,
      model,
    });
  }

  const payload = await response.json();
  const reply = payload.candidates?.[0]?.content?.parts?.map((part) => part.text ?? "").join("").trim()
    || "Mình chưa tạo được phản hồi.";

  return json(200, {
    reply,
    model,
  });
};

async function getGeminiApiKey() {
  if (cachedApiKey) {
    return cachedApiKey;
  }

  const secret = await getSecretJson(process.env.GEMINI_API_KEY_SECRET_NAME);
  cachedApiKey = secret.GEMINI_API_KEY;

  if (!cachedApiKey) {
    throw new Error("Missing GEMINI_API_KEY in AWS Secrets Manager secret.");
  }

  return cachedApiKey;
}

function json(statusCode, body) {
  return {
    statusCode,
    headers: { "content-type": "application/json; charset=utf-8" },
    body: JSON.stringify(body),
  };
}
