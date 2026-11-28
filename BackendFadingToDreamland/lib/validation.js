
const stringFields = [
    "sessionID",
    "playerID",
    "startTime",
    "endTime"
];

const booleanFields = [
    "hasWon",
    "hasTorchlight",
    "hasBackpack"
];

const integerFields = [
    "runNumber",

    "resourcesCollected",
    "resourcesDeposited",

    "dreamStonesCollected",
    "dreamCrystalsCollected",
    "memoryFragmentsCollected",

    "trapsEncountered",
    "trapsPrevented",
    "timeLossTrapsEncountered",
    "slowTrapsEncountered",

    "startingCurrency",
    "currencyEarned",
    "currencySpent",
    "endingCurrency",

    "protectiveCharmPurchases",

    "startingInventoryCapacity",
    "startingProtectiveCharms",
    "protectiveCharmsUsed",
    "remainingProtectiveCharms"
];

const decimalFields = [
    "gameplayDuration",
    "timeRemaining",
    "portalCompletion",
    "totalTimeLostFromTraps"
];

const uuidPattern =
    /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i;

export function validateSession(data) {

    const errors = [];
    const cleanData = {};

    // Validate JSON object.
    if (
        !data ||
        typeof data !== "object" ||
        Array.isArray(data)
    ) {
        return {
            isValid: false,
            errors: ["Invalid JSON object."]
        };
    }

    // Validate string fields.
    for (const field of stringFields) {

        if (
            typeof data[field] !== "string" ||
            data[field].trim() === "" ||
            data[field].length > 100
        ) {
            errors.push(
                `${field} must be a valid string.`
            );
        } else {
            cleanData[field] = data[field];
        }
    }

    // Validate boolean fields.
    for (const field of booleanFields) {

        if (typeof data[field] !== "boolean") {
            errors.push(
                `${field} must be a boolean.`
            );
        } else {
            cleanData[field] = data[field];
        }
    }

    // Validate integer fields.
    for (const field of integerFields) {

        if (
            !Number.isSafeInteger(data[field]) ||
            data[field] < 0
        ) {
            errors.push(
                `${field} must be a non-negative integer.`
            );
        } else {
            cleanData[field] = data[field];
        }
    }

    // Validate decimal fields.
    for (const field of decimalFields) {

        if (
            !Number.isFinite(data[field]) ||
            data[field] < 0
        ) {
            errors.push(
                `${field} must be a non-negative number.`
            );
        } else {
            cleanData[field] = data[field];
        }
    }

    // Stop if required fields are invalid.
    if (errors.length > 0) {
        return {
            isValid: false,
            errors
        };
    }

    // Validate identifiers.
    if (!uuidPattern.test(data.sessionID)) {
        errors.push("Invalid sessionID.");
    }

    if (!uuidPattern.test(data.playerID)) {
        errors.push("Invalid playerID.");
    }

    // Validate timestamps.
    const start = Date.parse(data.startTime);
    const end = Date.parse(data.endTime);

    if (
        !Number.isFinite(start) ||
        !Number.isFinite(end) ||
        end < start
    ) {
        errors.push("Invalid session timestamps.");
    }

    // Validate run number.
    if (data.runNumber < 1) {
        errors.push(
            "runNumber must be at least 1."
        );
    }

    // Validate portal completion.
    if (data.portalCompletion > 100) {
        errors.push(
            "Portal completion cannot exceed 100."
        );
    }

    // Validate resource collection.
    const totalResources =
        data.dreamStonesCollected +
        data.dreamCrystalsCollected +
        data.memoryFragmentsCollected;

    if (totalResources !== data.resourcesCollected) {
        errors.push(
            "Resource collection totals are inconsistent."
        );
    }

    if (
        data.resourcesDeposited >
        data.resourcesCollected
    ) {
        errors.push(
            "Deposited resources cannot exceed collected resources."
        );
    }

    // Validate trap encounters.
    const totalTraps =
        data.timeLossTrapsEncountered +
        data.slowTrapsEncountered;

    if (totalTraps !== data.trapsEncountered) {
        errors.push(
            "Trap encounter totals are inconsistent."
        );
    }

    if (
        data.trapsPrevented >
        data.trapsEncountered
    ) {
        errors.push(
            "Prevented traps cannot exceed encountered traps."
        );
    }

    // Validate protective charms.
    if (
        data.protectiveCharmsUsed >
        data.startingProtectiveCharms
    ) {
        errors.push(
            "Used charms cannot exceed starting charms."
        );
    }

    if (
        data.startingProtectiveCharms -
        data.protectiveCharmsUsed !==
        data.remainingProtectiveCharms
    ) {
        errors.push(
            "Inconsistent protective charm balance."
        );
    }

    // Validate currency.
    // Shop purchases happen before entering the maze.
    if (
        data.startingCurrency +
        data.currencyEarned !==
        data.endingCurrency
    ) {
        errors.push(
            "Inconsistent currency balance."
        );
    }

    // Failed sessions should not receive rewards.
    if (
        data.hasWon === false &&
        data.currencyEarned !== 0
    ) {
        errors.push(
            "Failed sessions cannot receive rewards."
        );
    }

    // Successful sessions require a completed portal.
    if (
        data.hasWon === true &&
        data.portalCompletion !== 100
    ) {
        errors.push(
            "Successful sessions require a completed portal."
        );
    }

    return {
        isValid: errors.length === 0,
        errors,
        data: cleanData
    };
}
