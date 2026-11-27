
import { readFileSync } from "node:fs";

import { randomUUID } from "node:crypto";

import handler from "./api/sessions.js";

// Retrieve the JSON file path.
const filePath = process.argv[2];

if (!filePath) {

    console.error(
        "Please provide a JSON file path."
    );

    process.exit(1);
}

const apiKey = process.env.SESSION_API_KEY;

if (!apiKey) {

    console.error(
        "SESSION_API_KEY is missing."
    );

    process.exit(1);
}

// Read an existing gameplay session.
const sessionData = JSON.parse(
    readFileSync(filePath, "utf8")
);

// Give the test session its own unique ID.
sessionData.sessionID = randomUUID();

// Simulate a Vercel response.
function createResponse() {

    return {

        statusCode: 200,

        headers: {},

        body: null,

        setHeader(name, value) {
            this.headers[name] = value;
        },

        status(code) {
            this.statusCode = code;
            return this;
        },

        json(data) {
            this.body = data;
            return this;
        }
    };
}

// Run an individual test.
async function runTest(
    name,
    request,
    expectedStatus,
    expectedDuplicate
) {

    const response = createResponse();

    await handler(request, response);

    const passed =
        response.statusCode === expectedStatus &&
        (
            expectedDuplicate === undefined ||
            response.body?.duplicate === expectedDuplicate
        );

    console.log(
        `\n${passed ? "PASS" : "FAIL"}: ${name}`
    );

    console.log(
        "HTTP Status:",
        response.statusCode
    );

    console.log(
        JSON.stringify(response.body, null, 4)
    );

    return passed;
}

// Base valid request.
const validRequest = {

    method: "POST",

    headers: {
        "content-type": "application/json",
        "x-api-key": apiKey
    },

    body: sessionData
};

// Test cases.
async function runTests() {

    const results = [];

    console.log("Starting session API tests...");

    console.log(
        "Test Session ID:",
        sessionData.sessionID
    );

    // Test 1: Valid session upload.
    results.push(
        await runTest(
            "Valid Session Upload",
            validRequest,
            201,
            false
        )
    );

    // Test 2: Duplicate session upload.
    results.push(
        await runTest(
            "Duplicate Session Upload",
            validRequest,
            200,
            true
        )
    );

    // Test 3: Incorrect API key.
    results.push(
        await runTest(
            "Incorrect API Key",
            {
                ...validRequest,
                headers: {
                    ...validRequest.headers,
                    "x-api-key": "invalid-key"
                }
            },
            401
        )
    );

    // Test 4: Missing API key.
    results.push(
        await runTest(
            "Missing API Key",
            {
                ...validRequest,
                headers: {
                    "content-type": "application/json"
                }
            },
            401
        )
    );

    // Test 5: Invalid session data.
    results.push(
        await runTest(
            "Invalid Session Data",
            {
                ...validRequest,
                body: {
                    ...sessionData,
                    sessionID: randomUUID(),
                    portalCompletion: 150
                }
            },
            400
        )
    );

    // Test 6: Incorrect HTTP method.
    results.push(
        await runTest(
            "Incorrect HTTP Method",
            {
                ...validRequest,
                method: "GET"
            },
            405
        )
    );

    // Test 7: Incorrect content type.
    results.push(
        await runTest(
            "Incorrect Content Type",
            {
                ...validRequest,
                headers: {
                    ...validRequest.headers,
                    "content-type": "text/plain"
                }
            },
            415
        )
    );

    // Test 8: Malformed JSON.
    results.push(
        await runTest(
            "Malformed JSON",
            {
                ...validRequest,
                body: "{ invalid json"
            },
            400
        )
    );

    // Display test summary.
    const passed = results.filter(Boolean).length;

    console.log("\n==========================");

    console.log(
        `Tests Passed: ${passed}/${results.length}`
    );

    console.log("==========================");

    process.exit(
        passed === results.length ? 0 : 1
    );
}

runTests().catch(error => {

    console.error(error);

    process.exit(1);
});
