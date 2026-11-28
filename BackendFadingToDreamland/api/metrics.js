
import { getDatabase } from "../lib/firebase.js";

// Calculate an average.
function average(total, count) {

    return count > 0
        ? Number((total / count).toFixed(2))
        : 0;
}

// Calculate a percentage.
function percentage(value, total) {

    return total > 0
        ? Number(((value / total) * 100).toFixed(2))
        : 0;
}

// Calculate the sum of a specific field.
function sum(records, field) {

    return records.reduce(
        (total, record) =>
            total + (Number(record[field]) || 0),
        0
    );
}

// Calculate statistics for an equipment group.
function equipmentStats(records) {

    const successfulRuns = records.filter(
        session => session.hasWon
    ).length;

    return {
        totalSessions: records.length,

        successfulRuns,

        failedRuns:
            records.length - successfulRuns,

        escapeRate: percentage(
            successfulRuns,
            records.length
        )
    };
}

export default async function handler(req, res) {

    res.setHeader("Cache-Control", "no-store");

    // Only allow GET requests.
    if (req.method !== "GET") {

        res.setHeader("Allow", "GET");

        return res.status(405).json({
            success: false,
            message: "Method not allowed."
        });
    }

    try {

        const db = getDatabase();

        // Retrieve the latest 500 uploaded sessions.
        const snapshot = await db
            .collection("sessions")
            .orderBy("receivedAt", "desc")
            .limit(500)
            .get();

        const sessions = snapshot.docs.map(
            doc => doc.data()
        );

        // ==========================
        // OVERVIEW
        // ==========================

        const totalSessions = sessions.length;

        const successfulSessions = sessions.filter(
            session => session.hasWon
        );

        const failedSessions = sessions.filter(
            session => !session.hasWon
        );

        const uniquePlayers = new Set(
            sessions.map(
                session => session.playerID
            )
        ).size;

        // ==========================
        // LATEST PLAYER SESSIONS
        // ==========================

        const latestPlayerSessions = new Map();

        for (const session of sessions) {

            const previous =
                latestPlayerSessions.get(
                    session.playerID
                );

            if (
                !previous ||
                Date.parse(session.endTime) >
                Date.parse(previous.endTime)
            ) {

                latestPlayerSessions.set(
                    session.playerID,
                    session
                );
            }
        }

        const latestSessions = Array.from(
            latestPlayerSessions.values()
        );

        // ==========================
        // RESOURCE MANAGEMENT
        // ==========================

        const totalResourcesCollected = sum(
            sessions,
            "resourcesCollected"
        );

        const totalResourcesDeposited = sum(
            sessions,
            "resourcesDeposited"
        );

        // ==========================
        // RISK MANAGEMENT
        // ==========================

        const totalTrapsEncountered = sum(
            sessions,
            "trapsEncountered"
        );

        const totalTrapsPrevented = sum(
            sessions,
            "trapsPrevented"
        );

        // ==========================
        // EQUIPMENT GROUPS
        // ==========================

        const torchlightSessions = sessions.filter(
            session => session.hasTorchlight
        );

        const backpackSessions = sessions.filter(
            session => session.hasBackpack
        );

        const charmSessions = sessions.filter(
            session =>
                session.startingProtectiveCharms > 0
        );

        const noEquipmentSessions = sessions.filter(
            session =>
                !session.hasTorchlight &&
                !session.hasBackpack &&
                session.startingProtectiveCharms === 0
        );

        // ==========================
        // RUN NUMBER GROUPING
        // ==========================

        const runGroups = new Map();

        for (const session of sessions) {

            const runNumber = session.runNumber;

            if (!runGroups.has(runNumber)) {

                runGroups.set(runNumber, []);
            }

            runGroups.get(runNumber).push(session);
        }

        const progression = Array.from(
            runGroups.entries()
        )
        .sort((a, b) => a[0] - b[0])
        .map(([runNumber, records]) => {

            const successfulRuns = records.filter(
                session => session.hasWon
            ).length;

            return {

                runNumber,

                totalSessions: records.length,

                successfulRuns,

                escapeRate: percentage(
                    successfulRuns,
                    records.length
                ),

                averageDuration: average(
                    sum(records, "gameplayDuration"),
                    records.length
                ),

                averagePortalCompletion: average(
                    sum(records, "portalCompletion"),
                    records.length
                ),

                averageEndingCurrency: average(
                    sum(records, "endingCurrency"),
                    records.length
                ),

                averageCurrencySpent: average(
                    sum(records, "currencySpent"),
                    records.length
                )
            };
        });

        // ==========================
        // FINAL ANALYTICS RESPONSE
        // ==========================

        const metrics = {

            overview: {

                totalSessions,

                uniquePlayers,

                successfulRuns:
                    successfulSessions.length,

                failedRuns:
                    failedSessions.length,

                escapeRate: percentage(
                    successfulSessions.length,
                    totalSessions
                ),

                averageRunsPerPlayer: average(
                    totalSessions,
                    uniquePlayers
                )
            },

            gameplay: {

                averageDuration: average(
                    sum(sessions, "gameplayDuration"),
                    totalSessions
                ),

                averageSuccessfulDuration: average(
                    sum(
                        successfulSessions,
                        "gameplayDuration"
                    ),
                    successfulSessions.length
                ),

                averageTimeRemaining: average(
                    sum(sessions, "timeRemaining"),
                    totalSessions
                ),

                averagePortalCompletion: average(
                    sum(sessions, "portalCompletion"),
                    totalSessions
                )
            },

            resources: {

                totalResourcesCollected,

                totalResourcesDeposited,

                depositRate: percentage(
                    totalResourcesDeposited,
                    totalResourcesCollected
                ),

                averageResourcesCollected: average(
                    totalResourcesCollected,
                    totalSessions
                ),

                dreamStonesCollected: sum(
                    sessions,
                    "dreamStonesCollected"
                ),

                dreamCrystalsCollected: sum(
                    sessions,
                    "dreamCrystalsCollected"
                ),

                memoryFragmentsCollected: sum(
                    sessions,
                    "memoryFragmentsCollected"
                )
            },

            financial: {

                totalCurrencyEarned: sum(
                    sessions,
                    "currencyEarned"
                ),

                totalCurrencySpent: sum(
                    sessions,
                    "currencySpent"
                ),

                totalLatestPlayerBalances: sum(
                    latestSessions,
                    "endingCurrency"
                ),

                averageEndingBalance: average(
                    sum(
                        latestSessions,
                        "endingCurrency"
                    ),
                    latestSessions.length
                ),

                averageCurrencyEarned: average(
                    sum(sessions, "currencyEarned"),
                    totalSessions
                ),

                averageCurrencySpent: average(
                    sum(sessions, "currencySpent"),
                    totalSessions
                ),

                protectiveCharmsPurchased: sum(
                    sessions,
                    "protectiveCharmPurchases"
                ),

                protectiveCharmsUsed: sum(
                    sessions,
                    "protectiveCharmsUsed"
                )
            },

            riskManagement: {

                totalTrapsEncountered,

                totalTrapsPrevented,

                totalUnpreventedTraps:
                    totalTrapsEncountered -
                    totalTrapsPrevented,

                preventionRate: percentage(
                    totalTrapsPrevented,
                    totalTrapsEncountered
                ),

                timeLossTrapsEncountered: sum(
                    sessions,
                    "timeLossTrapsEncountered"
                ),

                slowTrapsEncountered: sum(
                    sessions,
                    "slowTrapsEncountered"
                ),

                totalTimeLost: sum(
                    sessions,
                    "totalTimeLostFromTraps"
                ),

                averageTrapsPerSession: average(
                    totalTrapsEncountered,
                    totalSessions
                )
            },

            equipment: {

                torchlight: equipmentStats(
                    torchlightSessions
                ),

                backpack: equipmentStats(
                    backpackSessions
                ),

                protectiveCharm: equipmentStats(
                    charmSessions
                ),

                noEquipment: equipmentStats(
                    noEquipmentSessions
                )
            },

            playerOwnership: {

                torchlight: latestSessions.filter(
                    session => session.hasTorchlight
                ).length,

                backpack: latestSessions.filter(
                    session => session.hasBackpack
                ).length,

                protectiveCharmsRemaining: sum(
                    latestSessions,
                    "remainingProtectiveCharms"
                ),

                averageInventoryCapacity: average(
                    sum(
                        latestSessions,
                        "startingInventoryCapacity"
                    ),
                    latestSessions.length
                )
            },

            progression
        };

        return res.status(200).json({

            success: true,

            scope: "Latest 500 uploaded sessions",

            generatedAt: new Date().toISOString(),

            metrics
        });

    } catch (error) {

        console.error(
            "[Metrics]",
            error.message
        );

        return res.status(500).json({

            success: false,

            message: "Failed to retrieve metrics."
        });
    }
}
