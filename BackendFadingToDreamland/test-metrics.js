
import handler from "./api/metrics.js";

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

async function runTests() {

    console.log("Starting metrics API tests...");

    let passedTests = 0;

    // ==========================
    // TEST 1: VALID GET REQUEST
    // ==========================

    const validRequest = {
        method: "GET",
        headers: {}
    };

    const validResponse = createResponse();

    await handler(validRequest, validResponse);

    const validPassed =
        validResponse.statusCode === 200 &&
        validResponse.body?.success === true &&
        validResponse.body?.metrics !== undefined;

    if (validPassed) {
        passedTests++;
    }

    console.log(
        `\n${validPassed ? "PASS" : "FAIL"}: Valid GET Request`
    );

    console.log(
        "HTTP Status:",
        validResponse.statusCode
    );

    console.log(
        JSON.stringify(validResponse.body, null, 4)
    );

    // ==========================
    // TEST 2: INVALID HTTP METHOD
    // ==========================

    const invalidRequest = {
        method: "POST",
        headers: {}
    };

    const invalidResponse = createResponse();

    await handler(
        invalidRequest,
        invalidResponse
    );

    const invalidPassed =
        invalidResponse.statusCode === 405;

    if (invalidPassed) {
        passedTests++;
    }

    console.log(
        `\n${invalidPassed ? "PASS" : "FAIL"}: Invalid HTTP Method`
    );

    console.log(
        "HTTP Status:",
        invalidResponse.statusCode
    );

    // ==========================
    // TEST SUMMARY
    // ==========================

    console.log("\n========================");

    console.log(
        `Tests Passed: ${passedTests}/2`
    );

    console.log("========================");

    process.exit(passedTests === 2 ? 0 : 1);
}

runTests().catch(error => {

    console.error(error);

    process.exit(1);
});
