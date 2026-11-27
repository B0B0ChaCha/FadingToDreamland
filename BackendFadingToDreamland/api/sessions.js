
import { getDatabase } from "../lib/firebase.js";

import { isAuthorized } from "../lib/auth.js";

import { validateSession } from "../lib/validation.js";

import { FieldValue } from "firebase-admin/firestore";

export default async function handler(req, res) {

    // Only allow POST requests.
    if (req.method !== "POST") {

        res.setHeader("Allow", "POST");

        return res.status(405).json({
            success: false,
            message: "Method not allowed."
        });
    }

    // Validate API key.
    if (!isAuthorized(req)) {

        return res.status(401).json({
            success: false,
            message: "Unauthorized request."
        });
    }

    // Validate content type.
    const contentType =
        req.headers["content-type"] ?? "";

    if (!contentType.includes("application/json")) {

        return res.status(415).json({
            success: false,
            message: "Content-Type must be application/json."
        });
    }

    try {

        let sessionData = req.body;

        // Parse the JSON if necessary.
        if (typeof sessionData === "string") {

            try {

                sessionData = JSON.parse(sessionData);

            } catch {

                return res.status(400).json({
                    success: false,
                    message: "Invalid JSON."
                });
            }
        }

        // Validate incoming session data.
        const validation =
            validateSession(sessionData);

        if (!validation.isValid) {

            return res.status(400).json({
                success: false,
                message: "Session validation failed.",
                errors: validation.errors
            });
        }

        // Use validated data only.
        sessionData = validation.data;

        const db = getDatabase();

        // Use sessionID as the document ID.
        const sessionRef = db
            .collection("sessions")
            .doc(sessionData.sessionID);

        try {

            // Create a new Firestore document.
            await sessionRef.create({

                ...sessionData,

                receivedAt:
                    FieldValue.serverTimestamp()

            });

        } catch (error) {

            // Prevent duplicate sessions.
            if (
                error.code === 6 ||
                error.code === "already-exists"
            ) {

                return res.status(200).json({
                    success: true,
                    duplicate: true,
                    message: "Session already recorded.",
                    sessionID: sessionData.sessionID
                });
            }

            throw error;
        }

        console.log(
            "[Sessions] Saved:",
            sessionData.sessionID
        );

        return res.status(201).json({
            success: true,
            duplicate: false,
            message: "Session saved successfully.",
            sessionID: sessionData.sessionID
        });

    } catch (error) {

        console.error(
            "[Sessions]",
            error.message
        );

        return res.status(500).json({
            success: false,
            message: "Failed to save session."
        });
    }
}
