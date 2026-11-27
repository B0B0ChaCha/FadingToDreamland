
import { isAuthorized } from "./lib/auth.js";

const apiKey = process.env.SESSION_API_KEY;

if (!apiKey) {
    throw new Error("SESSION_API_KEY is missing.");
}

const testCases = [
    {
        name: "Correct API Key",
        request: {
            headers: {
                "x-api-key": apiKey
            }
        },
        expected: true
    },
    {
        name: "Incorrect API Key",
        request: {
            headers: {
                "x-api-key": "invalid-key"
            }
        },
        expected: false
    },
    {
        name: "Missing API Key",
        request: {
            headers: {}
        },
        expected: false
    }
];

for (const test of testCases) {

    const result = isAuthorized(test.request);

    const passed = result === test.expected;

    console.log(
        `${passed ? "PASS" : "FAIL"}: ${test.name}`
    );

    if (!passed) {
        process.exitCode = 1;
    }
}
