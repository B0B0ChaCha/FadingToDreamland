
import { getDatabase } from "../lib/firebase.js";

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

        // Verify Firestore connection.
        await db.collection("sessions")
            .limit(1)
            .get();

        return res.status(200).json({
            success: true,
            message: "API is running.",
            database: "Connected",
            timestamp: new Date().toISOString()
        });

    } catch (error) {

        console.error("[Health]", error.message);

        return res.status(500).json({
            success: false,
            message: "Database connection failed."
        });
    }
}
