
import { readFileSync } from "node:fs";

import {
    validateSession
} from "./lib/validation.js";

const filePath = process.argv[2];

if (!filePath) {
    console.error("Please provide a JSON file path.");

    process.exit(1);
}

try {

    // Read the gameplay JSON file.
    const json = readFileSync(
        filePath,
        "utf8"
    );

    const sessionData = JSON.parse(json);

    console.log("Testing session:");
    console.log(sessionData.sessionID);

    // Validate the session.
    const result = validateSession(sessionData);

    if (result.isValid) {

        console.log("\nValidation successful!");

        console.log(
            JSON.stringify(result.data, null, 4)
        );

    } else {

        console.log("\nValidation failed!");

        for (const error of result.errors) {
            console.log("- " + error);
        }

        process.exitCode = 1;
    }

} catch (error) {

    console.error(
        "Unable to test JSON:",
        error.message
    );

    process.exitCode = 1;
}
