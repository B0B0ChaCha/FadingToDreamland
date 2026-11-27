
import { timingSafeEqual } from "node:crypto";

export function isAuthorized(req) {

    const providedKey =
        req.headers["x-api-key"];

    const expectedKey =
        process.env.SESSION_API_KEY;

    // Check whether both keys exist.
    if (
        !expectedKey ||
        typeof providedKey !== "string"
    ) {
        return false;
    }

    // Convert keys into buffers.
    const provided = Buffer.from(providedKey);
    const expected = Buffer.from(expectedKey);

    // Both keys must have the same length.
    if (provided.length !== expected.length) {
        return false;
    }

    // Securely compare both keys.
    return timingSafeEqual(provided, expected);
}
