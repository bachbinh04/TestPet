# SmartDesktopPet AWS Backend + Gemini

Backend này tách khỏi WPF để app desktop nhẹ, dễ bảo trì và không giữ API key trong máy người dùng.

## Dịch vụ dùng

- Google Gemini API: AI chat và phân tích ảnh ở bước tiếp theo.
- AWS API Gateway HTTP API: endpoint cho desktop app.
- AWS Lambda: xử lý chat, đồng bộ state, upload ảnh.
- AWS DynamoDB: lưu pet state, user settings, ghi chú cloud.
- AWS S3: lưu screenshot, ảnh đính kèm, asset pet.
- AWS Cognito: đăng nhập và JWT cho desktop app.
- AWS CloudWatch Logs: log Lambda và lỗi runtime.
- AWS Secrets Manager: lưu `GEMINI_API_KEY`.
- AWS Secrets Manager: lưu `SMART_PET_API_KEY` cho desktop client trong giai đoạn dev.

## Lấy Gemini API key

Vào Google AI Studio:

https://aistudio.google.com/app/apikey

Tạo API key rồi lưu lại. Không đưa key này vào code WPF.

## Deploy AWS

```powershell
sam build --template-file aws/template.yaml
sam deploy --guided
```

Sau khi deploy, cập nhật secret:

```powershell
aws secretsmanager put-secret-value `
  --secret-id smart-desktop-pet/gemini-api-key `
  --secret-string "{\"GEMINI_API_KEY\":\"YOUR_GEMINI_API_KEY\"}"
```

Lấy API key dev để WPF gọi backend:

```powershell
aws secretsmanager get-secret-value `
  --secret-id smart-desktop-pet/api-key `
  --query SecretString `
  --output text
```

Giá trị `SMART_PET_API_KEY` cần được cấu hình trong desktop app và gửi qua header `x-api-key`.

## Output cần lưu

- `ApiUrl`
- `UserPoolId`
- `UserPoolClientId`
- `AssetBucketName`
- `GeminiApiKeySecretName`

## API

- `POST /chat`: gửi message và optional `imageS3Key`, nhận phản hồi từ Gemini.
- `GET /state`: tải state của pet/user.
- `POST /state`: lưu state của pet/user.
- `POST /uploads`: tạo key/upload URL cho screenshot hoặc ảnh đính kèm.
