
// ==========================
// CONFIGURATION
// ==========================

const API_URL = "/api/metrics";

const charts = {};

let isLoading = false;

const colors = {

    purple: "#ad92eb",

    purpleTransparent: "rgba(173, 146, 235, 0.15)",

    green: "#75c5a1",

    pink: "#d97892",

    gold: "#e5c47c",

    blue: "#79b8db",

    grid: "#323044",

    text: "#aaa6b9"

};

// ==========================
// HELPER FUNCTIONS
// ==========================

function setText(id, value) {

    const element = document.getElementById(id);

    if (element) {
        element.textContent = value;
    }
}

function formatNumber(value) {

    return Number(value ?? 0).toLocaleString(
        "en-SG",
        {
            maximumFractionDigits: 2
        }
    );
}

function formatPercentage(value) {

    return `${formatNumber(value)}%`;
}

function formatSeconds(value) {

    return `${formatNumber(value)}s`;
}

// ==========================
// CONNECTION STATUS
// ==========================

function updateConnectionStatus(online) {

    const statusDot =
        document.getElementById("statusDot");

    statusDot.className = online
        ? "status-dot online"
        : "status-dot offline";

    setText(
        "connectionStatus",
        online ? "Connected" : "Connection Failed"
    );
}

function showError(message) {

    const errorBox =
        document.getElementById("errorMessage");

    errorBox.textContent = message;

    errorBox.hidden = false;
}

function clearError() {

    const errorBox =
        document.getElementById("errorMessage");

    errorBox.textContent = "";

    errorBox.hidden = true;
}

// ==========================
// CHART CREATION
// ==========================

function createChart(
    id,
    type,
    labels,
    datasets,
    extraOptions = {}
) {

    // Remove existing chart before refreshing.
    if (charts[id]) {

        charts[id].destroy();
    }

    const canvas =
        document.getElementById(id);

    const isCircular =
        type === "doughnut" || type === "pie";

    const options = {

        responsive: true,

        maintainAspectRatio: false,

        animation: {
            duration: 400
        },

        plugins: {

            legend: {

                position: "bottom",

                labels: {

                    color: colors.text,

                    padding: 18,

                    usePointStyle: true

                }
            }
        }
    };

    // Doughnut charts do not require axes.
    if (!isCircular) {

        options.scales = {

            x: {

                ticks: {
                    color: colors.text
                },

                grid: {
                    display: false
                }

            },

            y: {

                beginAtZero: true,

                ticks: {
                    color: colors.text
                },

                grid: {
                    color: colors.grid
                }

            }
        };
    }

    charts[id] = new Chart(canvas, {

        type,

        data: {
            labels,
            datasets
        },

        options: {
            ...options,
            ...extraOptions
        }

    });
}

// ==========================
// OVERVIEW
// ==========================

function updateOverview(metrics) {

    const overview = metrics.overview;

    const gameplay = metrics.gameplay;

    setText(
        "totalSessions",
        formatNumber(overview.totalSessions)
    );

    setText(
        "uniquePlayers",
        formatNumber(overview.uniquePlayers)
    );

    setText(
        "successfulRuns",
        formatNumber(overview.successfulRuns)
    );

    setText(
        "failedRuns",
        formatNumber(overview.failedRuns)
    );

    setText(
        "escapeRate",
        formatPercentage(overview.escapeRate)
    );

    setText(
        "averageDuration",
        formatSeconds(gameplay.averageDuration)
    );

    setText(
        "portalCompletion",
        formatPercentage(
            gameplay.averagePortalCompletion
        )
    );

    setText(
        "averageTimeRemaining",
        formatSeconds(
            gameplay.averageTimeRemaining
        )
    );

    setText(
        "averageRunsPerPlayer",
        formatNumber(
            overview.averageRunsPerPlayer
        )
    );
}

// ==========================
// GAMEPLAY CHARTS
// ==========================

