import { DynamoDBClient, GetItemCommand, PutItemCommand } from "@aws-sdk/client-dynamodb";
import { requireSmartPetApiKey } from "./auth.js";

const dynamoDb = new DynamoDBClient({});

export const handler = async (event) => {
  const unauthorized = await requireSmartPetApiKey(event);
  if (unauthorized) {
    return unauthorized;
  }

  const userId = getUserId(event);
  const tableName = process.env.PET_STATE_TABLE;

  if (event.requestContext.http.method === "GET") {
    const result = await dynamoDb.send(new GetItemCommand({
      TableName: tableName,
      Key: {
        userId: { S: userId },
        itemKey: { S: "desktop-state" },
      },
    }));

    return json(200, result.Item?.payload?.S ? JSON.parse(result.Item.payload.S) : {});
  }

  const state = JSON.parse(event.body ?? "{}");
  await dynamoDb.send(new PutItemCommand({
    TableName: tableName,
    Item: {
      userId: { S: userId },
      itemKey: { S: "desktop-state" },
      payload: { S: JSON.stringify(state) },
      updatedAt: { S: new Date().toISOString() },
    },
  }));

  return json(200, { saved: true });
};

function getUserId(event) {
  return event.requestContext.authorizer?.jwt?.claims?.sub ?? "local-dev-user";
}

function json(statusCode, body) {
  return {
    statusCode,
    headers: { "content-type": "application/json; charset=utf-8" },
    body: JSON.stringify(body),
  };
}