function updateGameplayCharts(metrics) {

    const overview = metrics.overview;

    const gameplay = metrics.gameplay;

    createChart(

        "outcomeChart",

        "doughnut",

        ["Successful", "Failed"],

        [{
            data: [

                overview.successfulRuns,

                overview.failedRuns

            ],

            backgroundColor: [
                colors.green,
                colors.pink
            ],

            borderWidth: 0

        }],

        {
            cutout: "68%"
        }

    );

    createChart(

        "durationChart",

        "bar",

        ["All Attempts", "Successful Attempts"],

        [{
            label: "Duration (Seconds)",

            data: [

                overview.totalSessions > 0
                    ? gameplay.averageDuration
                    : null,

                overview.successfulRuns > 0
                    ? gameplay.averageSuccessfulDuration
                    : null

            ],

            backgroundColor: [
                colors.purple,
                colors.green
            ],

            borderRadius: 6

        }]

    );
}

// ==========================
// RESOURCE MANAGEMENT
// ==========================

function updateResources(metrics) {

    const resources = metrics.resources;

    setText(
        "resourcesCollected",
        formatNumber(
            resources.totalResourcesCollected
        )
    );

    setText(
        "resourcesDeposited",
        formatNumber(
            resources.totalResourcesDeposited
        )
    );

    setText(
        "depositRate",

        resources.totalResourcesCollected > 0

            ? formatPercentage(resources.depositRate)

            : "N/A"
    );

    createChart(

        "resourceChart",

        "doughnut",

        [
            "Dream Stones",
            "Dream Crystals",
            "Memory Fragments"
        ],

        [{
            data: [

                resources.dreamStonesCollected,

                resources.dreamCrystalsCollected,

                resources.memoryFragmentsCollected

            ],

            backgroundColor: [
                colors.purple,
                colors.blue,
                colors.gold
            ],

            borderWidth: 0

        }],

        {
            cutout: "62%"
        }

    );

    createChart(

        "depositChart",

        "bar",

        ["Collected", "Deposited"],

        [{
            label: "Resources",

            data: [

                resources.totalResourcesCollected,

                resources.totalResourcesDeposited

            ],

            backgroundColor: [
                colors.purple,
                colors.green
            ],

            borderRadius: 6

        }]

    );
}

// ==========================
// FINANCIAL BEHAVIOUR
// ==========================

function updateFinancial(metrics) {

    const financial = metrics.financial;

    const progression = metrics.progression;

    setText(
        "currencyEarned",
        formatNumber(
            financial.totalCurrencyEarned
        )
    );

    setText(
        "currencySpent",
        formatNumber(
            financial.totalCurrencySpent
        )
    );

    setText(
        "averageEndingBalance",
        formatNumber(
            financial.averageEndingBalance
        )
    );

    setText(
        "totalSavings",
        formatNumber(
            financial.totalLatestPlayerBalances
        )
    );

    setText(
        "charmsPurchased",
        formatNumber(
            financial.protectiveCharmsPurchased
        )
    );

    setText(
        "charmsUsed",
        formatNumber(
            financial.protectiveCharmsUsed
        )
    );

    createChart(

        "financialChart",

        "bar",

        ["Currency Earned", "Currency Spent"],

        [{
            label: "Dream Coins",

            data: [

                financial.totalCurrencyEarned,

                financial.totalCurrencySpent

            ],

            backgroundColor: [
                colors.green,
                colors.pink
            ],

            borderRadius: 6

        }]

    );

    createChart(

        "savingsChart",

        "line",

        progression.map(
            run => `Run ${run.runNumber}`
        ),

        [{
            label: "Average Ending Balance",

            data: progression.map(
                run => run.averageEndingCurrency
            ),

            borderColor: colors.gold,

            backgroundColor:
                "rgba(229, 196, 124, 0.12)",

            fill: true,

            tension: 0,

            pointRadius: 4

        }]

    );
}

// ==========================
// RISK MANAGEMENT
// ==========================

function updateRiskManagement(metrics) {

    const risk = metrics.riskManagement;

    setText(
        "trapsEncountered",
        formatNumber(
            risk.totalTrapsEncountered
        )
    );

    setText(
        "trapsPrevented",
        formatNumber(
            risk.totalTrapsPrevented
        )
    );

    setText(
        "preventionRate",

        risk.totalTrapsEncountered > 0

            ? formatPercentage(risk.preventionRate)

            : "N/A"
    );

    setText(
        "totalTimeLost",
        formatSeconds(
            risk.totalTimeLost
        )
    );

    createChart(

        "trapChart",

        "doughnut",

        ["Prevented", "Unprevented"],

        [{
            data: [

                risk.totalTrapsPrevented,

                risk.totalUnpreventedTraps

            ],

            backgroundColor: [
                colors.green,
                colors.pink
            ],

            borderWidth: 0

        }],

        {
            cutout: "68%"
        }

    );

    createChart(

        "trapTypeChart",

        "bar",

        ["Time Loss Traps", "Slow Traps"],

        [{
            label: "Trap Encounters",

            data: [

                risk.timeLossTrapsEncountered,

                risk.slowTrapsEncountered

            ],

            backgroundColor: [
                colors.pink,
                colors.blue
            ],

            borderRadius: 6

        }]

    );
}

// ==========================
// EQUIPMENT
// ==========================

function updateEquipment(metrics) {

    const ownership = metrics.playerOwnership;

    const equipment = metrics.equipment;

    setText(
        "torchlightOwners",
        formatNumber(ownership.torchlight)
    );

    setText(
        "backpackOwners",
        formatNumber(ownership.backpack)
    );

    setText(
        "charmsRemaining",
        formatNumber(
            ownership.protectiveCharmsRemaining
        )
    );

    setText(
        "inventoryCapacity",
        formatNumber(
            ownership.averageInventoryCapacity
        )
    );

    createChart(

        "ownershipChart",

        "bar",

        ["Torchlight", "Backpack"],

        [{
            label: "Player Profiles",

            data: [
                ownership.torchlight,
                ownership.backpack
            ],

            backgroundColor: [
                colors.gold,
                colors.purple
            ],

            borderRadius: 6

        }]

    );

    const groups = [

        equipment.torchlight,

        equipment.backpack,

        equipment.protectiveCharm,

        equipment.noEquipment

    ];

    const labels = [

        "Torchlight",

        "Backpack",

        "Protective Charm",

        "No Equipment"

    ].map(
        (label, index) =>
            `${label} (n=${groups[index].totalSessions})`
    );

    createChart(

        "equipmentChart",

        "bar",

        labels,

        [{
            label: "Escape Rate (%)",

            data: groups.map(group =>

                group.totalSessions > 0

                    ? group.escapeRate

                    : null

            ),

            backgroundColor: [

                colors.gold,

                colors.purple,

                colors.green,

                colors.pink

            ],

            borderRadius: 6

        }],

        {
            scales: {

                x: {
                    ticks: {
                        color: colors.text
                    },
                    grid: {
                        display: false
                    }
                },

                y: {
                    beginAtZero: true,

                    max: 100,

                    ticks: {

                        color: colors.text,

                        callback: value => `${value}%`

                    },

                    grid: {
                        color: colors.grid
                    }
                }
            }
        }

    );
}

// ==========================
// PLAYER PROGRESSION
// ==========================

function updateProgression(metrics) {

    const progression = metrics.progression;

    const labels = progression.map(

        run =>
            `Run ${run.runNumber} (n=${run.totalSessions})`

    );

    const percentageOptions = {

        scales: {

            x: {
                ticks: {
                    color: colors.text
                },
                grid: {
                    display: false
                }
            },

            y: {

                beginAtZero: true,

                max: 100,

                ticks: {

                    color: colors.text,

                    callback: value => `${value}%`

                },

                grid: {
                    color: colors.grid
                }

            }
        }
    };

    createChart(

        "progressionChart",

        "line",

        labels,

        [{
            label: "Escape Rate (%)",

            data: progression.map(
                run => run.escapeRate
            ),

            borderColor: colors.purple,

            backgroundColor:
                colors.purpleTransparent,

            fill: true,

            tension: 0,

            pointRadius: 4

        }],

        percentageOptions

    );

    createChart(

        "completionChart",

        "line",

        labels,

        [{
            label: "Portal Completion (%)",

            data: progression.map(
                run => run.averagePortalCompletion
            ),

            borderColor: colors.blue,

            backgroundColor:
                "rgba(121, 184, 219, 0.12)",

            fill: true,

            tension: 0,

            pointRadius: 4

        }],

        percentageOptions

    );

    updateProgressionTable(progression);
}

// ==========================
// PROGRESSION TABLE
// ==========================

function updateProgressionTable(progression) {

    const tableBody =
        document.getElementById("progressionTable");

    tableBody.replaceChildren();

    if (progression.length === 0) {

        const row = tableBody.insertRow();

        const cell = row.insertCell();

        cell.colSpan = 8;

        cell.textContent = "No gameplay data available.";

        return;
    }

    for (const run of progression) {

        const row = tableBody.insertRow();

        const values = [

            `Run ${run.runNumber}`,

            formatNumber(run.totalSessions),

            formatNumber(run.successfulRuns),

            formatPercentage(run.escapeRate),

            formatSeconds(run.averageDuration),

            formatPercentage(
                run.averagePortalCompletion
            ),

            formatNumber(
                run.averageEndingCurrency
            ),

            formatNumber(
                run.averageCurrencySpent
            )

        ];

        for (const value of values) {

            const cell = row.insertCell();

            cell.textContent = value;
        }
    }
}

// ==========================
// RETRIEVE ANALYTICS
// ==========================

async function loadDashboard() {

    if (isLoading)
        return;

    isLoading = true;

    const refreshButton =
        document.getElementById("refreshButton");

    refreshButton.disabled = true;

    refreshButton.textContent = "Refreshing...";

    clearError();

    try {

        // Retrieve data from Vercel REST API.
        const response = await fetch(

            API_URL,

            {
                method: "GET",

                cache: "no-store",

                signal: AbortSignal.timeout(20000)
            }

        );

        if (!response.ok) {

            throw new Error(
                `HTTP Error: ${response.status}`
            );
        }

        const data = await response.json();

        if (!data.success || !data.metrics) {

            throw new Error(
                "Invalid analytics response."
            );
        }

        const metrics = data.metrics;

        // Update numerical information.
        updateOverview(metrics);

        updateConnectionStatus(true);

        setText(

            "lastUpdated",

            `Last updated: ${
                new Date(data.generatedAt)
                    .toLocaleString("en-SG", {
                        timeZone: "Asia/Singapore"
                    })
            } SGT`

        );

        setText(
            "dataScope",
            `Data scope: ${data.scope}`
        );

        // Verify Chart.js is available.
        if (typeof Chart === "undefined") {

            throw new Error(
                "Chart.js could not be loaded."
            );
        }

        // Update dashboard sections.
        updateGameplayCharts(metrics);

        updateResources(metrics);

        updateFinancial(metrics);

        updateRiskManagement(metrics);

        updateEquipment(metrics);

        updateProgression(metrics);

        console.log(
            "[Dashboard] Metrics loaded successfully."
        );

    } catch (error) {

        console.error(
            "[Dashboard]",
            error
        );

        if (error.message !==
            "Chart.js could not be loaded.") {

            updateConnectionStatus(false);
        }

        showError(
            "Unable to fully refresh dashboard. " +
            error.message +
            " Previously displayed data may be outdated."
        );

    } finally {

        isLoading = false;

        refreshButton.disabled = false;

        refreshButton.textContent = "Refresh Data";

    }
}

// ==========================
// INITIALISATION
// ==========================

document.addEventListener(
    "DOMContentLoaded",
    () => {

        document
            .getElementById("refreshButton")
            .addEventListener(
                "click",
                loadDashboard
            );

        // Load analytics when the page opens.
        loadDashboard();

    }
);
